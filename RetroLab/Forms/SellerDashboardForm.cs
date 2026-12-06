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
        }

        private void SellerDashboardForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName}";
            LoadMyProducts();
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
                               price AS ""Fiyat (₺)"",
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
                // order_items tablosunda bu ürüne ait sipariş kaydı var
                MessageBox.Show("Bu ürün daha önce satıldığı için silinemez (sipariş kaydı var).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMyProducts();
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // HomeForm, panele geçerken Hide() ile gizlenmişti; kapanınca onu geri getir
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
