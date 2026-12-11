using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class CartService
    {
        public class CheckoutItem
        {
            public int CartItemId { get; set; }
            public int ProductId { get; set; }
            public int SellerId { get; set; }
            public string Title { get; set; }
            public int Quantity { get; set; }
            public int Stock { get; set; }
            public decimal UnitPrice { get; set; }
            public int? AcceptedOfferId { get; set; }
        }

        // 1. ÖDEME EKRANINA GEÇERKEN TEKİL ÜRÜNLERİ 15 DK KİLİTLE (30 DK BEKLEME KURALI DAHİL)
        public static List<string> LockEligibleItemsForCheckout(int buyerId)
        {
            var warnings = new List<string>();
            int lockMinutes = ParameterService.GetInt("PAYMENT_LOCK_MINUTES", 15);

            using (var conn = DbHelper.GetConnection())
            {
                // Önce süresi dolmuş eski kilitleri temizle
                using (var clean = new NpgsqlCommand(@"
                    UPDATE products SET locked_by = NULL, lock_expires_at = NULL
                    WHERE locked_by IS NOT NULL AND lock_expires_at <= CURRENT_TIMESTAMP", conn))
                {
                    clean.ExecuteNonQuery();
                }

                // Kullanıcının sepetindeki ürünleri çek
                var items = new List<(int pid, string title, int stock, int? lockedBy, DateTime? lockExp, bool hasOfferReserve)>();
                string sql = @"
                    SELECT p.product_id, p.title, p.stock, p.locked_by, p.lock_expires_at,
                           EXISTS(
                               SELECT 1 FROM offers o 
                               WHERE o.product_id = p.product_id AND o.buyer_id = @uid 
                                 AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP
                           ) AS has_reserve
                    FROM cart_items ci
                    JOIN products p ON ci.product_id = p.product_id
                    WHERE ci.user_id = @uid";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", buyerId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            items.Add((
                                dr.GetInt32(0),
                                dr.GetString(1),
                                dr.GetInt32(2),
                                dr.IsDBNull(3) ? (int?)null : dr.GetInt32(3),
                                dr.IsDBNull(4) ? (DateTime?)null : dr.GetDateTime(4),
                                dr.GetBoolean(5)
                            ));
                        }
                    }
                }

                foreach (var it in items)
                {
                    // Çoklu stoklu ürünlerde kilitleme gerekmez
                    if (it.stock > 1) continue;

                    // Başka kullanıcıda aktif kilit varsa uyarı listesine ekle
                    if (it.lockedBy.HasValue && it.lockedBy.Value != buyerId && it.lockExp > DateTime.Now)
                    {
                        warnings.Add($"• '{it.title}' şu an başka bir alıcının ödeme ekranında kilitli (Ödeme dışı bırakılıp sepette tutulacak).");
                        continue;
                    }

                    // Teklifle rezerve edildiyse 30 dk bekleme kuralından muaftır
                    if (!it.hasOfferReserve)
                    {
                        using (var cdCmd = new NpgsqlCommand(@"
                            SELECT cooldown_until FROM product_lock_cooldowns
                            WHERE user_id = @uid AND product_id = @pid AND cooldown_until > CURRENT_TIMESTAMP
                            ORDER BY cooldown_until DESC LIMIT 1", conn))
                        {
                            cdCmd.Parameters.AddWithValue("@uid", buyerId);
                            cdCmd.Parameters.AddWithValue("@pid", it.pid);
                            var res = cdCmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                DateTime until = Convert.ToDateTime(res);
                                warnings.Add($"• '{it.title}' için önceki ödeme kilidiniz dolduğu için {until:HH:mm} saatine kadar tekrar kilitlenemez (Sepette kalacak).");
                                continue;
                            }
                        }
                    }

                    // 15 dakikalık ödeme kilidini uygula
                    using (var lockCmd = new NpgsqlCommand(@"
                        UPDATE products 
                        SET locked_by = @uid, lock_expires_at = CURRENT_TIMESTAMP + (@mins || ' minutes')::INTERVAL
                        WHERE product_id = @pid AND (locked_by IS NULL OR locked_by = @uid)", conn))
                    {
                        lockCmd.Parameters.AddWithValue("@uid", buyerId);
                        lockCmd.Parameters.AddWithValue("@mins", lockMinutes);
                        lockCmd.Parameters.AddWithValue("@pid", it.pid);
                        lockCmd.ExecuteNonQuery();
                    }
                }
            }

            return warnings;
        }

        // 2. KARMA SEPET ÖDEMESİ: SATICI BAZLI AYRI SİPARİŞ + KİLİTLİ ÜRÜNÜ SEPETTE BIRAKMA
        public static bool ProcessMultiSellerCheckout(int buyerId, string shippingAddress, out string summaryMessage)
        {
            int shipDays = ParameterService.GetInt("SELLER_SHIPPING_DAYS", 3);

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    var payableItems = new List<CheckoutItem>();
                    var skippedTitles = new List<string>();

                    string sql = @"
                        SELECT ci.cart_item_id, p.product_id, p.seller_id, p.title, ci.quantity, p.stock,
                               COALESCE(
                                   (SELECT COALESCE(o.offer_amount, o.offered_price) FROM offers o 
                                    WHERE o.product_id = p.product_id AND o.buyer_id = @uid 
                                      AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP 
                                    ORDER BY o.offer_id DESC LIMIT 1),
                                   p.price
                               ) AS final_price,
                               (SELECT o.offer_id FROM offers o 
                                WHERE o.product_id = p.product_id AND o.buyer_id = @uid 
                                  AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP 
                                ORDER BY o.offer_id DESC LIMIT 1) AS offer_id,
                               p.locked_by,
                               p.lock_expires_at,
                               EXISTS(
                                   SELECT 1 FROM product_lock_cooldowns cd 
                                   WHERE cd.user_id = @uid AND cd.product_id = p.product_id AND cd.cooldown_until > CURRENT_TIMESTAMP
                               ) AS in_cooldown
                        FROM cart_items ci
                        JOIN products p ON ci.product_id = p.product_id
                        WHERE ci.user_id = @uid
                        FOR UPDATE OF p";

                    using (var cmd = new NpgsqlCommand(sql, conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@uid", buyerId);
                        using (var dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                int cid = dr.GetInt32(0);
                                int pid = dr.GetInt32(1);
                                int sid = dr.GetInt32(2);
                                string title = dr.GetString(3);
                                int qty = dr.GetInt32(4);
                                int stock = dr.GetInt32(5);
                                decimal unitPrice = dr.GetDecimal(6);
                                int? offerId = dr.IsDBNull(7) ? (int?)null : dr.GetInt32(7);
                                int? lockedBy = dr.IsDBNull(8) ? (int?)null : dr.GetInt32(8);
                                DateTime? lockExp = dr.IsDBNull(9) ? (DateTime?)null : dr.GetDateTime(9);
                                bool inCooldown = dr.GetBoolean(10);

                                // Stok yetersizse veya başka alıcıda kilitliyse veya cooldown varsa ödeme dışı bırak (sepette kalsın)
                                bool lockedByOther = lockedBy.HasValue && lockedBy.Value != buyerId && lockExp > DateTime.Now;
                                bool blockedByCooldown = (stock == 1 && !offerId.HasValue && inCooldown);

                                if (stock < qty || lockedByOther || blockedByCooldown)
                                {
                                    skippedTitles.Add(title);
                                    continue;
                                }

                                payableItems.Add(new CheckoutItem
                                {
                                    CartItemId = cid,
                                    ProductId = pid,
                                    SellerId = sid,
                                    Title = title,
                                    Quantity = qty,
                                    Stock = stock,
                                    UnitPrice = unitPrice,
                                    AcceptedOfferId = offerId
                                });
                            }
                        }
                    }

                    if (payableItems.Count == 0)
                    {
                        summaryMessage = "Sepetinizde şu an ödemesi tamamlanabilecek müsait ürün bulunmuyor (Kilitli/beklemedeki ürünler sepette bırakıldı).";
                        return false;
                    }

                    // SATICI BAZLI GRUPLAMA: Her satıcı için ayrı sipariş (order_id) oluştur
                    var sellerGroups = payableItems.GroupBy(x => x.SellerId).ToList();
                    var createdOrderIds = new List<int>();

                    foreach (var group in sellerGroups)
                    {
                        int sellerId = group.Key;
                        decimal groupTotal = group.Sum(x => x.Quantity * x.UnitPrice);

                        int orderId = 0;
                        using (var ordCmd = new NpgsqlCommand(@"
                            INSERT INTO orders (buyer_id, total_amount, status, shipping_address, ship_deadline)
                            VALUES (@bid, @tot, 'Escrow (Güvende)', @addr, CURRENT_TIMESTAMP + (@days || ' days')::INTERVAL)
                            RETURNING order_id", conn, tr))
                        {
                            ordCmd.Parameters.AddWithValue("@bid", buyerId);
                            ordCmd.Parameters.AddWithValue("@tot", groupTotal);
                            ordCmd.Parameters.AddWithValue("@addr", shippingAddress ?? "Kayıtlı Teslimat Adresi");
                            ordCmd.Parameters.AddWithValue("@days", shipDays);
                            orderId = Convert.ToInt32(ordCmd.ExecuteScalar());
                        }

                        createdOrderIds.Add(orderId);

                        foreach (var item in group)
                        {
                            // Sipariş kalemi ekle
                            using (var itemCmd = new NpgsqlCommand(@"
                                INSERT INTO order_items (order_id, product_id, quantity, unit_price)
                                VALUES (@oid, @pid, @qty, @price)", conn, tr))
                            {
                                itemCmd.Parameters.AddWithValue("@oid", orderId);
                                itemCmd.Parameters.AddWithValue("@pid", item.ProductId);
                                itemCmd.Parameters.AddWithValue("@qty", item.Quantity);
                                itemCmd.Parameters.AddWithValue("@price", item.UnitPrice);
                                itemCmd.ExecuteNonQuery();
                            }

                            // Stok düş ve kilidi temizle
                            using (var stkCmd = new NpgsqlCommand(@"
                                UPDATE products 
                                SET stock = stock - @qty, locked_by = NULL, lock_expires_at = NULL
                                WHERE product_id = @pid", conn, tr))
                            {
                                stkCmd.Parameters.AddWithValue("@qty", item.Quantity);
                                stkCmd.Parameters.AddWithValue("@pid", item.ProductId);
                                stkCmd.ExecuteNonQuery();
                            }

                            // Kabul edilmiş pazarlık teklifiyle alındıysa teklifi 'used' yap
                            if (item.AcceptedOfferId.HasValue)
                            {
                                using (var offCmd = new NpgsqlCommand("UPDATE offers SET status = 'used', reserved_until = NULL WHERE offer_id = @oid", conn, tr))
                                {
                                    offCmd.Parameters.AddWithValue("@oid", item.AcceptedOfferId.Value);
                                    offCmd.ExecuteNonQuery();
                                }
                            }

                            // Satın alınan ürünü sepetten sil (ödenemeyenler sepette kalır!)
                            using (var delCart = new NpgsqlCommand("DELETE FROM cart_items WHERE cart_item_id = @cid", conn, tr))
                            {
                                delCart.Parameters.AddWithValue("@cid", item.CartItemId);
                                delCart.ExecuteNonQuery();
                            }
                        }

                        // Satıcıya yeni Escrow sipariş bildirimi gönder
                        NotificationService.Send(conn, tr, sellerId, "Sipariş",
                            $"Yeni Sipariş Alındı (#{orderId})",
                            $"#{orderId} numaralı siparişiniz ({groupTotal:N2} ₺) Escrow güvencesiyle ödendi. {shipDays} iş günü içinde kargoya vermelisiniz.",
                            "Orders", orderId);
                    }

                    tr.Commit();

                    summaryMessage = $"{createdOrderIds.Count} satıcı için ayrı sipariş oluşturuldu (Sipariş No: #{string.Join(", #", createdOrderIds)}).";
                    if (skippedTitles.Count > 0)
                    {
                        summaryMessage += "\n\nŞu ürünler kilit/bekleme süresi nedeniyle ödeme dışı bırakılıp sepetinizde korundu:\n• " + string.Join("\n• ", skippedTitles);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    summaryMessage = "Ödeme işlemi sırasında hata: " + ex.Message;
                    return false;
                }
            }
        }
    }
}