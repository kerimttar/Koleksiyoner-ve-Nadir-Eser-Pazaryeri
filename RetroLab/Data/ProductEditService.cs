using System;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class ProductEditService
    {
        // 1. ÜRÜN DÜZENLEME / SİLME KİLİT KONTROLÜ (Ekran 15)
        // Ödeme kilidinde, rezervede, açık siparişte veya teklif almış müzayedede FALSE döner
        public static bool CanModifyOrDeleteProduct(int productId, out string blockReason)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT 
                        p.locked_by,
                        p.lock_expires_at,
                        p.sale_type,
                        p.highest_bidder_id,
                        EXISTS(SELECT 1 FROM offers o WHERE o.product_id = p.product_id AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP) AS is_reserved,
                        EXISTS(
                            SELECT 1 FROM orders ord 
                            JOIN order_items oi ON ord.order_id = oi.order_id 
                            WHERE oi.product_id = p.product_id 
                              AND ord.status IN ('Escrow (Güvende)', 'Kargoda', 'İtirazlı (Admin İncelemesinde)')
                        ) AS has_open_order,
                        EXISTS(SELECT 1 FROM bids b WHERE b.product_id = p.product_id) AS has_bids
                    FROM products p
                    WHERE p.product_id = @pid";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            blockReason = "Ürün bulunamadı.";
                            return false;
                        }

                        int? lockedBy = dr.IsDBNull(0) ? (int?)null : dr.GetInt32(0);
                        DateTime? lockExp = dr.IsDBNull(1) ? (DateTime?)null : dr.GetDateTime(1);
                        string saleType = dr.IsDBNull(2) ? "fixed" : dr.GetString(2);
                        bool isReserved = dr.GetBoolean(4);
                        bool hasOpenOrder = dr.GetBoolean(5);
                        bool hasBids = dr.GetBoolean(6);

                        if (lockedBy.HasValue && lockExp.HasValue && lockExp.Value > DateTime.Now)
                        {
                            blockReason = "Bu ürün şu an bir alıcının ödeme ekranında (15 dk kilitli) olduğu için düzenlenemez veya silinemez.";
                            return false;
                        }

                        if (isReserved)
                        {
                            blockReason = "Bu ürün kabul edilmiş bir pazarlık teklifi nedeniyle 24 saat rezerve altında olduğu için düzenlenemez veya silinemez.";
                            return false;
                        }

                        if (hasOpenOrder)
                        {
                            blockReason = "Bu ürüne ait açık (Escrow / Kargoda / İtirazlı) bir sipariş bulunduğu için düzenlenemez veya silinemez.";
                            return false;
                        }

                        if (saleType == "auction" && hasBids)
                        {
                            blockReason = "Teklif (pey) almış bir açık artırma ilanı düzenlenemez veya silinemez.";
                            return false;
                        }
                    }
                }
            }

            blockReason = null;
            return true;
        }

        // 2. ÜRÜN GÜNCELLEME (Fiyat değişimi anında uygulanır; Onaylı Nadir Eserde menşe/açıklama/görsel değişirse İncelemeye düşer)
        public static bool UpdateProduct(
            int productId,
            int sellerId,
            string newTitle,
            decimal newPrice,
            int newStock,
            string newDesc,
            string newOrigin,
            string newImagePath,
            out string resultMessage)
        {
            if (!CanModifyOrDeleteProduct(productId, out string blockReason))
            {
                resultMessage = blockReason;
                return false;
            }

            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    bool rareApproved = false;
                    string oldTitle = "", oldDesc = "", oldOrigin = "", oldImage = "";

                    using (var sel = new NpgsqlCommand(@"
                        SELECT COALESCE(rare_approved, FALSE), title, COALESCE(description, ''), COALESCE(origin, ''), COALESCE(image_path, '')
                        FROM products WHERE product_id = @pid AND seller_id = @sid FOR UPDATE", conn, tr))
                    {
                        sel.Parameters.AddWithValue("@pid", productId);
                        sel.Parameters.AddWithValue("@sid", sellerId);
                        using (var dr = sel.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                resultMessage = "Ürün bulunamadı veya bu ürün üzerinde yetkiniz yok.";
                                return false;
                            }
                            rareApproved = dr.GetBoolean(0);
                            oldTitle = dr.GetString(1);
                            oldDesc = dr.GetString(2);
                            oldOrigin = dr.GetString(3);
                            oldImage = dr.GetString(4);
                        }
                    }

                    bool sensitiveChanged =
                        (oldDesc.Trim() != (newDesc ?? "").Trim()) ||
                        (oldOrigin.Trim() != (newOrigin ?? "").Trim()) ||
                        (oldImage.Trim() != (newImagePath ?? "").Trim());

                    // Onaylı Nadir Eser ise ve menşe/açıklama/görsel değiştiyse:
                    // Eski onaylı sürüm snapshot'ta korunur, yeni içerik 'PENDING_REVIEW' olarak admin onayına gider, bekleyen teklifler askıya alınır!
                    if (rareApproved && sensitiveChanged)
                    {
                        using (var updRare = new NpgsqlCommand(@"
                            UPDATE products
                            SET title = @title,
                                price = @price,
                                stock = @stock,
                                approval_status = 'PENDING_REVIEW',
                                approved_snapshot_title = COALESCE(approved_snapshot_title, @oldTitle),
                                approved_snapshot_desc = COALESCE(approved_snapshot_desc, @oldDesc),
                                approved_snapshot_origin = COALESCE(approved_snapshot_origin, @oldOrigin),
                                approved_snapshot_image = COALESCE(approved_snapshot_image, @oldImg),
                                pending_desc = @newDesc,
                                pending_origin = @newOrigin,
                                pending_image = @newImg
                            WHERE product_id = @pid", conn, tr))
                        {
                            updRare.Parameters.AddWithValue("@title", newTitle);
                            updRare.Parameters.AddWithValue("@price", newPrice);
                            updRare.Parameters.AddWithValue("@stock", newStock);
                            updRare.Parameters.AddWithValue("@oldTitle", oldTitle);
                            updRare.Parameters.AddWithValue("@oldDesc", oldDesc);
                            updRare.Parameters.AddWithValue("@oldOrigin", oldOrigin);
                            updRare.Parameters.AddWithValue("@oldImg", oldImage);
                            updRare.Parameters.AddWithValue("@newDesc", newDesc ?? "");
                            updRare.Parameters.AddWithValue("@newOrigin", newOrigin ?? "");
                            updRare.Parameters.AddWithValue("@newImg", newImagePath ?? "");
                            updRare.Parameters.AddWithValue("@pid", productId);
                            updRare.ExecuteNonQuery();
                        }

                        // Bekleyen teklifleri askıya al (kalan sürelerini dondur)
                        using (var susp = new NpgsqlCommand(@"
                            UPDATE offers
                            SET status = 'suspended',
                                remaining_seconds = GREATEST(60, EXTRACT(EPOCH FROM (expires_at - CURRENT_TIMESTAMP))::BIGINT),
                                expires_at = NULL
                            WHERE product_id = @pid AND status IN ('pending', 'countered')", conn, tr))
                        {
                            susp.Parameters.AddWithValue("@pid", productId);
                            susp.ExecuteNonQuery();
                        }

                        tr.Commit();
                        resultMessage = "Fiyat/stok güncellendi. Onaylı nadir eserde açıklama, menşe veya görsel değişikliği yapıldığı için revizyon Admin incelemesine gönderildi ve bekleyen teklifler askıya alındı. Admin reddederse önceki onaylı sürüm yayında kalmaya devam edecektir.";
                        return true;
                    }

                    // Normal ürün veya onaylı nadir eserde SADECE fiyat/stok/başlık değişikliği -> Yeniden onay gerekmeden anında yayınlanır
                    using (var updNormal = new NpgsqlCommand(@"
                        UPDATE products
                        SET title = @title,
                            price = @price,
                            stock = @stock,
                            description = @desc,
                            origin = @origin,
                            image_path = @img
                        WHERE product_id = @pid", conn, tr))
                    {
                        updNormal.Parameters.AddWithValue("@title", newTitle);
                        updNormal.Parameters.AddWithValue("@price", newPrice);
                        updNormal.Parameters.AddWithValue("@stock", newStock);
                        updNormal.Parameters.AddWithValue("@desc", newDesc ?? "");
                        updNormal.Parameters.AddWithValue("@origin", newOrigin ?? "");
                        updNormal.Parameters.AddWithValue("@img", newImagePath ?? "");
                        updNormal.Parameters.AddWithValue("@pid", productId);
                        updNormal.ExecuteNonQuery();
                    }

                    tr.Commit();
                    resultMessage = "Ürün bilgileri başarıyla güncellendi (Yeniden admin onayı gerekmedi).";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    resultMessage = "Güncelleme hatası: " + ex.Message;
                    return false;
                }
            }
        }

        // 3. ADMIN NADİR ESER REVİZYON KARARI (Onayla veya Reddet -> Reddedilirse önceki onaylı sürüm yayında kalır!)
        public static void ResolveRareRevision(int productId, bool approveRevision)
        {
            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                if (approveRevision)
                {
                    // Yeni revizyonu ana alanlara geçir ve snapshot'ı temizle
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE products
                        SET description = COALESCE(pending_desc, description),
                            origin = COALESCE(pending_origin, origin),
                            image_path = COALESCE(pending_image, image_path),
                            approval_status = 'APPROVED',
                            approved_snapshot_title = NULL,
                            approved_snapshot_desc = NULL,
                            approved_snapshot_origin = NULL,
                            approved_snapshot_image = NULL,
                            pending_desc = NULL,
                            pending_origin = NULL,
                            pending_image = NULL
                        WHERE product_id = @pid", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@pid", productId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Admin reddetti: Önceki onaylı sürüm zaten ana kolonlarda duruyor, bekleyen revizyonu silip durumu APPROVED yap
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE products
                        SET approval_status = 'APPROVED',
                            approved_snapshot_title = NULL,
                            approved_snapshot_desc = NULL,
                            approved_snapshot_origin = NULL,
                            approved_snapshot_image = NULL,
                            pending_desc = NULL,
                            pending_origin = NULL,
                            pending_image = NULL
                        WHERE product_id = @pid", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@pid", productId);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Askıya alınan teklifleri kalan süreleriyle yeniden uyandır
                using (var wake = new NpgsqlCommand(@"
                    UPDATE offers
                    SET status = 'pending',
                        expires_at = CURRENT_TIMESTAMP + (COALESCE(remaining_seconds, 86400) || ' seconds')::INTERVAL,
                        remaining_seconds = NULL
                    WHERE product_id = @pid AND status = 'suspended'", conn, tr))
                {
                    wake.Parameters.AddWithValue("@pid", productId);
                    wake.ExecuteNonQuery();
                }

                tr.Commit();
            }
        }
    }
}