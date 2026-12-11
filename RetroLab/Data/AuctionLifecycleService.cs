using System;
using System.Collections.Generic;
using Npgsql;

namespace RetroLab.Data
{
    public static class AuctionLifecycleService
    {
        public static void ProcessAllAuctions()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    var auctionIds = new List<int>();
                    using (var cmd = new NpgsqlCommand(@"
                        SELECT product_id
                        FROM products
                        WHERE COALESCE(sale_type, 'direct') = 'auction'
                          AND stock > 0
                          AND auction_end_time <= CURRENT_TIMESTAMP
                          AND COALESCE(auction_stage, 'ACTIVE') IN ('ACTIVE', 'AWAITING_RESERVE_DECISION', 'WINNER_PAYMENT', 'SECOND_BIDDER_PAYMENT')", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            auctionIds.Add(r.GetInt32(0));
                    }

                    foreach (int pid in auctionIds)
                    {
                        ProcessSingleAuction(conn, pid);
                    }
                }
            }
            catch { }
        }

        private static void ProcessSingleAuction(NpgsqlConnection conn, int productId)
        {
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    string title;
                    int sellerId;
                    decimal? reservePrice;
                    string stage;
                    DateTime? reserveDeadline;
                    DateTime? paymentDeadline;
                    int? firstBidderId;
                    decimal firstBidAmount;
                    int? secondBidderId;
                    decimal secondBidAmount;

                    using (var lockCmd = new NpgsqlCommand(@"
                        SELECT title, seller_id, reserve_price, COALESCE(auction_stage, 'ACTIVE'),
                               reserve_decision_deadline, winner_payment_deadline,
                               highest_bidder_id, COALESCE(current_bid, 0),
                               second_bidder_id, COALESCE(second_highest_bid, 0)
                        FROM products
                        WHERE product_id = @pid AND stock > 0
                        FOR UPDATE", conn, tr))
                    {
                        lockCmd.Parameters.AddWithValue("@pid", productId);
                        using (var r = lockCmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                tr.Rollback();
                                return;
                            }
                            title = r.GetString(0);
                            sellerId = r.GetInt32(1);
                            reservePrice = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2);
                            stage = r.GetString(3);
                            reserveDeadline = r.IsDBNull(4) ? (DateTime?)null : r.GetDateTime(4);
                            paymentDeadline = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5);
                            firstBidderId = r.IsDBNull(6) ? (int?)null : r.GetInt32(6);
                            firstBidAmount = r.GetDecimal(7);
                            secondBidderId = r.IsDBNull(8) ? (int?)null : r.GetInt32(8);
                            secondBidAmount = r.GetDecimal(9);
                        }
                    }

                    DateTime now = DateTime.Now;

                    // 1. MÜZAYEDE YENİ BİTTİ (ACTIVE -> AWAITING_RESERVE_DECISION / WINNER_PAYMENT / UNSOLD)
                    if (stage == "ACTIVE")
                    {
                        var topTwo = new List<(int userId, decimal amount)>();
                        using (var bidCmd = new NpgsqlCommand(@"
                            SELECT bidder_id, MAX(bid_amount) AS max_bid
                            FROM bids
                            WHERE product_id = @pid
                            GROUP BY bidder_id
                            ORDER BY max_bid DESC, MAX(bid_time) ASC
                            LIMIT 2", conn, tr))
                        {
                            bidCmd.Parameters.AddWithValue("@pid", productId);
                            using (var br = bidCmd.ExecuteReader())
                            {
                                while (br.Read())
                                    topTwo.Add((br.GetInt32(0), br.GetDecimal(1)));
                            }
                        }

                        if (topTwo.Count == 0)
                        {
                            // Hiç teklif gelmediyse satışsız kapat ve tüm bloke teminatları çöz
                            using (var up = new NpgsqlCommand(@"
                                UPDATE products
                                SET stock = 0, auction_stage = 'UNSOLD'
                                WHERE product_id = @pid", conn, tr))
                            {
                                up.Parameters.AddWithValue("@pid", productId);
                                up.ExecuteNonQuery();
                            }

                            ReleaseDepositsExcept(conn, tr, productId, null, null);
                            tr.Commit();
                            return;
                        }

                        int top1User = topTwo[0].userId;
                        decimal top1Amt = topTwo[0].amount;
                        int? top2User = topTwo.Count > 1 ? (int?)topTwo[1].userId : null;
                        decimal? top2Amt = topTwo.Count > 1 ? (decimal?)topTwo[1].amount : null;

                        // En yüksek 2 teklif sahibi dışındaki tüm kaybedenlerin teminatları otomatik İade (Released)
                        ReleaseDepositsExcept(conn, tr, productId, top1User, top2User);

                        bool reserveUnmet = reservePrice.HasValue && reservePrice.Value > 0 && top1Amt < reservePrice.Value;

                        if (reserveUnmet)
                        {
                            using (var up = new NpgsqlCommand(@"
                                UPDATE products
                                SET highest_bidder_id = @u1,
                                    current_bid = @b1,
                                    second_bidder_id = @u2,
                                    second_highest_bid = @b2,
                                    auction_stage = 'AWAITING_RESERVE_DECISION',
                                    reserve_decision_deadline = CURRENT_TIMESTAMP + INTERVAL '48 hours'
                                WHERE product_id = @pid", conn, tr))
                            {
                                up.Parameters.AddWithValue("@u1", top1User);
                                up.Parameters.AddWithValue("@b1", top1Amt);
                                up.Parameters.AddWithValue("@u2", (object)top2User ?? DBNull.Value);
                                up.Parameters.AddWithValue("@b2", (object)top2Amt ?? DBNull.Value);
                                up.Parameters.AddWithValue("@pid", productId);
                                up.ExecuteNonQuery();
                            }

                            NotificationService.Send(conn, tr, sellerId, "Müzayede", "Rezerv Fiyat Kararı Bekleniyor (48 Saat)",
                                $"'{title}' müzayedesi {top1Amt:N2} ₺ ile gizli rezerv fiyatın ({reservePrice.Value:N2} ₺) altında tamamlandı. 48 saat içinde Satıcı Panelinden teklifi kabul veya reddedebilirsiniz; yanıt vermezseniz müzayede satışsız kapanır.",
                                "SellerDashboard", productId);
                        }
                        else
                        {
                            using (var up = new NpgsqlCommand(@"
                                UPDATE products
                                SET highest_bidder_id = @u1,
                                    current_bid = @b1,
                                    second_bidder_id = @u2,
                                    second_highest_bid = @b2,
                                    auction_stage = 'WINNER_PAYMENT',
                                    winner_payment_deadline = CURRENT_TIMESTAMP + INTERVAL '48 hours'
                                WHERE product_id = @pid", conn, tr))
                            {
                                up.Parameters.AddWithValue("@u1", top1User);
                                up.Parameters.AddWithValue("@b1", top1Amt);
                                up.Parameters.AddWithValue("@u2", (object)top2User ?? DBNull.Value);
                                up.Parameters.AddWithValue("@b2", (object)top2Amt ?? DBNull.Value);
                                up.Parameters.AddWithValue("@pid", productId);
                                up.ExecuteNonQuery();
                            }

                            NotificationService.Send(conn, tr, top1User, "Müzayede", "Müzayedeyi Kazandınız! (48 Saat Ödeme Süresi)",
                                $"Tebrikler! '{title}' müzayedesini {top1Amt:N2} ₺ ile kazandınız. 48 saat içinde ödemeyi tamamlamazsanız teminatınız kesilir ve hak 2. teklif sahibine devredilir.",
                                "ProductDetail", productId);
                        }

                        tr.Commit();
                        return;
                    }

                    // 2. SATICI 48 SAAT İÇİNDE REZERV KARARI VERMEDİYSE SATIŞSIZ KAPAT & TEMİNATLARI İADE ET
                    if (stage == "AWAITING_RESERVE_DECISION" && reserveDeadline.HasValue && reserveDeadline.Value <= now)
                    {
                        using (var up = new NpgsqlCommand(@"
                            UPDATE products
                            SET stock = 0,
                                auction_stage = 'UNSOLD'
                            WHERE product_id = @pid", conn, tr))
                        {
                            up.Parameters.AddWithValue("@pid", productId);
                            up.ExecuteNonQuery();
                        }

                        ReleaseDepositsExcept(conn, tr, productId, null, null);

                        if (firstBidderId.HasValue)
                        {
                            NotificationService.Send(conn, tr, firstBidderId.Value, "Müzayede", "Müzayede Satışsız Kapandı",
                                $"'{title}' müzayedesinde satıcı 48 saat içinde rezerv kararı vermediği için müzayede satışsız kapandı ve katılım teminatınız iade edildi.",
                                "ProductDetail", productId);
                        }

                        tr.Commit();
                        return;
                    }

                    // 3. 1. KAZANAN 48 SAAT İÇİNDE ÖDEMEDİYSE TEMİNAT KESİLİR, İHLAL İŞLENİR VE 24 SAATLİĞİNE 2. TEKLİF SAHİBİNE DEVREDİLİR
                    if (stage == "WINNER_PAYMENT" && paymentDeadline.HasValue && paymentDeadline.Value <= now)
                    {
                        if (firstBidderId.HasValue)
                        {
                            ForfeitDepositAndRecordViolation(conn, tr, productId, firstBidderId.Value,
                                $"'{title}' müzayedesinde 48 saatlik kazanan ödeme süresi içinde ödeme yapılmadı.");

                            NotificationService.Send(conn, tr, firstBidderId.Value, "Müzayede", "Ödeme Süresi Doldu — Teminat Kesildi",
                                $"'{title}' müzayedesi için 48 saat içinde ödeme yapmadığınızdan katılım teminatınız kesildi, hesabınıza ihlal kaydı işlendi ve satın alma hakkı 2. teklif sahibine devredildi.",
                                "ProductDetail", productId);
                        }

                        if (secondBidderId.HasValue && secondBidAmount > 0)
                        {
                            using (var up = new NpgsqlCommand(@"
                                UPDATE products
                                SET highest_bidder_id = @u2,
                                    current_bid = @b2,
                                    second_bidder_id = NULL,
                                    second_highest_bid = NULL,
                                    auction_stage = 'SECOND_BIDDER_PAYMENT',
                                    winner_payment_deadline = CURRENT_TIMESTAMP + INTERVAL '24 hours'
                                WHERE product_id = @pid", conn, tr))
                            {
                                up.Parameters.AddWithValue("@u2", secondBidderId.Value);
                                up.Parameters.AddWithValue("@b2", secondBidAmount);
                                up.Parameters.AddWithValue("@pid", productId);
                                up.ExecuteNonQuery();
                            }

                            NotificationService.Send(conn, tr, secondBidderId.Value, "Müzayede", "Satın Alma Hakkı Size Devredildi! (24 Saat)",
                                $"'{title}' müzayedesinin 1. kazananı ödeme yapmadığı için satın alma hakkı 24 saatliğine kendi teklif tutarınızdan ({secondBidAmount:N2} ₺) size devredildi!",
                                "ProductDetail", productId);
                        }
                        else
                        {
                            using (var up = new NpgsqlCommand(@"
                                UPDATE products
                                SET stock = 0,
                                    auction_stage = 'UNSOLD'
                                WHERE product_id = @pid", conn, tr))
                            {
                                up.Parameters.AddWithValue("@pid", productId);
                                up.ExecuteNonQuery();
                            }

                            ReleaseDepositsExcept(conn, tr, productId, null, null);
                        }

                        tr.Commit();
                        return;
                    }

                    // 4. 2. TEKLİF SAHİBİ DE 24 SAAT İÇİNDE ÖDEMEDİYSE TEMİNAT KESİLİR, İHLAL İŞLENİR VE SATIŞSIZ KAPANIR
                    if (stage == "SECOND_BIDDER_PAYMENT" && paymentDeadline.HasValue && paymentDeadline.Value <= now)
                    {
                        if (firstBidderId.HasValue)
                        {
                            ForfeitDepositAndRecordViolation(conn, tr, productId, firstBidderId.Value,
                                $"'{title}' müzayedesinde 2. teklif sahibi olarak tanınan 24 saatlik ödeme süresi içinde ödeme yapılmadı.");

                            NotificationService.Send(conn, tr, firstBidderId.Value, "Müzayede", "24 Saatlik Ödeme Süresi Doldu — Teminat Kesildi",
                                $"'{title}' müzayedesi için tanınan 24 saatlik devir ödeme süresini kaçırdığınızdan teminatınız kesildi ve hesabınıza ihlal kaydı işlendi.",
                                "ProductDetail", productId);
                        }

                        using (var up = new NpgsqlCommand(@"
                            UPDATE products
                            SET stock = 0,
                                auction_stage = 'UNSOLD'
                            WHERE product_id = @pid", conn, tr))
                        {
                            up.Parameters.AddWithValue("@pid", productId);
                            up.ExecuteNonQuery();
                        }

                        tr.Commit();
                        return;
                    }

                    tr.Rollback();
                }
                catch
                {
                    try { tr.Rollback(); } catch { }
                }
            }
        }

        public static void ReleaseDepositsExcept(NpgsqlConnection conn, NpgsqlTransaction tr, int productId, int? keepUser1, int? keepUser2)
        {
            using (var cmd = new NpgsqlCommand(@"
                UPDATE auction_deposits
                SET status = 'Released'
                WHERE product_id = @pid
                  AND status = 'Blocked'
                  AND (@u1 IS NULL OR user_id <> @u1)
                  AND (@u2 IS NULL OR user_id <> @u2)", conn, tr))
            {
                cmd.Parameters.AddWithValue("@pid", productId);
                cmd.Parameters.AddWithValue("@u1", (object)keepUser1 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@u2", (object)keepUser2 ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private static void ForfeitDepositAndRecordViolation(NpgsqlConnection conn, NpgsqlTransaction tr, int productId, int userId, string reason)
        {
            using (var depCmd = new NpgsqlCommand(@"
                UPDATE auction_deposits
                SET status = 'Forfeited'
                WHERE product_id = @pid AND user_id = @uid AND status = 'Blocked'", conn, tr))
            {
                depCmd.Parameters.AddWithValue("@pid", productId);
                depCmd.Parameters.AddWithValue("@uid", userId);
                depCmd.ExecuteNonQuery();
            }

            using (var vioCmd = new NpgsqlCommand(@"
                INSERT INTO user_violations (user_id, violation_type, reference_id, description)
                VALUES (@uid, 'AUCTION_NON_PAYMENT', @pid, @desc)", conn, tr))
            {
                vioCmd.Parameters.AddWithValue("@uid", userId);
                vioCmd.Parameters.AddWithValue("@pid", productId);
                vioCmd.Parameters.AddWithValue("@desc", reason);
                vioCmd.ExecuteNonQuery();
            }

            using (var uCmd = new NpgsqlCommand(@"
                UPDATE users
                SET violation_count = COALESCE(violation_count, 0) + 1
                WHERE user_id = @uid", conn, tr))
            {
                uCmd.Parameters.AddWithValue("@uid", userId);
                uCmd.ExecuteNonQuery();
            }
        }
    }
}