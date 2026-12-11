using System;
using System.Collections.Generic;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class AccountAndStoreService
    {
        // 1. MAĞAZA BAŞVURUSU ÖNCESİ KONTROL (90 Gün Yetki Geri Alma + Reddedilen Başvuru Gerekçesi)
        public static bool CanApplyForStore(int userId, out string statusBannerMessage)
        {
            int reapplyDays = ParameterService.GetInt("REVOKED_REAPPLY_DAYS", 90);

            using (var conn = DbHelper.GetConnection())
            {
                // A) Kullanıcının satıcı yetkisi kalıcı olarak geri alınmış mı?
                using (var uCmd = new NpgsqlCommand(@"
                    SELECT seller_revoked_at, COALESCE(seller_reapply_override, FALSE), role
                    FROM users WHERE user_id = @uid", conn))
                {
                    uCmd.Parameters.AddWithValue("@uid", userId);
                    using (var dr = uCmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            statusBannerMessage = "Kullanıcı kaydı bulunamadı.";
                            return false;
                        }

                        DateTime? revokedAt = dr.IsDBNull(0) ? (DateTime?)null : dr.GetDateTime(0);
                        bool hasOverride = dr.GetBoolean(1);
                        string role = dr.GetString(2);

                        if (role == "seller")
                        {
                            statusBannerMessage = "Hesabınızda zaten aktif bir satıcı/mağaza yetkisi bulunmaktadır.";
                            return false;
                        }

                        if (revokedAt.HasValue && !hasOverride)
                        {
                            DateTime unlockDate = revokedAt.Value.AddDays(reapplyDays);
                            if (DateTime.Now < unlockDate)
                            {
                                int kalanGun = (int)Math.Ceiling((unlockDate - DateTime.Now).TotalDays);
                                statusBannerMessage = $"Satıcı yetkiniz kalıcı olarak geri alındığı için {unlockDate:dd.MM.yyyy} tarihine kadar ({kalanGun} gün daha) veya Ana Admin özel izni olmadan yeniden başvuramazsınız.";
                                return false;
                            }
                        }
                    }
                }

                // B) Bekleyen veya daha önce reddedilmiş başvurusu var mı?
                using (var appCmd = new NpgsqlCommand(@"
                    SELECT status, COALESCE(rejection_reason, 'Belirtilmedi')
                    FROM seller_applications
                    WHERE user_id = @uid
                    ORDER BY application_id DESC LIMIT 1", conn))
                {
                    appCmd.Parameters.AddWithValue("@uid", userId);
                    using (var dr = appCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string appStatus = dr.GetString(0);
                            string reason = dr.GetString(1);

                            if (appStatus == "PENDING")
                            {
                                statusBannerMessage = "Halihazırda admin incelemesinde bekleyen bir mağaza başvurunuz var.";
                                return false;
                            }

                            if (appStatus == "REJECTED")
                            {
                                // Reddedilen kullanıcı gerekçeyi görür ve bilgilerini düzeltip yeniden başvurabilir!
                                statusBannerMessage = $"Önceki başvurunuz reddedildi.\nRet Gerekçesi: {reason}\nBilgilerinizi düzelterek yeniden başvuru gönderebilirsiniz.";
                                return true;
                            }
                        }
                    }
                }
            }

            statusBannerMessage = "Mağaza başvurusu yapmaya uygunsunuz.";
            return true;
        }

        // 2. MAĞAZA BAŞVURUSU GÖNDER / DÜZELTİP YENİDEN BAŞVUR
        public static bool SubmitStoreApplication(int userId, string storeName, string taxOrIdNo, string iban, string description, out string message)
        {
            if (!CanApplyForStore(userId, out string checkMsg))
            {
                message = checkMsg;
                return false;
            }

            string cleanIban = (iban ?? "").Replace(" ", "").ToUpperInvariant();
            if (!cleanIban.StartsWith("TR") || cleanIban.Length != 26)
            {
                message = "Geçerli bir TR IBAN numarası girmelisiniz (TR ile başlayan 26 hane).";
                return false;
            }

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    using (var ins = new NpgsqlCommand(@"
                        INSERT INTO seller_applications (user_id, store_name, tax_or_id_no, iban, description, status)
                        VALUES (@uid, @sname, @tax, @iban, @desc, 'PENDING')", conn, tr))
                    {
                        ins.Parameters.AddWithValue("@uid", userId);
                        ins.Parameters.AddWithValue("@sname", storeName.Trim());
                        ins.Parameters.AddWithValue("@tax", taxOrIdNo.Trim());
                        ins.Parameters.AddWithValue("@iban", cleanIban);
                        ins.Parameters.AddWithValue("@desc", description ?? "");
                        ins.ExecuteNonQuery();
                    }

                    using (var uUpd = new NpgsqlCommand("UPDATE users SET iban = @iban, iban_status = 'PENDING' WHERE user_id = @uid", conn, tr))
                    {
                        uUpd.Parameters.AddWithValue("@iban", cleanIban);
                        uUpd.Parameters.AddWithValue("@uid", userId);
                        uUpd.ExecuteNonQuery();
                    }

                    tr.Commit();
                    message = "Mağaza başvurunuz admin onayına gönderildi. IBAN doğrulama durumu 'Beklemede' olarak kaydedildi.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Başvuru hatası: " + ex.Message;
                    return false;
                }
            }
        }

        // 3. SATICI IBAN DEĞİŞİKLİĞİ -> OTOMATİK 'PENDING' (BEKLEMEDE) OLUR, ONAYLANANA KADAR ÖDEME BLOKE EDİLİR
        public static bool UpdateSellerIban(int userId, string newIban, out string message)
        {
            string cleanIban = (newIban ?? "").Replace(" ", "").ToUpperInvariant();
            if (!cleanIban.StartsWith("TR") || cleanIban.Length != 26)
            {
                message = "Geçersiz IBAN formatı! TR ile başlayan 26 haneli IBAN giriniz.";
                return false;
            }

            using (var conn = DbHelper.GetConnection())
            {
                string currentIban = "";
                using (var chk = new NpgsqlCommand("SELECT COALESCE(iban, '') FROM users WHERE user_id = @uid", conn))
                {
                    chk.Parameters.AddWithValue("@uid", userId);
                    currentIban = Convert.ToString(chk.ExecuteScalar());
                }

                if (currentIban == cleanIban)
                {
                    message = "Girdiğiniz IBAN zaten mevcut IBAN ile aynı.";
                    return false;
                }

                using (var upd = new NpgsqlCommand(@"
                    UPDATE users 
                    SET iban = @iban, iban_status = 'PENDING' 
                    WHERE user_id = @uid", conn))
                {
                    upd.Parameters.AddWithValue("@iban", cleanIban);
                    upd.Parameters.AddWithValue("@uid", userId);
                    upd.ExecuteNonQuery();
                }

                NotificationService.Send(userId, "Sistem", "IBAN Güncellendi - Doğrulama Bekleniyor",
                    $"Yeni IBAN bilginiz ({cleanIban}) kaydedildi. Muhasebe Admini onaylayana kadar yeni IBAN hesabınıza hak ediş ödemesi yapılmayacaktır.",
                    "Profile", userId);

                message = "IBAN güncellendi ve doğrulama durumu otomatik olarak 'Beklemede' (PENDING) yapıldı. Onaylanana kadar bu IBAN'a ödeme aktarılmayacaktır.";
                return true;
            }
        }

        // 4. HESAP SİLME KISITI DENETİMİ (Ekran 4: Tüm Engelleyen Kalemleri Tek Tek Listeler)
        public static List<string> GetAccountDeletionBlockers(int userId)
        {
            var blockers = new List<string>();

            using (var conn = DbHelper.GetConnection())
            {
                // A) Alıcı veya Satıcı olarak Açık Sipariş / Escrow Bakiyesi
                string ordSql = @"
                    SELECT COUNT(DISTINCT o.order_id)
                    FROM orders o
                    LEFT JOIN order_items oi ON o.order_id = oi.order_id
                    LEFT JOIN products p ON oi.product_id = p.product_id
                    WHERE (o.buyer_id = @uid OR p.seller_id = @uid)
                      AND o.status IN ('Escrow (Güvende)', 'Kargoda', 'İtirazlı (Admin İncelemesinde)')";
                using (var cmd = new NpgsqlCommand(ordSql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    int openOrders = Convert.ToInt32(cmd.ExecuteScalar());
                    if (openOrders > 0)
                        blockers.Add($"• {openOrders} adet açık siparişiniz veya Escrow havuzunda bekleyen bakiyeniz bulunuyor.");
                }

                // B) Aktif Pazarlık Teklifi veya 24 Saat Rezervasyonu (Alıcı veya Satıcı tarafında)
                string offSql = @"
                    SELECT COUNT(*)
                    FROM offers o
                    JOIN products p ON o.product_id = p.product_id
                    WHERE (o.buyer_id = @uid OR p.seller_id = @uid)
                      AND o.status IN ('pending', 'countered', 'accepted', 'suspended')";
                using (var cmd = new NpgsqlCommand(offSql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    int activeOffers = Convert.ToInt32(cmd.ExecuteScalar());
                    if (activeOffers > 0)
                        blockers.Add($"• {activeOffers} adet aktif pazarlık teklifiniz veya rezervasyon işleminiz devam ediyor.");
                }

                // C) Üzerinde Aktif 15 Dk Ödeme Kilidi Bulunan Ürün
                using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM products WHERE locked_by = @uid AND lock_expires_at > CURRENT_TIMESTAMP", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    int activeLocks = Convert.ToInt32(cmd.ExecuteScalar());
                    if (activeLocks > 0)
                        blockers.Add($"• Ödeme ekranında kilitli tuttuğunuz {activeLocks} adet ürün bulunuyor.");
                }

                // D) Bloke Durumda Müzayede Teminatı
                using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM auction_deposits WHERE user_id = @uid AND status = 'Blocked'", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    int blockedDeposits = Convert.ToInt32(cmd.ExecuteScalar());
                    if (blockedDeposits > 0)
                        blockers.Add($"• Müzayedede bloke durumda bekleyen {blockedDeposits} adet katılım teminatınız var.");
                }

                // E) Satıcı Olarak Devam Eden veya Teklif Almış Müzayede / Ödeme Süreci
                string aucSql = @"
                    SELECT COUNT(*)
                    FROM products
                    WHERE seller_id = @uid
                      AND sale_type = 'auction'
                      AND stock > 0
                      AND COALESCE(auction_stage, 'ACTIVE') IN ('ACTIVE', 'RESERVE_DECISION', 'WINNER_PAYMENT', 'SECOND_BIDDER')";
                using (var cmd = new NpgsqlCommand(aucSql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    int activeAuctions = Convert.ToInt32(cmd.ExecuteScalar());
                    if (activeAuctions > 0)
                        blockers.Add($"• Satıcı olarak yayında veya sonuçlanma aşamasında olan {activeAuctions} adet açık artırmanız bulunuyor.");
                }
            }

            return blockers;
        }

        // 5. HESAP SİLME İŞLEMİ (Engelleyici kalem yoksa yumuşak silme uygular, geçmiş sipariş/denetim kayıtlarını korur)
        public static bool TryDeleteAccount(int userId, out string message)
        {
            var blockers = GetAccountDeletionBlockers(userId);
            if (blockers.Count > 0)
            {
                message = "Aşağıdaki aktif işlemler tamamlanmadan hesabınız silinemez:\n\n" + string.Join("\n", blockers);
                return false;
            }

            using (var conn = DbHelper.GetConnection())
            using (var cmd = new NpgsqlCommand(@"
                UPDATE users 
                SET is_deleted = TRUE, 
                    email = 'deleted_' || user_id || '_' || email,
                    iban = NULL
                WHERE user_id = @uid", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.ExecuteNonQuery();
            }

            message = "Hesabınız başarıyla kapatıldı. Geçmiş işlem ve denetim kayıtları mevzuat gereği anonimleştirilerek saklandı.";
            return true;
        }
    }
}