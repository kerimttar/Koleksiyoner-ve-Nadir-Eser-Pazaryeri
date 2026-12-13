using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class MyActivityForm : Form
    {
        public MyActivityForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            this.Load += MyActivityForm_Load;
            btnRefresh.Click += btnRefresh_Click;
            btnGoToProduct.Click += btnGoToProduct_Click;
            dgvOrders.CellDoubleClick += dgvOrders_CellDoubleClick;
            dgvOffers.CellDoubleClick += dgvOffers_CellDoubleClick;
            dgvOrders.SelectionChanged += (s, e) => UpdateActionButtonText();
            dgvOffers.SelectionChanged += (s, e) => UpdateActionButtonText();
            tabControl1.SelectedIndexChanged += (s, e) => UpdateActionButtonText();
        }

        private void MyActivityForm_Load(object sender, EventArgs e)
        {
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
            LoadAllData();
            UpdateActionButtonText();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
            LoadAllData();
            UpdateActionButtonText();
        }

        private DataGridViewRow GetSelectedRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return null;
            if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0];
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0) return grid.CurrentRow;
            return null;
        }

        private void UpdateActionButtonText()
        {
            if (tabControl1.SelectedIndex == 0)
            {
                var row = GetSelectedRow(dgvOrders);
                if (row != null)
                {
                    string status = Convert.ToString(row.Cells["Escrow / Sipariş Durumu"].Value);
                    if (status == "Kargoda")
                    {
                        btnGoToProduct.Text = "Teslimat Onayla / İtiraz Et";
                        return;
                    }
                    if (status == "Escrow (Güvende)")
                    {
                        btnGoToProduct.Text = "Sipariş Durumu / Kargo İptal";
                        return;
                    }
                    if (status == "Tamamlandı" || status == "Completed")
                    {
                        btnGoToProduct.Text = "Mağazayı Puanla / İade Talebi (14 Gün)";
                        return;
                    }
                }
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                var row = GetSelectedRow(dgvOffers);
                if (row != null)
                {
                    string rawStatus = Convert.ToString(row.Cells["HamDurum"].Value);
                    int lastBy = Convert.ToInt32(row.Cells["SonTeklifVerenID"].Value);
                    if (rawStatus == "countered" && lastBy != CurrentUser.UserId)
                    {
                        btnGoToProduct.Text = "Karşı Teklifi Yanıtla (Kabul/Ret/Tur)";
                        return;
                    }
                }
            }

            btnGoToProduct.Text = "Seçili Ürünün Detayına Git";
        }

        private void LoadAllData()
        {
            LoadMyOrders();
            LoadMyOffers();
            LoadMyBids();
        }

        private void LoadMyOrders()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT o.order_id AS ""Sipariş No"",
                               p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               oi.quantity AS ""Adet"",
                               (oi.quantity * oi.unit_price) AS ""Toplam (₺)"",
                               o.status AS ""Escrow / Sipariş Durumu"",
                               COALESCE(
                                   (SELECT '★ ' || sr.rating || '/5 Puanlandı' FROM seller_reviews sr WHERE sr.order_id = o.order_id AND sr.buyer_id = @uid LIMIT 1),
                                   CASE WHEN o.status IN ('Tamamlandı', 'Completed') THEN 'Puanlanabilir (Tıklayın)' ELSE '-' END
                               ) AS ""Satıcı Puanı"",
                               COALESCE(o.tracking_number, 'Satıcı Kargosu Bekleniyor') AS ""Kargo Takip No"",
                               o.ship_deadline AS ""Son Kargo Tarihi"",
                               COALESCE(o.shipping_timer_paused, FALSE) AS ""SayacDurdu"",
                               o.created_at AS ""Sipariş Tarihi""
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE o.buyer_id = @uid
                        ORDER BY o.created_at DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvOrders.DataSource = dt;
                            if (dgvOrders.Rows.Count > 0) dgvOrders.Rows[0].Selected = true;
                            if (dgvOrders.Columns.Contains("SayacDurdu")) dgvOrders.Columns["SayacDurdu"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMyOffers()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT o.offer_id AS ""Teklif ID"",
                               p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               p.price AS ""Liste Fiyatı (₺)"",
                               COALESCE(o.offer_amount, o.offered_price) AS ""Güncel Teklif (₺)"",
                               o.round_count || ' / 3' AS ""Tur"",
                               CASE o.status
                                    WHEN 'pending' THEN 'Beklemede'
                                    WHEN 'countered' THEN 'Karşı Teklif Geldi'
                                    WHEN 'accepted' THEN 'Onaylandı (24 Sa Rezerve)'
                                    WHEN 'suspended' THEN 'Askıda (Başka Alıcıda Rezerve)'
                                    WHEN 'rejected' THEN 'Reddedildi'
                                    WHEN 'expired' THEN 'Süresi Doldu'
                                    WHEN 'unpaid_expired' THEN 'Ödenmedi (İhlal)'
                                    WHEN 'used' THEN 'Satın Alındı'
                                    ELSE o.status END AS ""Durum"",
                               COALESCE(o.reserved_until, o.expires_at) AS ""Son İşlem Tarihi"",
                               o.status AS ""HamDurum"",
                               o.round_count AS ""TurSayisi"",
                               COALESCE(o.last_offered_by, o.buyer_id) AS ""SonTeklifVerenID""
                        FROM offers o
                        JOIN products p ON o.product_id = p.product_id
                        WHERE o.buyer_id = @uid
                        ORDER BY o.created_at DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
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

        private void LoadMyBids()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               MAX(b.bid_amount) AS ""En Yüksek Peyim (₺)"",
                               COALESCE(MAX(b.max_auto_bid), MAX(b.bid_amount)) AS ""Oto-Üst Limitim (₺)"",
                               p.current_bid AS ""Güncel Pey (₺)"",
                               CASE
                                    WHEN p.stock <= 0 THEN 'Satıldı / Tamamlandı'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP AND p.reserve_price IS NOT NULL AND p.current_bid < p.reserve_price THEN 'Rezerv Aşılmadı (İptal)'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP AND p.highest_bidder_id = @uid THEN 'Kazandınız! (Satın Alın)'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP THEN 'Sona Erdi (Kaybettiniz)'
                                    WHEN p.highest_bidder_id = @uid THEN 'Öndesiniz (Lider)'
                                    ELSE 'Geçildiniz!' END AS ""Müzayede Durumu"",
                               p.auction_end_time AS ""Bitiş Zamanı""
                        FROM bids b
                        JOIN products p ON b.product_id = p.product_id
                        WHERE b.bidder_id = @uid
                          AND COALESCE(b.is_cancelled, FALSE) = FALSE
                        GROUP BY p.product_id, p.title, p.current_bid, p.highest_bidder_id, p.auction_end_time, p.stock, p.reserve_price
                        ORDER BY p.auction_end_time DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvBids.DataSource = dt;
                            if (dgvBids.Rows.Count > 0) dgvBids.Rows[0].Selected = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müzayede geçmişi yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PromptSellerReview(int orderId, int productId, string productTitle)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    int sellerId = 0;
                    string storeName = "Satıcı";
                    using (var sCmd = new NpgsqlCommand(@"
                        SELECT p.seller_id, COALESCE(NULLIF(u.store_name, ''), u.full_name)
                        FROM products p
                        JOIN users u ON p.seller_id = u.user_id
                        WHERE p.product_id = @pid", conn))
                    {
                        sCmd.Parameters.AddWithValue("@pid", productId);
                        using (var r = sCmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                sellerId = r.GetInt32(0);
                                storeName = r.GetString(1);
                            }
                        }
                    }

                    if (sellerId == 0) return;

                    using (var chk = new NpgsqlCommand("SELECT COUNT(1) FROM seller_reviews WHERE order_id = @oid AND buyer_id = @uid", conn))
                    {
                        chk.Parameters.AddWithValue("@oid", orderId);
                        chk.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        if (Convert.ToInt64(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Bu sipariş için satıcı değerlendirmeniz zaten kaydedilmiş. (Her sipariş başına 1 kez puan verilebilir.)", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string ratingStr = Microsoft.VisualBasic.Interaction.InputBox(
                        $"'{storeName}' mağazasının '{productTitle}' teslimatını 1 ile 5 arasında puanlayın (Örn: 5):",
                        "Satıcı Değerlendirmesi (1-5 Yıldız)", "5");

                    if (string.IsNullOrWhiteSpace(ratingStr)) return;

                    if (!int.TryParse(ratingStr.Trim(), out int rating) || rating < 1 || rating > 5)
                    {
                        MessageBox.Show("Lütfen 1 ile 5 arasında bir tam sayı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string comment = Microsoft.VisualBasic.Interaction.InputBox(
                        $"'{storeName}' mağazası için kısa yorumunuz (İsteğe bağlı):",
                        "Mağaza Yorumu", "Sorunsuz ve özenli paketleme, teşekkürler.");

                    using (var ins = new NpgsqlCommand(@"
                        INSERT INTO seller_reviews (order_id, product_id, buyer_id, seller_id, rating, comment)
                        VALUES (@oid, @pid, @uid, @sid, @rat, @cmt)", conn))
                    {
                        ins.Parameters.AddWithValue("@oid", orderId);
                        ins.Parameters.AddWithValue("@pid", productId);
                        ins.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        ins.Parameters.AddWithValue("@sid", sellerId);
                        ins.Parameters.AddWithValue("@rat", rating);
                        ins.Parameters.AddWithValue("@cmt", (comment ?? "").Trim());
                        ins.ExecuteNonQuery();
                    }

                    NotificationService.Send(sellerId, "Değerlendirme", "Yeni Mağaza Değerlendirmesi",
                        $"{CurrentUser.FullName}, '{productTitle}' siparişi için mağazanıza {rating}/5 puan verdi.", "SellerDashboard", orderId);

                    MessageBox.Show($"Teşekkürler! {rating}/5 yıldızlı mağaza değerlendirmeniz kaydedildi.", "Değerlendirme Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyOrders();
                }
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
            {
                MessageBox.Show("Bu sipariş için değerlendirmeniz zaten kayıtlı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Değerlendirme kaydedilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleSelectedOfferAction()
        {
            var row = GetSelectedRow(dgvOffers);
            if (row == null) return;

            int offerId = Convert.ToInt32(row.Cells["Teklif ID"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);
            decimal currentAmt = Convert.ToDecimal(row.Cells["Güncel Teklif (₺)"].Value);
            string rawStatus = Convert.ToString(row.Cells["HamDurum"].Value);
            int roundCount = Convert.ToInt32(row.Cells["TurSayisi"].Value);
            int lastOfferedBy = Convert.ToInt32(row.Cells["SonTeklifVerenID"].Value);

            if (rawStatus != "countered" || lastOfferedBy == CurrentUser.UserId)
            {
                MessageBox.Show("Bu teklifte şu an karşı taraftan yanıt bekleniyor veya teklif sonuçlanmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maxRounds = ParameterService.GetInt("MAX_NEGOTIATION_ROUNDS", 3);
            string prompt = $"Satıcı '{title}' ürünü için {currentAmt:N2} ₺ karşı teklif gönderdi (Tur {roundCount}/{maxRounds}).\n\n" +
                            "• EVET: Karşı teklifi KABUL ET (Ürün size 24 saat rezerve edilir)\n" +
                            "• HAYIR: Teklifi REDDET\n" +
                            (roundCount < maxRounds ? "• İPTAL: Yeni bir KARŞI TEKLİF tutarı gir" : "• İPTAL: Pencereyi kapat (3. tura ulaşıldı, yeni karşı teklif kapalı)");

            var ans = MessageBox.Show(prompt, "Karşı Teklif Yanıtı", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            string msg;
            if (ans == DialogResult.Yes)
            {
                OfferService.AcceptOffer(offerId, CurrentUser.UserId, out msg);
                MessageBox.Show(msg, "Teklif Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (ans == DialogResult.No)
            {
                OfferService.RejectOffer(offerId, CurrentUser.UserId, out msg);
                MessageBox.Show(msg, "Teklif Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (ans == DialogResult.Cancel && roundCount < maxRounds)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Yeni karşı teklif tutarınızı girin (Tur {roundCount + 1}/{maxRounds}):",
                    "Karşı Teklif Gönder",
                    currentAmt.ToString("0.##", CultureInfo.InvariantCulture));

                if (!string.IsNullOrWhiteSpace(input) &&
                    decimal.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal newAmt))
                {
                    OfferService.SendCounterOffer(offerId, CurrentUser.UserId, newAmt, out msg);
                    MessageBox.Show(msg, "Karşı Teklif", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            LoadMyOffers();
            UpdateActionButtonText();
        }

        private void HandleSelectedOrderAction()
        {
            var row = GetSelectedRow(dgvOrders);
            if (row == null) return;

            int orderId = Convert.ToInt32(row.Cells["Sipariş No"].Value);
            int productId = Convert.ToInt32(row.Cells["Ürün ID"].Value);
            int qty = Convert.ToInt32(row.Cells["Adet"].Value);
            string status = Convert.ToString(row.Cells["Escrow / Sipariş Durumu"].Value);
            string title = Convert.ToString(row.Cells["Ürün Adı"].Value);
            object deadlineObj = row.Cells["Son Kargo Tarihi"].Value;
            bool timerPaused = row.Cells["SayacDurdu"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["SayacDurdu"].Value);

            if (status == "Tamamlandı" || status == "Completed")
            {
                var postChoice = MessageBox.Show(
                    $"#{orderId} numaralı '{title}' siparişi için işlem seçin:\n\n" +
                    "• EVET: Satıcı Mağazayı Puanla (1-5 Yıldız)\n" +
                    "• HAYIR: Teslim Sonrası 14 Günlük İade / Anlaşmazlık Talebi Aç",
                    "Tamamlanan Sipariş İşlemleri", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (postChoice == DialogResult.Yes)
                {
                    PromptSellerReview(orderId, productId, title);
                }
                else if (postChoice == DialogResult.No)
                {
                    using (var msgDisputeForm = new MessagesAndDisputesForm(null, orderId))
                    {
                        msgDisputeForm.ShowDialog();
                    }
                    LoadAllData();
                }
                return;
            }

            if (status.StartsWith("İtirazlı"))
            {
                using (var msgDisputeForm = new MessagesAndDisputesForm(null, orderId))
                {
                    msgDisputeForm.ShowDialog();
                }
                LoadAllData();
                return;
            }

            if (status == "Escrow (Güvende)")
            {
                if (timerPaused)
                {
                    MessageBox.Show("Satıcı hesabı yönetici incelemesi/askısı altında olduğu için kargo süresi sayacı geçici olarak durdurulmuştur.",
                        "Kargo Sayacı Durduruldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool deadlinePassed = deadlineObj != null && deadlineObj != DBNull.Value && Convert.ToDateTime(deadlineObj) <= DateTime.Now;
                if (!deadlinePassed)
                {
                    string dlText = (deadlineObj != null && deadlineObj != DBNull.Value)
                        ? Convert.ToDateTime(deadlineObj).ToString("dd.MM.yyyy HH:mm")
                        : "3 iş günü";
                    MessageBox.Show($"Satıcının kargoya verme süresi henüz dolmamıştır (Son Kargo Tarihi: {dlText}).", "Kargo Bekleniyor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var cancelAns = MessageBox.Show(
                    $"Satıcı kargo süresini geçirdi. #{orderId} numaralı siparişi iptal edip Escrow tutarınızı iade almak istiyor musunuz?",
                    "Kargo Gecikmesi - İptal & İade", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cancelAns != DialogResult.Yes) return;

                using (var conn = DbHelper.GetConnection())
                using (var trans = conn.BeginTransaction())
                {
                    using (var cmd1 = new NpgsqlCommand("UPDATE orders SET status = 'İptal Edildi (İade)' WHERE order_id = @oid AND buyer_id = @uid", conn, trans))
                    {
                        cmd1.Parameters.AddWithValue("@oid", orderId);
                        cmd1.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        cmd1.ExecuteNonQuery();
                    }
                    using (var cmd2 = new NpgsqlCommand("UPDATE products SET stock = stock + @qty WHERE product_id = @pid", conn, trans))
                    {
                        cmd2.Parameters.AddWithValue("@qty", qty);
                        cmd2.Parameters.AddWithValue("@pid", productId);
                        cmd2.ExecuteNonQuery();
                    }
                    trans.Commit();
                }

                MessageBox.Show("Sipariş iptal edildi ve Escrow ödemeniz hesabınıza iade edildi.", "İade Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyOrders();
                UpdateActionButtonText();
                return;
            }

            if (status == "Kargoda")
            {
                var ans = MessageBox.Show(
                    $"#{orderId} numaralı '{title}' siparişini sorunsuz teslim aldınız mı?\n\n" +
                    "• EVET: Teslimatı onaylar ve Escrow tutarını satıcıya aktarır.\n" +
                    "• HAYIR: Sorun/İtiraz bildirir, satıcıya 3 gün yanıt süresi tanır ve Escrow ödemesini dondurur.",
                    "Teslimat Onayı & Escrow Güvencesi", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (ans == DialogResult.Cancel) return;

                if (ans == DialogResult.Yes)
                {
                    using (var conn = DbHelper.GetConnection())
                    using (var cmd = new NpgsqlCommand("UPDATE orders SET status = 'Tamamlandı', completed_at = CURRENT_TIMESTAMP WHERE order_id = @oid AND buyer_id = @uid", conn))
                    {
                        cmd.Parameters.AddWithValue("@oid", orderId);
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Teslimat onaylandı! Escrow ödemesi satıcıya serbest bırakıldı. (Teslim sonrası 14 gün içinde yasal iade hakkınız saklıdır.)", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyOrders();
                    UpdateActionButtonText();
                    PromptSellerReview(orderId, productId, title);
                }
                else
                {
                    using (var msgDisputeForm = new MessagesAndDisputesForm(null, orderId))
                    {
                        msgDisputeForm.ShowDialog();
                    }
                    LoadMyOrders();
                    UpdateActionButtonText();
                }
            }
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) HandleSelectedOrderAction();
        }

        private void dgvOffers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) HandleSelectedOfferAction();
        }

        private void btnGoToProduct_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                var orderRow = GetSelectedRow(dgvOrders);
                if (orderRow != null)
                {
                    string status = Convert.ToString(orderRow.Cells["Escrow / Sipariş Durumu"].Value);
                    if (status == "Kargoda" || status == "Escrow (Güvende)" || status == "Tamamlandı" || status == "Completed" || status.StartsWith("İtirazlı"))
                    {
                        HandleSelectedOrderAction();
                        return;
                    }
                }
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                var offerRow = GetSelectedRow(dgvOffers);
                if (offerRow != null)
                {
                    string rawStatus = Convert.ToString(offerRow.Cells["HamDurum"].Value);
                    int lastBy = Convert.ToInt32(offerRow.Cells["SonTeklifVerenID"].Value);
                    if (rawStatus == "countered" && lastBy != CurrentUser.UserId)
                    {
                        HandleSelectedOfferAction();
                        return;
                    }
                }
            }

            DataGridView activeGrid = null;
            if (tabControl1.SelectedIndex == 0) activeGrid = dgvOrders;
            else if (tabControl1.SelectedIndex == 1) activeGrid = dgvOffers;
            else if (tabControl1.SelectedIndex == 2) activeGrid = dgvBids;

            var row = GetSelectedRow(activeGrid);
            if (row == null)
            {
                MessageBox.Show("Lütfen listeden gitmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(row.Cells["Ürün ID"].Value);
            ProductDetailForm detailForm = new ProductDetailForm(productId);
            detailForm.ShowDialog();
            LoadAllData();
            UpdateActionButtonText();
        }
    }
}