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
        }

        private void MyActivityForm_Load(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadMyOrders();
            LoadMyOffers();
            LoadMyBids();
        }

        // 1. GEÇMİŞ SİPARİŞLERİM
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
                               oi.unit_price AS ""Birim Fiyat (₺)"",
                               (oi.quantity * oi.unit_price) AS ""Toplam (₺)"",
                               o.status AS ""Durum"",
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

        // 3. MÜZAYEDE TEKLİFLERİM (Pey Geçmişi & Liderlik Durumu)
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

        // AKTİF SEKMEDEKİ SEÇİLİ ÜRÜNÜN DETAY SAYFASINI AÇ
        private void btnGoToProduct_Click(object sender, EventArgs e)
        {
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