using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class CartForm : Form
    {
        public CartForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            AuctionLifecycleService.ProcessAllAuctions();
            ApplyPaymentLocksOnOpen();
            LoadLastShippingAddress();
            RefreshCart();
        }

        private void LoadLastShippingAddress()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    @"SELECT shipping_address FROM orders 
                      WHERE buyer_id = @uid AND shipping_address IS NOT NULL AND TRIM(shipping_address) <> '' 
                      ORDER BY order_id DESC LIMIT 1", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    var res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value && string.IsNullOrWhiteSpace(txtShippingAddress.Text))
                    {
                        txtShippingAddress.Text = res.ToString();
                    }
                }
            }
            catch { }
        }

        // 1. ÖDEME EKRANI AÇILINCA TEKİL ÜRÜNLERİ 15 DK KİLİTLE (30 DK BEKLEME KURALI DAHİL)
        private void ApplyPaymentLocksOnOpen()
        {
            if (CartManager.Items.Count == 0) return;

            var warnings = new List<string>();
            var expiredAuctionIds = new List<int>();
            int lockMinutes = ParameterService.GetInt("PAYMENT_LOCK_MINUTES", 15);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    // Süresi dolmuş eski kilitleri temizle
                    using (var clean = new NpgsqlCommand(@"
                        UPDATE products SET locked_by = NULL, lock_expires_at = NULL
                        WHERE locked_by IS NOT NULL AND lock_expires_at <= CURRENT_TIMESTAMP", conn))
                    {
                        clean.ExecuteNonQuery();
                    }

                    foreach (var item in CartManager.Items)
                    {
                        int stock = 0;
                        int? lockedBy = null;
                        DateTime? lockExp = null;
                        bool hasOfferReserve = false;
                        string saleType = "direct";
                        string auctionStage = "ACTIVE";
                        int? highestBidderId = null;

                        string q = @"
                            SELECT p.stock, p.locked_by, p.lock_expires_at,
                                   EXISTS(
                                       SELECT 1 FROM offers o 
                                       WHERE o.product_id = p.product_id AND o.buyer_id = @uid 
                                         AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP
                                   ),
                                   COALESCE(p.sale_type, 'direct'),
                                   COALESCE(p.auction_stage, 'ACTIVE'),
                                   p.highest_bidder_id
                            FROM products p WHERE p.product_id = @pid";

                        using (var cmd = new NpgsqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", item.ProductId);
                            using (var dr = cmd.ExecuteReader())
                            {
                                if (!dr.Read()) continue;
                                stock = dr.GetInt32(0);
                                lockedBy = dr.IsDBNull(1) ? (int?)null : dr.GetInt32(1);
                                lockExp = dr.IsDBNull(2) ? (DateTime?)null : dr.GetDateTime(2);
                                hasOfferReserve = dr.GetBoolean(3);
                                saleType = dr.GetString(4);
                                auctionStage = dr.GetString(5);
                                highestBidderId = dr.IsDBNull(6) ? (int?)null : dr.GetInt32(6);
                            }
                        }

                        if (saleType == "auction")
                        {
                            bool validAuctionWinner = stock > 0 &&
                                highestBidderId == CurrentUser.UserId &&
                                (auctionStage == "WINNER_PAYMENT" || auctionStage == "SECOND_BIDDER_PAYMENT");

                            if (!validAuctionWinner)
                            {
                                expiredAuctionIds.Add(item.ProductId);
                                warnings.Add($"• '{item.Title}' müzayedesi için ödeme süreniz dolduğu veya satın alma hakkınız bulunmadığı için sepetten çıkarıldı.");
                                continue;
                            }
                        }

                        if (stock > 1) continue;

                        if (lockedBy.HasValue && lockedBy.Value != CurrentUser.UserId && lockExp > DateTime.Now)
                        {
                            warnings.Add($"• '{item.Title}' şu an başka bir alıcıda kilitli (Ödeme dışı bırakılıp sepette tutulacak).");
                            continue;
                        }

                        // Teklifle veya müzayede kazanımıyla rezerve edilmiş ürünler 30 dk bekleme cezasından muaftır
                        if (!hasOfferReserve && saleType != "auction")
                        {
                            using (var cdCmd = new NpgsqlCommand(@"
                                SELECT cooldown_until FROM product_lock_cooldowns
                                WHERE user_id = @uid AND product_id = @pid AND cooldown_until > CURRENT_TIMESTAMP
                                ORDER BY cooldown_until DESC LIMIT 1", conn))
                            {
                                cdCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                                cdCmd.Parameters.AddWithValue("@pid", item.ProductId);
                                var res = cdCmd.ExecuteScalar();
                                if (res != null && res != DBNull.Value)
                                {
                                    DateTime until = Convert.ToDateTime(res);
                                    warnings.Add($"• '{item.Title}' önceki kilidiniz dolduğu için {until:HH:mm} saatine kadar tekrar kilitlenemez (Sepette kalacak).");
                                    continue;
                                }
                            }
                        }

                        using (var lockCmd = new NpgsqlCommand(@"
                            UPDATE products 
                            SET locked_by = @uid, lock_expires_at = CURRENT_TIMESTAMP + (@mins || ' minutes')::INTERVAL
                            WHERE product_id = @pid AND (locked_by IS NULL OR locked_by = @uid)", conn))
                        {
                            lockCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            lockCmd.Parameters.AddWithValue("@mins", lockMinutes);
                            lockCmd.Parameters.AddWithValue("@pid", item.ProductId);
                            lockCmd.ExecuteNonQuery();
                        }
                    }
                }

                if (expiredAuctionIds.Count > 0)
                {
                    foreach (int pid in expiredAuctionIds)
                        ReleaseProductLock(pid);
                    CartManager.Items.RemoveAll(x => expiredAuctionIds.Contains(x.ProductId));
                }

                if (warnings.Count > 0)
                {
                    MessageBox.Show(string.Join("\n", warnings), "Sepet Kilit & Müzayede Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch { }
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = CartManager.Items.Select(x => new
            {
                UrunID = x.ProductId,
                UrunAdi = x.Title,
                BirimFiyat = x.Price,
                Adet = x.Quantity,
                AraToplam = x.Total
            }).ToList();

            if (dgvCart.Rows.Count > 0)
            {
                dgvCart.Rows[0].Selected = true;
            }

            decimal grandTotal = CartManager.Items.Sum(x => x.Total);
            lblTotal.Text = $"Toplam Tutar: {grandTotal:N2} ₺";
            btnCheckout.Enabled = CartManager.Items.Count > 0;
            btnRemoveItem.Enabled = CartManager.Items.Count > 0;
            btnClearCart.Enabled = CartManager.Items.Count > 0;
            txtShippingAddress.Enabled = CartManager.Items.Count > 0;
        }

        private void ReleaseProductLock(int productId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET locked_by = NULL, lock_expires_at = NULL WHERE product_id = @pid AND locked_by = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0) return;

            var row = dgvCart.SelectedRows.Count > 0
                ? dgvCart.SelectedRows[0]
                : (dgvCart.CurrentRow != null && dgvCart.CurrentRow.Index >= 0 ? dgvCart.CurrentRow : null);

            if (row == null)
            {
                MessageBox.Show("Lütfen sepetten çıkarılacak ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int prodId = Convert.ToInt32(row.Cells["UrunID"].Value);
            var item = CartManager.Items.FirstOrDefault(x => x.ProductId == prodId);
            if (item != null)
            {
                ReleaseProductLock(prodId);
                CartManager.Items.Remove(item);
                RefreshCart();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            foreach (var item in CartManager.Items)
            {
                ReleaseProductLock(item.ProductId);
            }
            CartManager.Clear();
            RefreshCart();
        }

        // 2. KARMA SEPET ÖDEMESİ: SATICI BAZLI AYRI SİPARİŞ + TESLİMAT ADRESİ + KİLİTLİ ÜRÜNLERİ SEPETTE TUTMA
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (CartManager.Items.Count == 0) return;

            string shippingAddress = txtShippingAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(shippingAddress) || shippingAddress.Length < 10)
            {
                MessageBox.Show("Lütfen geçerli bir teslimat adresi giriniz (en az 10 karakter).", "Teslimat Adresi Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtShippingAddress.Focus();
                return;
            }

            AuctionLifecycleService.ProcessAllAuctions();
            int shipDays = ParameterService.GetInt("SELLER_SHIPPING_DAYS", 3);
            decimal standardCommRate = ParameterService.GetDecimal("COMMISSION_RATE_STANDARD", 8.00m);
            decimal auctionCommRate = ParameterService.GetDecimal("COMMISSION_RATE_AUCTION", 12.00m);

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        var payableList = new List<(CartItem item, int sellerId, string saleType)>();
                        var skippedTitles = new List<string>();
                        var expiredAuctionIds = new List<int>();

                        foreach (var item in CartManager.Items)
                        {
                            string checkSql = @"
                                SELECT p.seller_id, p.stock, p.locked_by, p.lock_expires_at,
                                       EXISTS(
                                           SELECT 1 FROM offers o 
                                           WHERE o.product_id = p.product_id AND o.buyer_id = @buyer 
                                             AND o.status = 'accepted' AND o.reserved_until > CURRENT_TIMESTAMP
                                       ) AS has_reserve,
                                       EXISTS(
                                           SELECT 1 FROM product_lock_cooldowns cd 
                                           WHERE cd.user_id = @buyer AND cd.product_id = p.product_id AND cd.cooldown_until > CURRENT_TIMESTAMP
                                       ) AS in_cooldown,
                                       COALESCE(p.sale_type, 'direct') AS sale_type,
                                       COALESCE(p.auction_stage, 'ACTIVE') AS auction_stage,
                                       p.highest_bidder_id
                                FROM products p
                                WHERE p.product_id = @pid
                                FOR UPDATE";

                            int sellerId = 0, stock = 0;
                            int? lockedBy = null;
                            DateTime? lockExp = null;
                            bool hasReserve = false, inCooldown = false;
                            string saleType = "direct", auctionStage = "ACTIVE";
                            int? highestBidderId = null;

                            using (var chk = new NpgsqlCommand(checkSql, conn, trans))
                            {
                                chk.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                chk.Parameters.AddWithValue("@pid", item.ProductId);
                                using (var dr = chk.ExecuteReader())
                                {
                                    if (!dr.Read())
                                    {
                                        skippedTitles.Add(item.Title);
                                        continue;
                                    }
                                    sellerId = dr.GetInt32(0);
                                    stock = dr.GetInt32(1);
                                    lockedBy = dr.IsDBNull(2) ? (int?)null : dr.GetInt32(2);
                                    lockExp = dr.IsDBNull(3) ? (DateTime?)null : dr.GetDateTime(3);
                                    hasReserve = dr.GetBoolean(4);
                                    inCooldown = dr.GetBoolean(5);
                                    saleType = dr.GetString(6);
                                    auctionStage = dr.GetString(7);
                                    highestBidderId = dr.IsDBNull(8) ? (int?)null : dr.GetInt32(8);
                                }
                            }

                            if (saleType == "auction")
                            {
                                bool validWinner = stock > 0 &&
                                    highestBidderId == CurrentUser.UserId &&
                                    (auctionStage == "WINNER_PAYMENT" || auctionStage == "SECOND_BIDDER_PAYMENT");

                                if (!validWinner)
                                {
                                    expiredAuctionIds.Add(item.ProductId);
                                    skippedTitles.Add($"{item.Title} (Müzayede ödeme süresi doldu)");
                                    continue;
                                }
                            }

                            bool lockedByOther = lockedBy.HasValue && lockedBy.Value != CurrentUser.UserId && lockExp > DateTime.Now;
                            bool blockedByCooldown = (stock == 1 && !hasReserve && saleType != "auction" && inCooldown);

                            if (stock < item.Quantity || lockedByOther || blockedByCooldown)
                            {
                                skippedTitles.Add(item.Title);
                                continue;
                            }

                            payableList.Add((item, sellerId, saleType));
                        }

                        if (expiredAuctionIds.Count > 0)
                        {
                            CartManager.Items.RemoveAll(x => expiredAuctionIds.Contains(x.ProductId));
                        }

                        if (payableList.Count == 0)
                        {
                            trans.Commit();
                            RefreshCart();
                            MessageBox.Show(
                                "Sepetinizdeki ürünler şu an başka alıcıda kilitli, bekleme süresinde veya müzayede ödeme süresi dolduğu için ödeme alınamadı.",
                                "Ödeme Beklemede", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Satıcı (sellerId) bazında grupla ve her satıcı için AYRI sipariş (order_id) oluştur
                        var sellerGroups = payableList.GroupBy(x => x.sellerId).ToList();
                        var createdOrderIds = new List<int>();

                        foreach (var group in sellerGroups)
                        {
                            int sellerId = group.Key;
                            decimal sellerTotal = group.Sum(x => x.item.Total);
                            bool hasAuctionItem = group.Any(x => x.saleType == "auction");
                            string channel = hasAuctionItem ? "auction" : "direct";
                            decimal commRate = hasAuctionItem ? auctionCommRate : standardCommRate;
                            decimal commAmount = Math.Round(sellerTotal * (commRate / 100m), 2);
                            decimal sellerNet = sellerTotal - commAmount;

                            string orderSql = @"
                                INSERT INTO orders (
                                    buyer_id, total_amount, total_price, shipping_address, status, 
                                    ship_deadline, commission_rate, commission_amount, seller_net_amount, sale_channel
                                ) 
                                VALUES (
                                    @buyer, @total, @total, @address, 'Escrow (Güvende)', 
                                    CURRENT_TIMESTAMP + (@days || ' days')::INTERVAL, @commRate, @commAmt, @netAmt, @channel
                                ) 
                                RETURNING order_id";

                            int orderId;
                            using (var cmdOrder = new NpgsqlCommand(orderSql, conn, trans))
                            {
                                cmdOrder.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                cmdOrder.Parameters.AddWithValue("@total", sellerTotal);
                                cmdOrder.Parameters.AddWithValue("@address", shippingAddress);
                                cmdOrder.Parameters.AddWithValue("@days", shipDays);
                                cmdOrder.Parameters.AddWithValue("@commRate", commRate);
                                cmdOrder.Parameters.AddWithValue("@commAmt", commAmount);
                                cmdOrder.Parameters.AddWithValue("@netAmt", sellerNet);
                                cmdOrder.Parameters.AddWithValue("@channel", channel);
                                orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                            }

                            createdOrderIds.Add(orderId);

                            foreach (var entry in group)
                            {
                                var item = entry.item;

                                string itemSql = "INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES (@oid, @pid, @qty, @price)";
                                using (var cmdItem = new NpgsqlCommand(itemSql, conn, trans))
                                {
                                    cmdItem.Parameters.AddWithValue("@oid", orderId);
                                    cmdItem.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                                    cmdItem.Parameters.AddWithValue("@price", item.Price);
                                    cmdItem.ExecuteNonQuery();
                                }

                                string stockSql = @"
                                    UPDATE products 
                                    SET stock = stock - @qty,
                                        locked_by = NULL,
                                        lock_expires_at = NULL,
                                        auction_stage = CASE WHEN sale_type = 'auction' THEN 'COMPLETED' ELSE auction_stage END
                                    WHERE product_id = @pid 
                                      AND stock >= @qty
                                      AND (locked_by IS NULL OR locked_by = @buyer OR lock_expires_at <= CURRENT_TIMESTAMP)";
                                using (var cmdStock = new NpgsqlCommand(stockSql, conn, trans))
                                {
                                    cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                                    cmdStock.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmdStock.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                    int affected = cmdStock.ExecuteNonQuery();
                                    if (affected == 0)
                                        throw new Exception($"'{item.Title}' ürünü için stok kalmadı veya ödeme kilidi süresi doldu!");
                                }

                                // Müzayede ürünü ise kazananın teminatını 'Applied', bloke tutulan 2. teklif sahibinin teminatını 'Released' yap
                                string depSql = @"
                                    UPDATE auction_deposits
                                    SET status = CASE WHEN user_id = @buyer THEN 'Applied' ELSE 'Released' END
                                    WHERE product_id = @pid AND status = 'Blocked'";
                                using (var cmdDep = new NpgsqlCommand(depSql, conn, trans))
                                {
                                    cmdDep.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                    cmdDep.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmdDep.ExecuteNonQuery();
                                }

                                string offerSql = "UPDATE offers SET status = 'used', reserved_until = NULL WHERE product_id = @pid AND buyer_id = @buyer AND status = 'accepted'";
                                using (var cmdOffer = new NpgsqlCommand(offerSql, conn, trans))
                                {
                                    cmdOffer.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmdOffer.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                    cmdOffer.ExecuteNonQuery();
                                }

                                string cancelOthersSql = @"
                                    UPDATE offers SET status = 'rejected' 
                                    WHERE product_id = @pid 
                                      AND status IN ('pending', 'countered', 'suspended')
                                      AND (SELECT stock FROM products WHERE product_id = @pid) <= 0";
                                using (var cmdCancelOthers = new NpgsqlCommand(cancelOthersSql, conn, trans))
                                {
                                    cmdCancelOthers.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmdCancelOthers.ExecuteNonQuery();
                                }
                            }

                            NotificationService.Send(conn, trans, sellerId, "Sipariş",
                                $"Yeni Sipariş Alındı (#{orderId})",
                                $"#{orderId} numaralı siparişiniz ({sellerTotal:N2} ₺) Escrow güvencesiyle ödendi. {shipDays} iş günü içinde kargoya vermelisiniz.",
                                "Orders", orderId);
                        }

                        trans.Commit();

                        // Sadece ödemesi tamamlanan ürünleri sepetten çıkar; kilitli/beklemedeki ürünler sepette kalır!
                        var paidIds = new HashSet<int>(payableList.Select(x => x.item.ProductId));
                        CartManager.Items.RemoveAll(x => paidIds.Contains(x.ProductId));

                        string msg = $"Ödemeniz Escrow (Güvende) havuzuna alındı!\nOluşturulan Satıcı Bazlı Sipariş No: #{string.Join(", #", createdOrderIds)}\nTeslimat Adresi: {shippingAddress}\nSatıcıların {shipDays} iş günü içinde kargoya vermesi beklenmektedir.";
                        if (skippedTitles.Count > 0)
                        {
                            msg += "\n\nÖdeme dışı bırakılan ürünler:\n• " + string.Join("\n• ", skippedTitles);
                        }

                        MessageBox.Show(msg, "Sipariş Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (CartManager.Items.Count == 0)
                            this.Close();
                        else
                            RefreshCart();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}