using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class SellerDashboardForm : Form
    {
        public SellerDashboardForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            btnUpdateStock.Click += btnUpdateStock_Click;
            btnEarningsReport.Click += btnEarningsReport_Click;
            btnAcceptReserve.Click += btnAcceptReserve_Click;
            btnRejectReserve.Click += btnRejectReserve_Click;

            dgvMyProducts.CellDoubleClick += dgvMyProducts_CellDoubleClick;
            dgvOffers.CellDoubleClick += dgvOffers_CellDoubleClick;
            dgvMyProducts.SelectionChanged += (s, e) => UpdateProductActionButton();
        }

        private void SellerDashboardForm_Load(object sender, EventArgs e)
        {
            AuctionLifecycleService.ProcessAllAuctions();
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
            LoadSellerSummary();
            LoadMyProducts();
            LoadIncomingOffers();
            UpdateProductActionButton();
        }

        private DataGridViewRow GetSelectedRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return null;
            if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0];
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0) return grid.CurrentRow;
            return null;
        }

        private void LoadSellerSummary()
        {
            try
            {
                decimal stdRate = ParameterService.GetDecimal("COMMISSION_RATE_STANDARD", 8m);
                decimal aucRate = ParameterService.GetDecimal("COMMISSION_RATE_AUCTION", 12m);

                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT 
                            COALESCE(SUM(CASE WHEN o.status IN ('Escrow (Güvende)', 'Kargoda') THEN oi.quantity * oi.unit_price ELSE 0 END), 0) AS escrow_total,
                            COALESCE(SUM(CASE WHEN o.status IN ('Tamamlandı', 'Completed') OR o.status LIKE 'Kısmi İade Tamamlandı%' THEN
                                ROUND(
                                    ((oi.quantity * oi.unit_price) * (100 - COALESCE((
                                        SELECT MAX(d.buyer_refund_percent)
                                        FROM disputes d
                                        WHERE d.order_id = o.order_id AND d.status IN ('RESOLVED_REFUNDED', 'RESOLVED')
                                    ), 0)) / 100.0) *
                                    (100 - (CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN @aucRate ELSE @stdRate END)) / 100.0, 2
                                )
                            ELSE 0 END), 0) AS net_earned_total,
                            COALESCE((SELECT SUM(COALESCE(d2.clawback_amount, 0)) FROM disputes d2 WHERE d2.seller_id = @sid AND d2.status IN ('RESOLVED_REFUNDED', 'RESOLVED')), 0) AS clawback_total
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE p.seller_id = @sid
                          AND o.status NOT LIKE 'İptal%'";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@stdRate", stdRate);
                        cmd.Parameters.AddWithValue("@aucRate", aucRate);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                decimal escrowTotal = r.GetDecimal(0);
                                decimal netEarnedTotal = r.GetDecimal(1);
                                decimal clawbackTotal = r.GetDecimal(2);
                                decimal netBalance = netEarnedTotal - clawbackTotal;
                                string cbText = clawbackTotal > 0 ? $" | İade Mahsubu: -{clawbackTotal:N2} ₺" : "";

                                lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName} | Escrow: {escrowTotal:N2} ₺ | Net Kazanç: {netBalance:N2} ₺{cbText}";
                                return;
                            }
                        }
                    }
                }
            }
            catch { }

            lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName}";
        }

        // EKRAN 17: SATICI KAZANÇ, KOMİSYON & İADE MAHSUBU DETAY EKRANINI AÇAR
        private void btnEarningsReport_Click(object sender, EventArgs e)
        {
            using (var financeForm = new SellerFinanceForm())
            {
                financeForm.ShowDialog(this);
            }
            LoadSellerSummary();
        }

        // REZERV FİYAT ALTI MÜZAYEDE KARARI (KABUL ET / REDDET)
        private void btnAcceptReserve_Click(object sender, EventArgs e) => HandleReserveDecision(true);
        private void btnRejectReserve_Click(object sender, EventArgs e) => HandleReserveDecision(false);

        private void HandleReserveDecision(bool accept)
        {
            AuctionLifecycleService.ProcessAllAuctions();

            var row = GetSelectedRow(dgvMyProducts);
            if (row == null)
            {
                MessageBox.Show("Lütfen rezerv kararı vermek istediğiniz müzayede ürününü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(row.Cells["ID"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT sale_type, COALESCE(current_bid, 0), reserve_price, highest_bidder_id,
                               auction_end_time, stock, COALESCE(auction_stage, 'ACTIVE'), reserve_decision_deadline
                        FROM products
                        WHERE product_id = @pid AND seller_id = @sid";

                    string saleType;
                    decimal currentBid;
                    decimal? reservePrice;
                    int? highestBidderId;
                    DateTime? endTime;
                    int stock;
                    string stage;
                    DateTime? reserveDeadline;

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", productId);
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read()) return;
                            saleType = r.IsDBNull(0) ? "direct" : r.GetString(0);
                            currentBid = r.GetDecimal(1);
                            reservePrice = r.IsDBNull(2) ? (decimal?)null : r.GetDecimal(2);
                            highestBidderId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3);
                            endTime = r.IsDBNull(4) ? (DateTime?)null : r.GetDateTime(4);
                            stock = r.GetInt32(5);
                            stage = r.IsDBNull(6) ? "ACTIVE" : r.GetString(6);
                            reserveDeadline = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7);
                        }
                    }

                    if (saleType != "auction" || stock <= 0)
                    {
                        MessageBox.Show("Bu işlem yalnızca stoğu aktif olan müzayede ürünleri için geçerlidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!endTime.HasValue || endTime.Value > DateTime.Now)
                    {
                        MessageBox.Show("Müzayede süresi henüz tamamlanmadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (!highestBidderId.HasValue || currentBid <= 0)
                    {
                        MessageBox.Show("Bu müzayedeye hiç teklif gelmemiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (stage != "AWAITING_RESERVE_DECISION" && (!reservePrice.HasValue || currentBid >= reservePrice.Value))
                    {
                        MessageBox.Show("Bu müzayedede rezerv fiyat zaten aşılmış veya karar süresi tamamlanmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (reserveDeadline.HasValue && reserveDeadline.Value <= DateTime.Now)
                    {
                        AuctionLifecycleService.ProcessAllAuctions();
                        LoadMyProducts();
                        MessageBox.Show("48 saatlik rezerv karar süreniz dolduğu için müzayede otomatik satışsız kapatıldı.", "Süre Doldu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (accept)
                    {
                        using (var upCmd = new NpgsqlCommand(@"
                            UPDATE products
                            SET reserve_price = @bid,
                                auction_stage = 'WINNER_PAYMENT',
                                winner_payment_deadline = CURRENT_TIMESTAMP + INTERVAL '48 hours'
                            WHERE product_id = @pid", conn))
                        {
                            upCmd.Parameters.AddWithValue("@bid", currentBid);
                            upCmd.Parameters.AddWithValue("@pid", productId);
                            upCmd.ExecuteNonQuery();
                        }

                        NotificationService.Send(highestBidderId.Value, "Müzayede", "Rezerv Altı Teklifiniz Kabul Edildi! (48 Saat)",
                            $"Satıcı '{title}' müzayedesindeki {currentBid:N2} ₺ tutarındaki son teklifinizi kabul etti. 48 saat içinde ödemeyi tamamlayabilirsiniz.",
                            "ProductDetail", productId);

                        MessageBox.Show($"Rezerv altı teklif ({currentBid:N2} ₺) kabul edildi ve kazanan alıcıya 48 saatlik ödeme bildirimi gönderildi.", "Rezerv Kararı Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        using (var tr = conn.BeginTransaction())
                        {
                            using (var upCmd = new NpgsqlCommand("UPDATE products SET stock = 0, auction_stage = 'RESERVE_NOT_MET' WHERE product_id = @pid", conn, tr))
                            {
                                upCmd.Parameters.AddWithValue("@pid", productId);
                                upCmd.ExecuteNonQuery();
                            }

                            AuctionLifecycleService.ReleaseDepositsExcept(conn, tr, productId, null, null);

                            NotificationService.Send(conn, tr, highestBidderId.Value, "Müzayede", "Rezerv Fiyata Ulaşılamadı",
                                $"'{title}' müzayedesinde rezerv fiyat karşılanmadığı için satış gerçekleşmedi. Katılım teminatınız iade edildi.",
                                "ProductDetail", productId);

                            tr.Commit();
                        }

                        MessageBox.Show("Rezerv altı teklif reddedildi; müzayede kapatıldı ve bloke teminatlar iade edildi.", "Rezerv Kararı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadMyProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rezerv kararı işlenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateProductActionButton()
        {
            var row = GetSelectedRow(dgvMyProducts);
            if (row != null)
            {
                string status = Convert.ToString(row.Cells["Durum / Escrow"].Value);
                if (status.StartsWith("Escrow") || status.StartsWith("Kargoda"))
                {
                    btnUpdateStock.Text = "Kargo Takip No Gir";
                    return;
                }
            }
            btnUpdateStock.Text = "Stok Güncelle";
        }

        private void LoadMyProducts()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT p.product_id AS ""ID"",
                               p.title AS ""Ürün Adı"",
                               p.category AS ""Kategori"",
                               CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN 'Müzayede' ELSE 'Sabit Fiyat' END AS ""Satış Türü"",
                               p.price AS ""Fiyat (₺)"",
                               COALESCE(p.current_bid, 0) AS ""Güncel Pey (₺)"",
                               p.stock AS ""Stok"",
                               COALESCE(
                                   (SELECT o.status || COALESCE(' (' || o.tracking_number || ')', '')
                                    FROM orders o 
                                    JOIN order_items oi ON o.order_id = oi.order_id 
                                    WHERE oi.product_id = p.product_id 
                                    ORDER BY o.order_id DESC LIMIT 1),
                                   CASE 
                                        WHEN COALESCE(p.sale_type, 'direct') = 'auction' AND COALESCE(p.auction_stage, 'ACTIVE') = 'AWAITING_RESERVE_DECISION'
                                            THEN 'Rezerv Kararı Bekleniyor (48 Sa)'
                                        WHEN COALESCE(p.sale_type, 'direct') = 'auction' AND COALESCE(p.auction_stage, 'ACTIVE') = 'WINNER_PAYMENT'
                                            THEN '1. Kazanan Ödemesi Bekleniyor (48 Sa)'
                                        WHEN COALESCE(p.sale_type, 'direct') = 'auction' AND COALESCE(p.auction_stage, 'ACTIVE') = 'SECOND_BIDDER_PAYMENT'
                                            THEN '2. Teklif Sahibi Ödemesi Bekleniyor (24 Sa)'
                                        WHEN COALESCE(p.sale_type, 'direct') = 'auction' AND COALESCE(p.auction_stage, 'ACTIVE') IN ('UNSOLD', 'RESERVE_NOT_MET')
                                            THEN 'Satışsız Kapandı'
                                        WHEN p.rare_approved = TRUE THEN 'Nadir Eser (Onaylı)'
                                        WHEN p.is_rare_request = TRUE THEN 'Nadir Onayı Bekliyor'
                                        ELSE 'Satışta' END
                               ) AS ""Durum / Escrow"",
                               p.certificate_code AS ""Sertifika Kodu""
                        FROM products p
                        WHERE p.seller_id = @sid
                        ORDER BY p.product_id DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMyProducts.DataSource = dt;
                            if (dgvMyProducts.Rows.Count > 0) dgvMyProducts.Rows[0].Selected = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadIncomingOffers()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT o.offer_id AS ""Teklif ID"",
                               p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               u.full_name AS ""Alıcı"",
                               p.price AS ""Liste Fiyatı (₺)"",
                               COALESCE(o.offer_amount, o.offered_price) AS ""Teklif Edilen (₺)"",
                               o.round_count || ' / 3' AS ""Tur"",
                               CASE o.status 
                                    WHEN 'pending' THEN 'Beklemede'
                                    WHEN 'countered' THEN 'Karşı Teklif Bekleniyor'
                                    WHEN 'accepted' THEN 'Onaylandı (24 Sa Rezerve)'
                                    WHEN 'suspended' THEN 'Askıda (Süresi Donduruldu)'
                                    WHEN 'rejected' THEN 'Reddedildi'
                                    WHEN 'expired' THEN 'Süresi Doldu'
                                    WHEN 'unpaid_expired' THEN 'Ödenmedi (İhlal)'
                                    WHEN 'used' THEN 'Sipariş Verildi'
                                    ELSE o.status END AS ""Durum"",
                               COALESCE(o.reserved_until, o.expires_at) AS ""Son İşlem Tarihi"",
                               o.status AS ""HamDurum"",
                               o.round_count AS ""TurSayisi"",
                               COALESCE(o.last_offered_by, o.buyer_id) AS ""SonTeklifVerenID""
                        FROM offers o
                        JOIN products p ON o.product_id = p.product_id
                        JOIN users u ON o.buyer_id = u.user_id
                        WHERE p.seller_id = @sid
                        ORDER BY o.created_at DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvOffers.DataSource = dt;
                            if (dgvOffers.Rows.Count > 0) dgvOffers.Rows[0].Selected = true;

                            if (dgvOffers.Columns.Contains("HamDurum")) dgvOffers.Columns["HamDurum"].Visible = false;
                            if (dgvOffers.Columns.Contains("TurSayisi")) dgvOffers.Columns["TurSayisi"].Visible = false;
                            if (dgvOffers.Columns.Contains("SonTeklifVerenID")) dgvOffers.Columns["SonTeklifVerenID"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklifler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShipOrderForProduct(int productId, string productTitle)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string findOrderSql = @"
                        SELECT o.order_id, o.buyer_id, o.status, o.tracking_number
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE p.product_id = @pid AND p.seller_id = @sid
                        ORDER BY o.order_id DESC LIMIT 1";

                    int orderId = 0;
                    int buyerId = 0;
                    string orderStatus = null;
                    string currentTracking = null;

                    using (var cmd = new NpgsqlCommand(findOrderSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", productId);
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                orderId = r.GetInt32(0);
                                buyerId = r.GetInt32(1);
                                orderStatus = r.GetString(2);
                                currentTracking = r.IsDBNull(3) ? "" : r.GetString(3);
                            }
                        }
                    }

                    if (orderId == 0)
                    {
                        MessageBox.Show("Bu ürün için henüz oluşturulmuş bir sipariş bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (orderStatus == "Tamamlandı" || orderStatus == "Completed")
                    {
                        MessageBox.Show($"#{orderId} numaralı sipariş zaten teslim edildi ve Escrow ödemesi tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (orderStatus.StartsWith("İptal") || orderStatus.StartsWith("İtirazlı"))
                    {
                        MessageBox.Show($"#{orderId} numaralı sipariş '{orderStatus}' durumunda olduğu için kargo işlemi yapılamaz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int escrowReleaseDays = ParameterService.GetInt("ESCROW_AUTO_RELEASE_DAYS", 7);

                    string trackingNo = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Sipariş #{orderId} ('{productTitle}') için Kargo Takip Numarasını girin:\n(Kargoya verildiğinde alıcının {escrowReleaseDays} günlük teslimat onay süresi başlar.)",
                        "Kargo Bilgisi Gir",
                        string.IsNullOrEmpty(currentTracking) ? "YK-" + DateTime.Now.ToString("yyMMdd") + "-" + orderId : currentTracking);

                    if (string.IsNullOrWhiteSpace(trackingNo)) return;

                    string shipSql = @"
                        UPDATE orders 
                        SET status = 'Kargoda',
                            tracking_number = @track,
                            shipped_at = CURRENT_TIMESTAMP,
                            escrow_release_at = CURRENT_TIMESTAMP + (@days || ' days')::INTERVAL
                        WHERE order_id = @oid";

                    using (var upCmd = new NpgsqlCommand(shipSql, conn))
                    {
                        upCmd.Parameters.AddWithValue("@track", trackingNo.Trim());
                        upCmd.Parameters.AddWithValue("@days", escrowReleaseDays);
                        upCmd.Parameters.AddWithValue("@oid", orderId);
                        upCmd.ExecuteNonQuery();
                    }

                    NotificationService.Send(buyerId, "Sipariş", "Siparişiniz Kargoya Verildi",
                        $"#{orderId} numaralı '{productTitle}' siparişiniz {trackingNo.Trim()} takip numarası ile kargoya verildi.",
                        "Orders", orderId);

                    MessageBox.Show($"Kargo takip numarası ({trackingNo.Trim()}) kaydedildi! Sipariş 'Kargoda' durumuna güncellendi.", "Kargo Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSellerSummary();
                    LoadMyProducts();
                    UpdateProductActionButton();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kargo bilgisi güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMyProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int productId = Convert.ToInt32(dgvMyProducts.Rows[e.RowIndex].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.Rows[e.RowIndex].Cells["Ürün Adı"].Value);
            ShipOrderForProduct(productId, title);
        }

        private void dgvOffers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string rawStatus = Convert.ToString(dgvOffers.Rows[e.RowIndex].Cells["HamDurum"].Value);
            if (rawStatus == "pending" || rawStatus == "countered")
            {
                btnRejectOffer_Click(sender, e);
                return;
            }

            int productId = Convert.ToInt32(dgvOffers.Rows[e.RowIndex].Cells["Ürün ID"].Value);
            string title = Convert.ToString(dgvOffers.Rows[e.RowIndex].Cells["Ürün Adı"].Value);
            ShipOrderForProduct(productId, title);
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvMyProducts);
            if (row == null)
            {
                MessageBox.Show("Lütfen listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(row.Cells["ID"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);
            string status = Convert.ToString(row.Cells["Durum / Escrow"].Value);

            if (status.StartsWith("Escrow") || status.StartsWith("Kargoda"))
            {
                ShipOrderForProduct(productId, title);
                return;
            }

            string saleType = Convert.ToString(row.Cells["Satış Türü"].Value);
            if (saleType == "Müzayede")
            {
                MessageBox.Show("Müzayede ürünlerinin stoğu 1 adet ile sınırlıdır, değiştirilemez.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int currentStock = Convert.ToInt32(row.Cells["Stok"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"'{title}' ürünü için yeni stok miktarını girin (0 girerseniz ürün vitrinden gizlenir):",
                "Stok Güncelle",
                currentStock.ToString());

            if (string.IsNullOrWhiteSpace(input)) return;

            if (!int.TryParse(input.Trim(), out int newStock) || newStock < 0)
            {
                MessageBox.Show("Lütfen 0 veya pozitif bir tam sayı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE products SET stock = @stock WHERE product_id = @id AND seller_id = @sid", conn))
                {
                    cmd.Parameters.AddWithValue("@stock", newStock);
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Stok miktarı {newStock} adet olarak güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcceptOffer_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvOffers);
            if (row == null)
            {
                MessageBox.Show("Lütfen onaylamak istediğiniz teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int offerId = Convert.ToInt32(row.Cells["Teklif ID"].Value);
            if (OfferService.AcceptOffer(offerId, CurrentUser.UserId, out string msg))
            {
                LoadIncomingOffers();
                MessageBox.Show(msg, "Teklif Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRejectOffer_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvOffers);
            if (row == null)
            {
                MessageBox.Show("Lütfen işlem yapmak istediğiniz teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int offerId = Convert.ToInt32(row.Cells["Teklif ID"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);
            decimal currentOffer = Convert.ToDecimal(row.Cells["Teklif Edilen (₺)"].Value);
            string rawStatus = Convert.ToString(row.Cells["HamDurum"].Value);
            int roundCount = Convert.ToInt32(row.Cells["TurSayisi"].Value);
            int lastOfferedBy = Convert.ToInt32(row.Cells["SonTeklifVerenID"].Value);
            int maxRounds = ParameterService.GetInt("MAX_NEGOTIATION_ROUNDS", 3);

            if (rawStatus != "pending" && rawStatus != "countered")
            {
                MessageBox.Show("Bu teklif zaten sonuçlandırılmış veya askıda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (lastOfferedBy == CurrentUser.UserId)
            {
                MessageBox.Show("Son karşı teklifi zaten siz gönderdiniz. Alıcının yanıtını beklemelisiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (roundCount < maxRounds)
            {
                var choice = MessageBox.Show(
                    $"'{title}' ürünü için gelen {currentOffer:N2} ₺ teklifi (Tur {roundCount}/{maxRounds}):\n\n" +
                    "• EVET: Karşı Teklif Gönder (Süre 48 saat olarak sıfırlanır)\n" +
                    "• HAYIR: Teklifi Tamamen Reddet",
                    "Karşı Teklif veya Red", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (choice == DialogResult.Cancel) return;

                if (choice == DialogResult.Yes)
                {
                    string input = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Alıcıya göndermek istediğiniz Karşı Teklif tutarını girin (Tur {roundCount + 1}/{maxRounds}):",
                        "Karşı Teklif Gönder",
                        currentOffer.ToString("0.##", CultureInfo.InvariantCulture));

                    if (!string.IsNullOrWhiteSpace(input) &&
                        decimal.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal counterAmt))
                    {
                        if (OfferService.SendCounterOffer(offerId, CurrentUser.UserId, counterAmt, out string cMsg))
                        {
                            LoadIncomingOffers();
                            MessageBox.Show(cMsg, "Karşı Teklif Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(cMsg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    return;
                }
            }

            if (OfferService.RejectOffer(offerId, CurrentUser.UserId, out string rMsg))
            {
                LoadIncomingOffers();
                MessageBox.Show(rMsg, "Teklif Reddedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(rMsg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddProductFormcs())
            {
                addForm.ShowDialog();
            }
            LoadSellerSummary();
            LoadMyProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvMyProducts);
            if (row == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(row.Cells["ID"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);

            if (!ProductEditService.CanModifyOrDeleteProduct(productId, out string blockReason))
            {
                MessageBox.Show(blockReason, "Silme / Yayından Kaldırma Kilitli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var answer = MessageBox.Show($"'{title}' ürününü silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM products WHERE product_id = @id AND seller_id = @sid", conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
                LoadMyProducts();
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "23503")
            {
                var archiveAnswer = MessageBox.Show(
                    "Bu ürünün geçmiş sipariş/teklif kayıtları bulunduğu için tamamen silinemiyor.\n\nStoğunu 0 yaparak vitrinden (yayından) kaldırmak ister misiniz?",
                    "Yayından Kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (archiveAnswer == DialogResult.Yes)
                {
                    using (var conn = DbHelper.GetConnection())
                    using (var cmd = new NpgsqlCommand("UPDATE products SET stock = 0 WHERE product_id = @id AND seller_id = @sid", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadMyProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            AuctionLifecycleService.ProcessAllAuctions();
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
            LoadSellerSummary();
            LoadMyProducts();
            LoadIncomingOffers();
            UpdateProductActionButton();
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SellerDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            var home = Application.OpenForms.OfType<HomeForm>().FirstOrDefault();
            if (home != null)
            {
                home.Show();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}