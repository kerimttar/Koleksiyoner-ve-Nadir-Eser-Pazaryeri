using System;
using System.Data;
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
            this.Load += MyActivityForm_Load;
            btnRefresh.Click += btnRefresh_Click;
            btnGoToProduct.Click += btnGoToProduct_Click;
            dgvOrders.CellDoubleClick += dgvOrders_CellDoubleClick;
            dgvOrders.SelectionChanged += (s, e) => UpdateActionButtonText();
            tabControl1.SelectedIndexChanged += (s, e) => UpdateActionButtonText();
        }

        private void MyActivityForm_Load(object sender, EventArgs e)
        {
            ProcessAutoEscrowReleases();
            LoadAllData();
            UpdateActionButtonText();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ProcessAutoEscrowReleases();
            LoadAllData();
            UpdateActionButtonText();
        }

        private void UpdateActionButtonText()
        {
            if (tabControl1.SelectedIndex == 0 && dgvOrders.SelectedRows.Count > 0)
            {
                string status = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Escrow / Sipariş Durumu"].Value);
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
            }
            btnGoToProduct.Text = "Seçili Ürünün Detayına Git";
        }

        private void ProcessAutoEscrowReleases()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE orders 
                    SET status = 'Tamamlandı' 
                    WHERE status = 'Kargoda' 
                      AND escrow_release_at IS NOT NULL 
                      AND escrow_release_at <= CURRENT_TIMESTAMP", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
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
                               COALESCE(o.tracking_number, 'Satıcı Kargosu Bekleniyor') AS ""Kargo Takip No"",
                               o.ship_deadline AS ""Son Kargo Tarihi"",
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
                               o.offered_price AS ""Teklifim (₺)"",
                               CASE o.status
                                    WHEN 'pending' THEN 'Beklemede'
                                    WHEN 'accepted' THEN 'Onaylandı (Sepete Eklenebilir)'
                                    WHEN 'rejected' THEN 'Reddedildi'
                                    WHEN 'used' THEN 'Satın Alındı'
                                    ELSE o.status END AS ""Durum"",
                               o.created_at AS ""Teklif Tarihi""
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müzayede geçmişi yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleSelectedOrderAction()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Sipariş No"].Value);
            int productId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Ürün ID"].Value);
            int qty = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Adet"].Value);
            string status = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Escrow / Sipariş Durumu"].Value);
            string title = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Ürün Adı"].Value);
            object deadlineObj = dgvOrders.SelectedRows[0].Cells["Son Kargo Tarihi"].Value;

            if (status == "Tamamlandı" || status == "Completed")
            {
                MessageBox.Show("Bu siparişin teslimatı zaten onaylanmış ve Escrow ödemesi satıcıya aktarılmıştır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "İtirazlı (Admin İncelemesinde)")
            {
                MessageBox.Show("Bu sipariş için itiraz kaydınız aktiftir. Escrow ödemesi moderasyon incelemesi bitene kadar dondurulmuştur.", "İtiraz Aktif", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "İptal Edildi (İade)")
            {
                MessageBox.Show("Bu sipariş iptal edilmiş ve Escrow tutarı tarafınıza iade edilmiştir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Satıcı kargoya vermediyse: 3 günlük süre dolduysa iptal/iade hakkı sun
            if (status == "Escrow (Güvende)")
            {
                bool deadlinePassed = deadlineObj != null && deadlineObj != DBNull.Value && Convert.ToDateTime(deadlineObj) <= DateTime.Now;
                if (!deadlinePassed)
                {
                    string dlText = (deadlineObj != null && deadlineObj != DBNull.Value)
                        ? Convert.ToDateTime(deadlineObj).ToString("dd.MM.yyyy HH:mm")
                        : "3 iş günü";
                    MessageBox.Show(
                        $"Satıcının kargoya verme süresi henüz dolmamıştır (Son Kargo Tarihi: {dlText}).\nBu tarihe kadar kargo girişi yapılmazsa siparişinizi iptal edip Escrow iadesi alabilirsiniz.",
                        "Kargo Bekleniyor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var cancelAns = MessageBox.Show(
                    $"Satıcı 3 iş günü içinde kargo takip numarası girmedi.\n#{orderId} numaralı siparişi iptal edip Escrow tutarınızı iade almak istiyor musunuz?",
                    "Kargo Gecikmesi - İptal & İade", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cancelAns != DialogResult.Yes) return;

                try
                {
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
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İptal işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // Kargodaki sipariş için: Evet -> Teslim Aldım (Onayla), Hayır -> İtiraz Et (Escrow Dondur), İptal -> Kapat
            var ans = MessageBox.Show(
                $"#{orderId} numaralı '{title}' siparişini sorunsuz teslim aldınız mı?\n\n" +
                "• EVET: Teslimatı onaylar ve Escrow tutarını satıcıya aktarır.\n" +
                "• HAYIR: Sorun/İtiraz bildirir ve Escrow ödemesini admin incelemesi için dondurur.",
                "Teslimat Onayı & Escrow Güvencesi", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (ans == DialogResult.Cancel) return;

            string targetStatus = (ans == DialogResult.Yes) ? "Tamamlandı" : "İtirazlı (Admin İncelemesinde)";

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE orders SET status = @st WHERE order_id = @oid AND buyer_id = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@st", targetStatus);
                    cmd.Parameters.AddWithValue("@oid", orderId);
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }

                if (ans == DialogResult.Yes)
                    MessageBox.Show("Teslimat onaylandı! Escrow ödemesi satıcıya serbest bırakıldı.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("İtiraz kaydınız oluşturuldu! Escrow ödemesi donduruldu ve Moderasyon ekibine iletildi.", "Escrow Donduruldu", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                LoadMyOrders();
                UpdateActionButtonText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                HandleSelectedOrderAction();
            }
        }

        private void btnGoToProduct_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0 && dgvOrders.SelectedRows.Count > 0)
            {
                string status = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Escrow / Sipariş Durumu"].Value);
                if (status == "Kargoda" || status == "Escrow (Güvende)")
                {
                    HandleSelectedOrderAction();
                    return;
                }
            }

            DataGridView activeGrid = null;
            if (tabControl1.SelectedIndex == 0) activeGrid = dgvOrders;
            else if (tabControl1.SelectedIndex == 1) activeGrid = dgvOffers;
            else if (tabControl1.SelectedIndex == 2) activeGrid = dgvBids;

            if (activeGrid == null || activeGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden gitmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(activeGrid.SelectedRows[0].Cells["Ürün ID"].Value);
            ProductDetailForm detailForm = new ProductDetailForm(productId);
            detailForm.ShowDialog();
            LoadAllData();
            UpdateActionButtonText();
        }
    }
}