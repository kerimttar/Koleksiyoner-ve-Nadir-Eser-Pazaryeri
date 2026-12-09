using System;
using System.Data;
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
            btnUpdateStock.Click += btnUpdateStock_Click;
        }

        private void SellerDashboardForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName}";
            LoadMyProducts();
            LoadIncomingOffers();
        }

        // Sadece giriş yapan satıcıya ait ürünler
        private void LoadMyProducts()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT product_id AS ""ID"",
                               title AS ""Ürün Adı"",
                               category AS ""Kategori"",
                               CASE WHEN COALESCE(sale_type, 'direct') = 'auction' THEN 'Müzayede' ELSE 'Sabit Fiyat' END AS ""Satış Türü"",
                               price AS ""Fiyat (₺)"",
                               COALESCE(current_bid, 0) AS ""Güncel Pey (₺)"",
                               stock AS ""Stok"",
                               CASE WHEN rare_approved = TRUE THEN 'Nadir Eser (Onaylı)'
                                    WHEN is_rare_request = TRUE THEN 'Nadir Onayı Bekliyor'
                                    ELSE 'Standart Ürün' END AS ""Durum"",
                               certificate_code AS ""Sertifika Kodu""
                        FROM products
                        WHERE seller_id = @sid
                        ORDER BY product_id DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMyProducts.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Satıcının ürünlerine gelen pazarlık tekliflerini listele
        private void LoadIncomingOffers()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT o.offer_id AS ""Teklif ID"",
                               p.title AS ""Ürün Adı"",
                               u.full_name AS ""Alıcı"",
                               p.price AS ""Liste Fiyatı (₺)"",
                               o.offered_price AS ""Teklif Edilen (₺)"",
                               CASE o.status 
                                    WHEN 'pending' THEN 'Beklemede'
                                    WHEN 'accepted' THEN 'Onaylandı'
                                    WHEN 'rejected' THEN 'Reddedildi'
                                    WHEN 'used' THEN 'Sipariş Verildi'
                                    ELSE o.status END AS ""Durum""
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
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklifler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // STOK GÜNCELLEME (Sabit fiyatlı ürünler için)
        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvMyProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen stoğunu güncellemek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string saleType = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Satış Türü"].Value);
            if (saleType == "Müzayede")
            {
                MessageBox.Show("Müzayede ürünlerinin stoğu 1 adet ile sınırlıdır, değiştirilemez.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int productId = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Ürün Adı"].Value);
            int currentStock = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["Stok"].Value);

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

        // Teklif Onayla / Reddet Ortak Metodu
        private void UpdateOfferStatus(string newStatus)
        {
            if (dgvOffers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden işlem yapmak istediğiniz teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = Convert.ToString(dgvOffers.SelectedRows[0].Cells["Durum"].Value);
            if (currentStatus != "Beklemede")
            {
                MessageBox.Show("Bu teklif zaten sonuçlandırılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int offerId = Convert.ToInt32(dgvOffers.SelectedRows[0].Cells["Teklif ID"].Value);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "UPDATE offers SET status = @status WHERE offer_id = @oid";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@oid", offerId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadIncomingOffers();
                string msg = newStatus == "accepted" ? "Pazarlık teklifi onaylandı!" : "Pazarlık teklifi reddedildi.";
                MessageBox.Show(msg, "Teklif Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklif güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcceptOffer_Click(object sender, EventArgs e) => UpdateOfferStatus("accepted");
        private void btnRejectOffer_Click(object sender, EventArgs e) => UpdateOfferStatus("rejected");

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddProductFormcs())
            {
                addForm.ShowDialog();
            }
            LoadMyProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMyProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Ürün Adı"].Value);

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
                // Sipariş veya teklif kaydı varsa fiziksel silme yerine stoğu 0'a çekerek yayından kaldırma seçeneği sun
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
            LoadMyProducts();
            LoadIncomingOffers();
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