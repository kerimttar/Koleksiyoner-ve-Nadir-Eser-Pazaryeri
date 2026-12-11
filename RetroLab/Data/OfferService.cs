using System;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class OfferService
    {
        // 1. ALICI YENİ PAZARLIKLI TEKLİF VERİR (Tur 1)
        public static bool SubmitInitialOffer(int productId, int buyerId, decimal offerAmount, out string message)
        {
            int validityHours = ParameterService.GetInt("OFFER_VALIDITY_HOURS", 48);

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    int sellerId = 0;
                    decimal basePrice = 0;
                    string title = "";
                    bool isApproved = false;

                    using (var pCmd = new NpgsqlCommand(@"
                        SELECT seller_id, price, title, COALESCE(is_approved, TRUE)
                        FROM products
                        WHERE product_id = @pid AND sale_type = 'fixed' AND stock > 0
                        FOR UPDATE", conn, tr))
                    {
                        pCmd.Parameters.AddWithValue("@pid", productId);
                        using (var dr = pCmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                message = "Bu ürün pazarlıklı teklife açık değil veya stoğu tükenmiş.";
                                return false;
                            }
                            sellerId = dr.GetInt32(0);
                            basePrice = dr.GetDecimal(1);
                            title = dr.GetString(2);
                            isApproved = dr.GetBoolean(3);
                        }
                    }

                    if (sellerId == buyerId)
                    {
                        message = "Kendi ürününüze teklif veremezsiniz.";
                        return false;
                    }

                    if (!isApproved)
                    {
                        message = "Onay bekleyen (incelemedeki) ürünlere teklif verilemez.";
                        return false;
                    }

                    if (offerAmount <= 0 || offerAmount >= basePrice)
                    {
                        message = $"Pazarlık teklifi ürünün liste fiyatından ({basePrice:N2} ₺) düşük ve sıfırdan büyük olmalıdır.";
                        return false;
                    }

                    // Aynı alıcının bu üründe zaten açık bir teklif zinciri var mı?
                    using (var chkCmd = new NpgsqlCommand(@"
                        SELECT COUNT(*) FROM offers 
                        WHERE product_id = @pid AND buyer_id = @bid AND status IN ('pending', 'countered', 'accepted', 'suspended')", conn, tr))
                    {
                        chkCmd.Parameters.AddWithValue("@pid", productId);
                        chkCmd.Parameters.AddWithValue("@bid", buyerId);
                        if (Convert.ToInt32(chkCmd.ExecuteScalar()) > 0)
                        {
                            message = "Bu ürün için zaten devam eden bir teklif süreciniz bulunuyor.";
                            return false;
                        }
                    }

                    // Ürün şu an başka bir alıcıya 24 saatliğine rezerve edildiyse yeni teklif doğrudan 'suspended' (Askıda) başlar
                    bool isProductReserved = false;
                    using (var resChk = new NpgsqlCommand(
                        "SELECT COUNT(*) FROM offers WHERE product_id = @pid AND status = 'accepted' AND reserved_until > CURRENT_TIMESTAMP", conn, tr))
                    {
                        resChk.Parameters.AddWithValue("@pid", productId);
                        isProductReserved = Convert.ToInt32(resChk.ExecuteScalar()) > 0;
                    }

                    string initialStatus = isProductReserved ? "suspended" : "pending";
                    long remSecs = validityHours * 3600L;

                    int newOfferId = 0;
                    using (var insCmd = new NpgsqlCommand(@"
                        INSERT INTO offers (product_id, buyer_id, offer_amount, status, round_count, last_offered_by, expires_at, remaining_seconds)
                        VALUES (@pid, @bid, @amt, @st, 1, @bid, 
                                CASE WHEN @st = 'pending' THEN CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL ELSE NULL END,
                                CASE WHEN @st = 'suspended' THEN @rem ELSE NULL END)
                        RETURNING offer_id", conn, tr))
                    {
                        insCmd.Parameters.AddWithValue("@pid", productId);
                        insCmd.Parameters.AddWithValue("@bid", buyerId);
                        insCmd.Parameters.AddWithValue("@amt", offerAmount);
                        insCmd.Parameters.AddWithValue("@st", initialStatus);
                        insCmd.Parameters.AddWithValue("@hrs", validityHours);
                        insCmd.Parameters.AddWithValue("@rem", remSecs);
                        newOfferId = Convert.ToInt32(insCmd.ExecuteScalar());
                    }

                    NotificationService.Send(conn, tr, sellerId, "Teklif",
                        "Yeni Pazarlık Teklifi Geldi",
                        $"'{title}' ürününüz için {offerAmount:N2} ₺ tutarında yeni bir teklif aldınız (Tur 1).",
                        "Offers", newOfferId);

                    tr.Commit();
                    message = isProductReserved
                        ? "Ürün şu an başka bir alıcıya 24 saatliğine rezerve edildiği için teklifiniz Askıda kuyruğuna alındı; ödeme yapılmazsa otomatik aktifleşecektir."
                        : $"Teklifiniz satıcıya iletildi. Geçerlilik süresi: {validityHours} saat.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Hata: " + ex.Message;
                    return false;
                }
            }
        }

        // 2. KARŞI TEKLİF VER (Hem Satıcı Hem Alıcı Kullanabilir - En Fazla 3 Tur Sınırı!)
        public static bool SendCounterOffer(int offerId, int actorUserId, decimal counterAmount, out string message)
        {
            int maxRounds = ParameterService.GetInt("MAX_NEGOTIATION_ROUNDS", 3);
            int counterHours = ParameterService.GetInt("COUNTER_OFFER_VALIDITY_HOURS", 48);

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    int pid = 0, buyerId = 0, sellerId = 0, roundCount = 0, lastOfferedBy = 0;
                    string status = "", title = "";
                    decimal listPrice = 0;

                    using (var sel = new NpgsqlCommand(@"
                        SELECT o.product_id, o.buyer_id, p.seller_id, o.round_count, 
                               COALESCE(o.last_offered_by, o.buyer_id), o.status, p.title, p.price
                        FROM offers o
                        JOIN products p ON o.product_id = p.product_id
                        WHERE o.offer_id = @oid
                        FOR UPDATE", conn, tr))
                    {
                        sel.Parameters.AddWithValue("@oid", offerId);
                        using (var dr = sel.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                message = "Teklif kaydı bulunamadı.";
                                return false;
                            }
                            pid = dr.GetInt32(0);
                            buyerId = dr.GetInt32(1);
                            sellerId = dr.GetInt32(2);
                            roundCount = dr.GetInt32(3);
                            lastOfferedBy = dr.GetInt32(4);
                            status = dr.GetString(5);
                            title = dr.GetString(6);
                            listPrice = dr.GetDecimal(7);
                        }
                    }

                    if (actorUserId != buyerId && actorUserId != sellerId)
                    {
                        message = "Bu teklif üzerinde işlem yapma yetkiniz yok.";
                        return false;
                    }

                    if (status != "pending" && status != "countered")
                    {
                        message = $"Bu teklif şu an '{status}' durumunda olduğu için karşı teklif verilemez.";
                        return false;
                    }

                    if (lastOfferedBy == actorUserId)
                    {
                        message = "Son teklifi zaten siz verdiniz. Karşı tarafın yanıtını beklemelisiniz.";
                        return false;
                    }

                    // 3 TUR SINIRI KONTROLÜ
                    if (roundCount >= maxRounds)
                    {
                        message = $"Azami pazarlık sınırına ({maxRounds}. tur) ulaşıldı! Yeni karşı teklif verilemez; mevcut teklifi yalnızca Kabul veya Reddedebilirsiniz.";
                        return false;
                    }

                    if (counterAmount <= 0 || counterAmount >= listPrice)
                    {
                        message = $"Karşı teklif tutarı 0 ₺ ile liste fiyatı ({listPrice:N2} ₺) arasında olmalıdır.";
                        return false;
                    }

                    int nextRound = roundCount + 1;
                    int targetNotifyUserId = (actorUserId == sellerId) ? buyerId : sellerId;

                    using (var upd = new NpgsqlCommand(@"
                        UPDATE offers
                        SET offer_amount = @amt,
                            status = 'countered',
                            round_count = @rnd,
                            last_offered_by = @actor,
                            expires_at = CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL
                        WHERE offer_id = @oid", conn, tr))
                    {
                        upd.Parameters.AddWithValue("@amt", counterAmount);
                        upd.Parameters.AddWithValue("@rnd", nextRound);
                        upd.Parameters.AddWithValue("@actor", actorUserId);
                        upd.Parameters.AddWithValue("@hrs", counterHours);
                        upd.Parameters.AddWithValue("@oid", offerId);
                        upd.ExecuteNonQuery();
                    }

                    string roundNote = (nextRound == maxRounds) ? " (Son Pazarlık Turu)" : "";
                    NotificationService.Send(conn, tr, targetNotifyUserId, "Teklif",
                        $"Karşı Teklif Geldi - Tur {nextRound}/{maxRounds}",
                        $"'{title}' ürünü için {counterAmount:N2} ₺ tutarında karşı teklif yapıldı{roundNote}. Yanıt süresi: {counterHours} saat.",
                        "Offers", offerId);

                    tr.Commit();
                    message = $"Karşı teklif gönderildi (Tur {nextRound}/{maxRounds}). Süre {counterHours} saat olarak sıfırlandı.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Hata: " + ex.Message;
                    return false;
                }
            }
        }

        // 3. TEKLİFİ KABUL ET -> ALICIYA 24 SAAT REZERVE ET + DİĞER BEKLEYEN TEKLİFLERİ ASKIYA AL (SÜRELERİNİ DONDUR)
        public static bool AcceptOffer(int offerId, int actorUserId, out string message)
        {
            int reserveHours = ParameterService.GetInt("OFFER_RESERVATION_HOURS", 24);

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    int pid = 0, buyerId = 0, sellerId = 0, lastOfferedBy = 0;
                    string status = "", title = "";
                    decimal amount = 0;

                    using (var sel = new NpgsqlCommand(@"
                        SELECT o.product_id, o.buyer_id, p.seller_id, COALESCE(o.last_offered_by, o.buyer_id),
                               o.status, p.title, o.offer_amount
                        FROM offers o
                        JOIN products p ON o.product_id = p.product_id
                        WHERE o.offer_id = @oid
                        FOR UPDATE", conn, tr))
                    {
                        sel.Parameters.AddWithValue("@oid", offerId);
                        using (var dr = sel.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                message = "Teklif bulunamadı.";
                                return false;
                            }
                            pid = dr.GetInt32(0);
                            buyerId = dr.GetInt32(1);
                            sellerId = dr.GetInt32(2);
                            lastOfferedBy = dr.GetInt32(3);
                            status = dr.GetString(4);
                            title = dr.GetString(5);
                            amount = dr.GetDecimal(6);
                        }
                    }

                    if (status != "pending" && status != "countered")
                    {
                        message = "Sadece aktif durumdaki teklifler kabul edilebilir.";
                        return false;
                    }

                    if (actorUserId == lastOfferedBy)
                    {
                        message = "Kendi gönderdiğiniz teklifi kendiniz onaylayamazsınız; karşı tarafın onayı bekleniyor.";
                        return false;
                    }

                    // 1) Kabul edilen teklifi 'accepted' yap ve 24 saatlik rezervasyon penceresini başlat
                    using (var accCmd = new NpgsqlCommand(@"
                        UPDATE offers
                        SET status = 'accepted',
                            expires_at = NULL,
                            reserved_until = CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL
                        WHERE offer_id = @oid", conn, tr))
                    {
                        accCmd.Parameters.AddWithValue("@hrs", reserveHours);
                        accCmd.Parameters.AddWithValue("@oid", offerId);
                        accCmd.ExecuteNonQuery();
                    }

                    // 2) Aynı ürüne ait diğer aktif teklifleri 'suspended' yap ve KALAN SÜRELERİNİ (saniye) dondur
                    using (var suspCmd = new NpgsqlCommand(@"
                        UPDATE offers
                        SET status = 'suspended',
                            remaining_seconds = GREATEST(60, EXTRACT(EPOCH FROM (expires_at - CURRENT_TIMESTAMP))::BIGINT),
                            expires_at = NULL
                        WHERE product_id = @pid
                          AND offer_id <> @oid
                          AND status IN ('pending', 'countered')", conn, tr))
                    {
                        suspCmd.Parameters.AddWithValue("@pid", pid);
                        suspCmd.Parameters.AddWithValue("@oid", offerId);
                        suspCmd.ExecuteNonQuery();
                    }

                    // 3) Alıcıya ve satıcıya bildirim gönder
                    NotificationService.Send(conn, tr, buyerId, "Teklif",
                        "Teklifiniz Kabul Edildi - 24 Saat Rezerve!",
                        $"'{title}' ürünü için {amount:N2} ₺ tutarındaki anlaşma onaylandı. Ürün size {reserveHours} saatliğine rezerve edildi; süresinde ödeme yapmazsanız ihlal kaydı işlenir.",
                        "Offers", offerId);

                    NotificationService.Send(conn, tr, sellerId, "Teklif",
                        "Teklif Onaylandı - Ödeme Bekleniyor",
                        $"'{title}' ürünü alıcıya {reserveHours} saatliğine rezerve edildi. Diğer teklifler geçici olarak askıya alındı.",
                        "Offers", offerId);

                    tr.Commit();
                    message = $"Teklif kabul edildi! Ürün alıcıya {reserveHours} saat rezerve edildi ve diğer teklifler süresi dondurularak askıya alındı.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Hata: " + ex.Message;
                    return false;
                }
            }
        }

        // 4. TEKLİFİ REDDET
        public static bool RejectOffer(int offerId, int actorUserId, out string message)
        {
            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    int buyerId = 0, sellerId = 0;
                    string title = "";

                    using (var sel = new NpgsqlCommand(@"
                        SELECT o.buyer_id, p.seller_id, p.title
                        FROM offers o JOIN products p ON o.product_id = p.product_id
                        WHERE o.offer_id = @oid AND o.status IN ('pending', 'countered')", conn, tr))
                    {
                        sel.Parameters.AddWithValue("@oid", offerId);
                        using (var dr = sel.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                message = "Reddedilebilecek aktif bir teklif bulunamadı.";
                                return false;
                            }
                            buyerId = dr.GetInt32(0);
                            sellerId = dr.GetInt32(1);
                            title = dr.GetString(2);
                        }
                    }

                    if (actorUserId != buyerId && actorUserId != sellerId)
                    {
                        message = "Yetkisiz işlem.";
                        return false;
                    }

                    using (var upd = new NpgsqlCommand("UPDATE offers SET status = 'rejected', expires_at = NULL WHERE offer_id = @oid", conn, tr))
                    {
                        upd.Parameters.AddWithValue("@oid", offerId);
                        upd.ExecuteNonQuery();
                    }

                    int notifyId = (actorUserId == sellerId) ? buyerId : sellerId;
                    NotificationService.Send(conn, tr, notifyId, "Teklif",
                        "Teklif Reddedildi",
                        $"'{title}' ürünü için yapılan pazarlık teklifi reddedildi.",
                        "Offers", offerId);

                    tr.Commit();
                    message = "Teklif reddedildi.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Hata: " + ex.Message;
                    return false;
                }
            }
        }
    }
}