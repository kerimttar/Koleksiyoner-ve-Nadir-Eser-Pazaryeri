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
        }

        private void MyActivityForm_Load(object sender, EventArgs e)
        {
            ProcessAutoEscrowReleases();
            LoadAllData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ProcessAutoEscrowReleases();
            LoadAllData();
        }

        // RAPOR MADDE 14: Kargoya verildikten sonra 7 gün içinde itiraz edilmezse Escrow otomatik serbest bırakılır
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

        // 1. GEÇMİŞ SİPARİŞLERİM (Escrow & Kargo Takip Durumu)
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
                               COALESCE(o.tracking_number, 'Kargo Bekleniyor') AS ""Kargo Takip No"",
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

        // 2. PAZARLIK TEKLİFLERİM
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

        // 3. MÜZAYEDE TEKLİFLERİM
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
                               p.current_bid AS ""Güncel Pey (₺)"",
                               CASE
                                    WHEN p.stock <= 0 THEN 'Satıldı / Tamamlandı'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP AND p.highest_bidder_id = @uid THEN 'Kazandınız! (Satın Alın)'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP THEN 'Sona Erdi (Kaybettiniz)'
                                    WHEN p.highest_bidder_id = @uid THEN 'Öndesiniz (Lider)'
                                    ELSE 'Geçildiniz!' END AS ""Müzayede Durumu"",
                               p.auction_end_time AS ""Bitiş Zamanı""
                        FROM bids b
                        JOIN products p ON b.product_id = p.product_id
                        WHERE b.bidder_id = @uid
                        GROUP BY p.product_id, p.title, p.current_bid, p.highest_bidder_id, p.auction_end_time, p.stock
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

        private void ConfirmDeliveryForSelectedOrder()
        {
            if (dgvOrders.SelectedRows.Count == 0) return;

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Sipariş No"].Value);
            string status = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Escrow / Sipariş Durumu"].Value);
            string title = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Ürün Adı"].Value);

            if (status == "Tamamlandı" || status == "Completed")
            {
                MessageBox.Show("Bu siparişin teslimatı zaten onaylanmış ve Escrow ödemesi satıcıya aktarılmıştır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "Escrow (Güvende)")
            {
                MessageBox.Show("Satıcı henüz kargo takip numarası girmemiştir. Kargoya verildikten sonra teslimat onayı verebilirsiniz.", "Kargo Bekleniyor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ans = MessageBox.Show(
                $"#{orderId} numaralı '{title}' siparişini sorunsuz teslim aldığınızı onaylıyor musunuz?\n\nOnayladığınızda Escrow havuzundaki tutar satıcı hesabına aktarılacaktır.",
                "Teslimat & Escrow Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ans != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE orders SET status = 'Tamamlandı' WHERE order_id = @oid AND buyer_id = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@oid", orderId);
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Teslimat onaylandı! Escrow ödemesi satıcıya serbest bırakıldı.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslimat onay hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ConfirmDeliveryForSelectedOrder();
            }
        }

        // AKTİF SEKMEDEKİ SEÇİLİ ÜRÜNÜN DETAY SAYFASINI AÇ VEYA TESLİMATI ONAYLA
        private void btnGoToProduct_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                if (dgvOrders.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen listeden bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string status = Convert.ToString(dgvOrders.SelectedRows[0].Cells["Escrow / Sipariş Durumu"].Value);
                if (status == "Kargoda")
                {
                    ConfirmDeliveryForSelectedOrder();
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
        }
    }
}