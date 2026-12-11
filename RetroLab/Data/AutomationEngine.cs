using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class AutomationEngine
    {
        private static System.Threading.Timer _timer;
        private static int _isRunning = 0;

        // Uygulama açılışında (Program.cs veya LoginForm_Load) bir kez başlatılır
        public static void Start()
        {
            if (_timer != null) return;
            // İlk çalışma 3 saniye sonra, ardından her 30 saniyede bir arka planda tetiklenir
            _timer = new System.Threading.Timer(async _ => await RunCycleAsync(), null, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(30));
        }

        public static void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        public static async Task RunCycleAsync()
        {
            // Önceki döngü bitmediyse çakışmayı önle
            if (Interlocked.Exchange(ref _isRunning, 1) == 1) return;

            try
            {
                await Task.Run(() =>
                {
                    ProcessExpiredPaymentLocks();       // 1. 15 dk ödeme kilidi dolan ürünleri aç + 30 dk bekleme cezası yaz + bildir
                    ProcessExpiredOffersAndReserves();  // 2. Süresi dolan teklifler & 24 sa ödenmeyen rezervasyonlar (+ihlal)
                    ProcessAuctionLifecycle();          // 3. Müzayede bitiş, rezerv kararı, 48 sa ödeme & 2. teklif sahibine devir
                    ProcessOverdueShipments();          // 4. 3 iş günü kargolanmayan siparişleri iptal + iade (+satıcı ihlali)
                    ProcessAutoEscrowReleases();        // 5. Teslimden/kargodan 7 gün geçen itirazsız siparişlerde Escrow serbest bırakma
                });
            }
            catch
            {
                // Arka plan motoru hata verse bile uygulamayı çökertmez, sonraki 30 sn döngüsünde tekrar dener
            }
            finally
            {
                Interlocked.Exchange(ref _isRunning, 0);
            }
        }

        // 1. 15 DAKİKALIK ÖDEME KİLİDİ DOLUMU + 30 DK BEKLEME KURALI
        private static void ProcessExpiredPaymentLocks()
        {
            using (var conn = DbHelper.GetConnection())
            {
                var expiredLocks = new List<(int pid, string title, int uid)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT product_id, title, locked_by FROM products 
                    WHERE locked_by IS NOT NULL AND lock_expires_at <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                        expiredLocks.Add((dr.GetInt32(0), dr.GetString(1), dr.GetInt32(2)));
                }

                if (expiredLocks.Count == 0) return;

                using (var upd = new NpgsqlCommand(@"
                    UPDATE products SET locked_by = NULL, lock_expires_at = NULL 
                    WHERE locked_by IS NOT NULL AND lock_expires_at <= CURRENT_TIMESTAMP", conn))
                {
                    upd.ExecuteNonQuery();
                }

                int cooldownMins = ParameterService.GetInt("LOCK_COOLDOWN_MINUTES", 30);
                foreach (var item in expiredLocks)
                {
                    using (var cdCmd = new NpgsqlCommand(@"
                        INSERT INTO product_lock_cooldowns (user_id, product_id, cooldown_until)
                        VALUES (@uid, @pid, CURRENT_TIMESTAMP + (@mins || ' minutes')::INTERVAL)", conn))
                    {
                        cdCmd.Parameters.AddWithValue("@uid", item.uid);
                        cdCmd.Parameters.AddWithValue("@pid", item.pid);
                        cdCmd.Parameters.AddWithValue("@mins", cooldownMins);
                        cdCmd.ExecuteNonQuery();
                    }

                    NotificationService.Send(
                        item.uid,
                        "Sistem",
                        "Ödeme Kilidi Süresi Doldu",
                        $"'{item.title}' ürünü için 15 dakikalık ödeme kilidiniz doldu ve ürün yeniden satışa açıldı. (Aynı ürünü tekrar kilitlemek için {cooldownMins} dk bekleme kuralı geçerlidir.)",
                        "Cart",
                        item.pid);
                }
            }
        }

        // 2. PAZARLIKLI TEKLİF & 24 SAAT REZERVASYON SÜRE DOLUMLARI
        private static void ProcessExpiredOffersAndReserves()
        {
            using (var conn = DbHelper.GetConnection())
            {
                // A) Yanıtlanmadan süresi (48 sa) dolan bekleyen/karşı teklifleri kapat
                var expiredPending = new List<(int oid, int buyerId, string title)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT o.offer_id, o.buyer_id, p.title
                    FROM offers o
                    JOIN products p ON o.product_id = p.product_id
                    WHERE o.status IN ('pending', 'countered')
                      AND o.expires_at IS NOT NULL
                      AND o.expires_at <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                        expiredPending.Add((dr.GetInt32(0), dr.GetInt32(1), dr.GetString(2)));
                }

                foreach (var item in expiredPending)
                {
                    using (var upd = new NpgsqlCommand("UPDATE offers SET status = 'expired' WHERE offer_id = @oid", conn))
                    {
                        upd.Parameters.AddWithValue("@oid", item.oid);
                        upd.ExecuteNonQuery();
                    }

                    NotificationService.Send(
                        item.buyerId,
                        "Teklif",
                        "Teklif Süresi Doldu",
                        $"'{item.title}' ürünü için verdiğiniz teklifin geçerlilik süresi dolduğu için otomatik iptal edildi.",
                        "Offers",
                        item.oid);
                }

                // B) Kabul edilmiş ama 24 saat içinde ödenmemiş rezervasyonları boz -> İhlal kaydı aç + Askıdaki teklifleri uyandır
                var expiredReserves = new List<(int oid, int pid, int buyerId, string title)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT o.offer_id, o.product_id, o.buyer_id, p.title
                    FROM offers o
                    JOIN products p ON o.product_id = p.product_id
                    WHERE o.status = 'accepted'
                      AND o.reserved_until IS NOT NULL
                      AND o.reserved_until <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                        expiredReserves.Add((dr.GetInt32(0), dr.GetInt32(1), dr.GetInt32(2), dr.GetString(3)));
                }

                foreach (var res in expiredReserves)
                {
                    using (var tr = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd1 = new NpgsqlCommand("UPDATE offers SET status = 'unpaid_expired' WHERE offer_id = @oid", conn, tr))
                            {
                                cmd1.Parameters.AddWithValue("@oid", res.oid);
                                cmd1.ExecuteNonQuery();
                            }

                            using (var cmd2 = new NpgsqlCommand(@"
                                UPDATE offers 
                                SET status = 'pending', 
                                    expires_at = CURRENT_TIMESTAMP + (COALESCE(remaining_seconds, 86400) || ' seconds')::INTERVAL,
                                    remaining_seconds = NULL
                                WHERE product_id = @pid AND status = 'suspended'", conn, tr))
                            {
                                cmd2.Parameters.AddWithValue("@pid", res.pid);
                                cmd2.ExecuteNonQuery();
                            }

                            ViolationService.RecordViolation(
                                res.buyerId,
                                "BUYER",
                                "UNPAID_OFFER",
                                res.oid,
                                $"'{res.title}' ürünü için kabul edilen teklif 24 saat içinde ödenmedi.",
                                conn,
                                tr);

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                        }
                    }
                }
            }
        }

        // 3. MÜZAYEDE YAŞAM DÖNGÜSÜ: Bitiş, Rezerv Kararı, 48 Sa Ödeme & 2. Teklif Sahibine Devir
        private static void ProcessAuctionLifecycle()
        {
            int reserveHours = ParameterService.GetInt("AUCTION_RESERVE_DECISION_HOURS", 48);
            int winnerPayHours = ParameterService.GetInt("AUCTION_WINNER_PAY_HOURS", 48);
            int secondBidderHours = ParameterService.GetInt("AUCTION_SECOND_BIDDER_HOURS", 24);

            using (var conn = DbHelper.GetConnection())
            {
                // A) Süresi yeni dolmuş aktif müzayedeleri değerlendir
                var endedAuctions = new List<(int pid, int sellerId, string title, decimal currentBid, decimal? reservePrice, int? winnerId)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT product_id, seller_id, title, current_bid, reserve_price, highest_bidder_id
                    FROM products
                    WHERE sale_type = 'auction'
                      AND stock > 0
                      AND auction_end_time <= CURRENT_TIMESTAMP
                      AND COALESCE(auction_stage, 'ACTIVE') = 'ACTIVE'", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        endedAuctions.Add((
                            dr.GetInt32(0),
                            dr.GetInt32(1),
                            dr.GetString(2),
                            dr.GetDecimal(3),
                            dr.IsDBNull(4) ? (decimal?)null : dr.GetDecimal(4),
                            dr.IsDBNull(5) ? (int?)null : dr.GetInt32(5)
                        ));
                    }
                }

                foreach (var auc in endedAuctions)
                {
                    if (auc.winnerId == null || auc.currentBid <= 0)
                    {
                        using (var upd = new NpgsqlCommand("UPDATE products SET auction_stage = 'UNSOLD' WHERE product_id = @pid", conn))
                        {
                            upd.Parameters.AddWithValue("@pid", auc.pid);
                            upd.ExecuteNonQuery();
                        }
                        NotificationService.Send(auc.sellerId, "Müzayede", "Müzayede Teklifsiz Sona Erdi",
                            $"'{auc.title}' açık artırması teklif alınmadan tamamlandı. Dilerseniz yeniden başlatabilirsiniz.", "Auctions", auc.pid);
                        continue;
                    }

                    // En yüksek 2. teklif sahibini bul
                    int? secondBidderId = null;
                    decimal? secondBidAmount = null;
                    using (var secCmd = new NpgsqlCommand(@"
                        SELECT bidder_id, MAX(bid_amount) AS max_b
                        FROM bids
                        WHERE product_id = @pid AND bidder_id <> @win
                        GROUP BY bidder_id
                        ORDER BY max_b DESC LIMIT 1", conn))
                    {
                        secCmd.Parameters.AddWithValue("@pid", auc.pid);
                        secCmd.Parameters.AddWithValue("@win", auc.winnerId.Value);
                        using (var sdr = secCmd.ExecuteReader())
                        {
                            if (sdr.Read())
                            {
                                secondBidderId = sdr.GetInt32(0);
                                secondBidAmount = sdr.GetDecimal(1);
                            }
                        }
                    }

                    // İlk iki teklif sahibi dışındaki kaybedenlerin teminatlarını otomatik iade (Released) yap
                    using (var relDep = new NpgsqlCommand(@"
                        UPDATE auction_deposits
                        SET status = 'Released'
                        WHERE product_id = @pid
                          AND status = 'Blocked'
                          AND user_id NOT IN (@win, COALESCE(@sec, -1))", conn))
                    {
                        relDep.Parameters.AddWithValue("@pid", auc.pid);
                        relDep.Parameters.AddWithValue("@win", auc.winnerId.Value);
                        relDep.Parameters.AddWithValue("@sec", (object)secondBidderId ?? DBNull.Value);
                        relDep.ExecuteNonQuery();
                    }

                    if (auc.reservePrice.HasValue && auc.reservePrice.Value > 0 && auc.currentBid < auc.reservePrice.Value)
                    {
                        using (var upd = new NpgsqlCommand(@"
                            UPDATE products 
                            SET auction_stage = 'RESERVE_DECISION',
                                stage_deadline = CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL,
                                second_bidder_id = @secId,
                                second_bid_amount = @secAmt
                            WHERE product_id = @pid", conn))
                        {
                            upd.Parameters.AddWithValue("@hrs", reserveHours);
                            upd.Parameters.AddWithValue("@secId", (object)secondBidderId ?? DBNull.Value);
                            upd.Parameters.AddWithValue("@secAmt", (object)secondBidAmount ?? DBNull.Value);
                            upd.Parameters.AddWithValue("@pid", auc.pid);
                            upd.ExecuteNonQuery();
                        }

                        NotificationService.Send(auc.sellerId, "Müzayede", "Rezerv Fiyat Altında Bitiş - Karar Bekleniyor",
                            $"'{auc.title}' müzayedesi gizli rezerv fiyatın altında ({auc.currentBid:N2} ₺) tamamlandı. {reserveHours} saat içinde teklifi kabul veya reddedebilirsiniz.",
                            "Auctions", auc.pid);
                    }
                    else
                    {
                        using (var upd = new NpgsqlCommand(@"
                            UPDATE products 
                            SET auction_stage = 'WINNER_PAYMENT',
                                stage_deadline = CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL,
                                second_bidder_id = @secId,
                                second_bid_amount = @secAmt
                            WHERE product_id = @pid", conn))
                        {
                            upd.Parameters.AddWithValue("@hrs", winnerPayHours);
                            upd.Parameters.AddWithValue("@secId", (object)secondBidderId ?? DBNull.Value);
                            upd.Parameters.AddWithValue("@secAmt", (object)secondBidAmount ?? DBNull.Value);
                            upd.Parameters.AddWithValue("@pid", auc.pid);
                            upd.ExecuteNonQuery();
                        }

                        NotificationService.Send(auc.winnerId.Value, "Müzayede", "Tebrikler! Müzayedeyi Kazandınız",
                            $"'{auc.title}' açık artırmasını {auc.currentBid:N2} ₺ ile kazandınız! Teminatınızın yanmaması için {winnerPayHours} saat içinde ödemeyi tamamlayın.",
                            "Auctions", auc.pid);
                    }
                }

                // B) Rezerv kararı 48 saat içinde satıcı tarafından yanıtlanmayanları satışsız kapat
                using (var unsCmd = new NpgsqlCommand(@"
                    UPDATE products 
                    SET auction_stage = 'UNSOLD'
                    WHERE auction_stage = 'RESERVE_DECISION' AND stage_deadline <= CURRENT_TIMESTAMP", conn))
                {
                    unsCmd.ExecuteNonQuery();
                }

                // C) Kazanan 48 saat içinde ödemezse -> Teminat kes + İhlal yaz + 2. teklif sahibine 24 saat hak tanı
                var unpaidWinners = new List<(int pid, string title, int winnerId, int? secId, decimal? secAmt)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT product_id, title, highest_bidder_id, second_bidder_id, second_bid_amount
                    FROM products
                    WHERE sale_type = 'auction'
                      AND stock > 0
                      AND auction_stage = 'WINNER_PAYMENT'
                      AND stage_deadline <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        unpaidWinners.Add((
                            dr.GetInt32(0),
                            dr.GetString(1),
                            dr.GetInt32(2),
                            dr.IsDBNull(3) ? (int?)null : dr.GetInt32(3),
                            dr.IsDBNull(4) ? (decimal?)null : dr.GetDecimal(4)
                        ));
                    }
                }

                foreach (var uw in unpaidWinners)
                {
                    using (var tr = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cutDep = new NpgsqlCommand(@"
                                UPDATE auction_deposits SET status = 'Forfeited' 
                                WHERE product_id = @pid AND user_id = @uid", conn, tr))
                            {
                                cutDep.Parameters.AddWithValue("@pid", uw.pid);
                                cutDep.Parameters.AddWithValue("@uid", uw.winnerId);
                                cutDep.ExecuteNonQuery();
                            }

                            ViolationService.RecordViolation(
                                uw.winnerId,
                                "BUYER",
                                "UNPAID_AUCTION",
                                uw.pid,
                                $"'{uw.title}' müzayedesi kazanıldığı halde {winnerPayHours} saat içinde ödenmedi (Teminat kesildi).",
                                conn,
                                tr);

                            if (uw.secId.HasValue && uw.secAmt.HasValue)
                            {
                                using (var devCmd = new NpgsqlCommand(@"
                                    UPDATE products 
                                    SET highest_bidder_id = @secId,
                                        current_bid = @secAmt,
                                        auction_stage = 'SECOND_BIDDER',
                                        stage_deadline = CURRENT_TIMESTAMP + (@hrs || ' hours')::INTERVAL
                                    WHERE product_id = @pid", conn, tr))
                                {
                                    devCmd.Parameters.AddWithValue("@secId", uw.secId.Value);
                                    devCmd.Parameters.AddWithValue("@secAmt", uw.secAmt.Value);
                                    devCmd.Parameters.AddWithValue("@hrs", secondBidderHours);
                                    devCmd.Parameters.AddWithValue("@pid", uw.pid);
                                    devCmd.ExecuteNonQuery();
                                }

                                NotificationService.Send(conn, tr, uw.secId.Value, "Müzayede",
                                    "İkinci Teklif Satın Alma Hakkı Açıldı!",
                                    $"'{uw.title}' müzayedesinin kazananı ödeme yapmadığı için eseri kendi teklif tutarınızdan ({uw.secAmt.Value:N2} ₺) alma hakkı {secondBidderHours} saatliğine size tanımlandı!",
                                    "Auctions", uw.pid);
                            }
                            else
                            {
                                using (var endCmd = new NpgsqlCommand("UPDATE products SET auction_stage = 'UNSOLD' WHERE product_id = @pid", conn, tr))
                                {
                                    endCmd.Parameters.AddWithValue("@pid", uw.pid);
                                    endCmd.ExecuteNonQuery();
                                }
                            }

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                        }
                    }
                }

                // D) 2. teklif sahibi de 24 saat içinde almazsa -> Teminatını iade et ve satışsız kapat
                using (var secExp = new NpgsqlCommand(@"
                    UPDATE auction_deposits SET status = 'Released'
                    WHERE status = 'Blocked' AND product_id IN (
                        SELECT product_id FROM products WHERE auction_stage = 'SECOND_BIDDER' AND stage_deadline <= CURRENT_TIMESTAMP
                    );
                    UPDATE products SET auction_stage = 'UNSOLD'
                    WHERE auction_stage = 'SECOND_BIDDER' AND stage_deadline <= CURRENT_TIMESTAMP;", conn))
                {
                    secExp.ExecuteNonQuery();
                }
            }
        }

        // 4. 3 İŞ GÜNÜ KARGOLANMAYAN SİPARİŞLERİN OTOMATİK İPTALİ + İADE + SATICI İHLALİ
        private static void ProcessOverdueShipments()
        {
            using (var conn = DbHelper.GetConnection())
            {
                var overdueOrders = new List<(int oid, int buyerId, int sellerId, int pid, int qty, string title)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT o.order_id, o.buyer_id, p.seller_id, oi.product_id, oi.quantity, p.title
                    FROM orders o
                    JOIN order_items oi ON o.order_id = oi.order_id
                    JOIN products p ON oi.product_id = p.product_id
                    WHERE o.status = 'Escrow (Güvende)'
                      AND o.delay_penalized = FALSE
                      AND o.ship_deadline IS NOT NULL
                      AND o.ship_deadline <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        overdueOrders.Add((dr.GetInt32(0), dr.GetInt32(1), dr.GetInt32(2), dr.GetInt32(3), dr.GetInt32(4), dr.GetString(5)));
                    }
                }

                foreach (var ord in overdueOrders)
                {
                    using (var tr = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd1 = new NpgsqlCommand(@"
                                UPDATE orders 
                                SET status = 'İptal Edildi (Kargo Gecikmesi - İade)', 
                                    delay_penalized = TRUE 
                                WHERE order_id = @oid", conn, tr))
                            {
                                cmd1.Parameters.AddWithValue("@oid", ord.oid);
                                cmd1.ExecuteNonQuery();
                            }

                            using (var cmd2 = new NpgsqlCommand("UPDATE products SET stock = stock + @qty WHERE product_id = @pid", conn, tr))
                            {
                                cmd2.Parameters.AddWithValue("@qty", ord.qty);
                                cmd2.Parameters.AddWithValue("@pid", ord.pid);
                                cmd2.ExecuteNonQuery();
                            }

                            ViolationService.RecordViolation(
                                ord.sellerId,
                                "SELLER",
                                "CARGO_DELAY",
                                ord.oid,
                                $"Sipariş #{ord.oid} ('{ord.title}') belirlenen kargo süresi içinde kargoya verilmediği için otomatik iptal edildi.",
                                conn,
                                tr);

                            NotificationService.Send(conn, tr, ord.buyerId, "Sipariş",
                                "Sipariş İptal Edildi ve Tutar İade Edildi",
                                $"#{ord.oid} numaralı '{ord.title}' siparişiniz satıcı tarafından süresinde kargolanmadığı için otomatik iptal edildi ve Escrow bakiyeniz iade edildi.",
                                "Orders", ord.oid);

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                        }
                    }
                }
            }
        }

        // 5. TESLİMDEN / KARGODAN 7 GÜN SONRA OTOMATİK ESCROW SERBEST BIRAKMA
        private static void ProcessAutoEscrowReleases()
        {
            using (var conn = DbHelper.GetConnection())
            {
                var readyOrders = new List<(int oid, int buyerId, int sellerId, string title)>();
                using (var sel = new NpgsqlCommand(@"
                    SELECT DISTINCT o.order_id, o.buyer_id, p.seller_id, p.title
                    FROM orders o
                    JOIN order_items oi ON o.order_id = oi.order_id
                    JOIN products p ON oi.product_id = p.product_id
                    WHERE o.status = 'Kargoda'
                      AND o.escrow_release_at IS NOT NULL
                      AND o.escrow_release_at <= CURRENT_TIMESTAMP", conn))
                using (var dr = sel.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        readyOrders.Add((dr.GetInt32(0), dr.GetInt32(1), dr.GetInt32(2), dr.GetString(3)));
                    }
                }

                foreach (var ord in readyOrders)
                {
                    using (var upd = new NpgsqlCommand("UPDATE orders SET status = 'Tamamlandı' WHERE order_id = @oid AND status = 'Kargoda'", conn))
                    {
                        upd.Parameters.AddWithValue("@oid", ord.oid);
                        upd.ExecuteNonQuery();
                    }

                    NotificationService.Send(ord.sellerId, "Sipariş", "Escrow Ödemesi Serbest Bırakıldı",
                        $"#{ord.oid} numaralı '{ord.title}' siparişinde itiraz süresi dolduğu için Escrow tutarı kazancınıza aktarıldı.", "Orders", ord.oid);

                    NotificationService.Send(ord.buyerId, "Sipariş", "Sipariş Otomatik Tamamlandı",
                        $"#{ord.oid} numaralı '{ord.title}' siparişiniz tamamlandı durumuna geçti.", "Orders", ord.oid);
                }
            }
        }
    }
}