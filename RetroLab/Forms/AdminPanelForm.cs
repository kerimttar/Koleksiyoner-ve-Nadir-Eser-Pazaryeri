using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class AdminPanelForm : Form
    {
        private static readonly Random Rng = new Random();

        public AdminPanelForm()
        {
            InitializeComponent();
        }

        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            lblAdmin.Text = $"Yönetici: {CurrentUser.FullName} ({CurrentUser.Role})";
            RefreshAll();
        }

        private void RefreshAll()
        {
            LoadSellerApplications();
            LoadRareRequests();
        }

        // ---------- LİSTELER ----------

        private void LoadSellerApplications()
        {
            string sql = @"
                SELECT user_id AS ""ID"",
                       full_name AS ""Ad Soyad"",
                       email AS ""E-posta"",
                       store_name AS ""Mağaza Adı"",
                       iban AS ""IBAN""
                FROM users
                WHERE seller_status = 'Pending'
                ORDER BY user_id";
            FillGrid(dgvSellers, sql);
        }

        private void LoadRareRequests()
        {
            string sql = @"
                SELECT p.product_id AS ""ID"",
                       p.title AS ""Ürün Adı"",
                       u.store_name AS ""Satıcı Mağaza"",
                       p.category AS ""Kategori"",
                       p.price AS ""Fiyat (₺)"",
                       p.origin_country AS ""Menşei"",
                       p.estimated_value AS ""Tahmini Değer (₺)"",
                       p.description AS ""Açıklama""
                FROM products p
                JOIN users u ON p.seller_id = u.user_id
                WHERE p.is_rare_request = TRUE AND p.rare_approved = FALSE
                ORDER BY p.product_id";
            FillGrid(dgvRare, sql);
        }

        private void FillGrid(DataGridView grid, string sql)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tabloda seçili satırın ID'sini verir, seçim yoksa uyarıp null döner
        private int? GetSelectedId(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
        }

        // ---------- SATICI BAŞVURULARI ----------

        private void btnApproveSeller_Click(object sender, EventArgs e)
        {
            SetSellerStatus("Approved", "onaylandı");
        }

        private void btnRejectSeller_Click(object sender, EventArgs e)
        {
            SetSellerStatus("Rejected", "reddedildi");
        }

        private void SetSellerStatus(string newStatus, string resultText)
        {
            int? id = GetSelectedId(dgvSellers);
            if (id == null) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE users SET seller_status = @status WHERE user_id = @id AND seller_status = 'Pending'", conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Satıcı başvurusu " + resultText + ".", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSellerApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- NADİR ESER ONAYLARI ----------

        private void btnApproveRare_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvRare);
            if (id == null) return;

            string code = txtCertificate.Text.Trim();
            if (code.Length == 0)
            {
                // Örnek: RL-CERT-2026-2-481
                code = $"RL-CERT-{DateTime.Now.Year}-{id.Value}-{Rng.Next(100, 1000)}";
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET rare_approved = TRUE, certificate_code = @code WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                txtCertificate.Clear();
                MessageBox.Show("Ürün nadir eser olarak onaylandı.\nSertifika kodu: " + code, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Onay hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nadir talebini reddeder: ürün silinmez, standart ürün olarak satışta kalır
        private void btnRejectRare_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvRare);
            if (id == null) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET is_rare_request = FALSE WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Nadir eser talebi reddedildi. Ürün standart ürün olarak satışta kalır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- GENEL ----------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.Clear();

            // Giriş ekranı Hide() ile gizlendi, yenisini açmak yerine onu geri getiriyoruz
            var login = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (login != null) login.Show();
            else new LoginForm().Show();

            this.Close();
        }

        // Çıkış Yap'a basmadan pencere kapatılırsa uygulama tamamen kapansın
        private void AdminPanelForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (CurrentUser.UserId != 0)
            {
                Application.Exit();
            }
        }
    }
}
