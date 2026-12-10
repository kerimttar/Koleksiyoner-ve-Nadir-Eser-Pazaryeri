using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class HomeForm : Form
    {
        private bool IsGuest => CurrentUser.UserId == 0 || CurrentUser.Role == "Guest";

        public HomeForm()
        {
            InitializeComponent();
            chkOnlyAuctions.CheckedChanged += (s, e) => LoadProducts();
            txtSearch.TextChanged += (s, e) => LoadProducts();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                lblWelcome.Text = "Hoş geldin, Ziyaretçi (Salt Okunur Vitrin)";
                btnLogout.Text = "Giriş Yap / Kayıt Ol";
            }
            else
            {
                lblWelcome.Text = $"Hoş geldin, {CurrentUser.FullName}";
                btnLogout.Text = "Çıkış Yap";
            }

            cmbCategory.SelectedIndex = 0;
            UpdateSellerButton();
            LoadProducts();
        }

        private bool RequireLogin(string actionName)
        {
            if (!IsGuest) return true;

            var ans = MessageBox.Show(
                $"{actionName} işlemi için giriş yapmanız gerekmektedir. Giriş ekranına gitmek ister misiniz?",
                "Giriş Gerekli", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (ans == DialogResult.Yes)
            {
                RedirectToLogin();
            }
            return false;
        }

        private void RedirectToLogin()
        {
            CurrentUser.Clear();
            var login = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (login != null) login.Show();
            else new LoginForm().Show();
            this.Close();
        }

        private void UpdateSellerButton()
        {
            if (IsGuest)
            {
                btnSellerAction.Text = "Mağaza Aç (Giriş Gerekli)";
                btnSellerAction.Enabled = true;
                return;
            }

            if (CurrentUser.SellerStatus == "Approved")
            {
                btnSellerAction.Text = "Satıcı Paneline Geç";
            }
            else if (CurrentUser.SellerStatus == "Pending")
            {
                btnSellerAction.Text = "Satıcı Başvurusu İnceleniyor";
                btnSellerAction.Enabled = false;
            }
            else
            {
                btnSellerAction.Text = "Mağaza Aç (Satıcı Ol)";
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    // Askıya alınmış (Banned) satıcıların ilanları vitrinde gösterilmez
                    string query = @"
                        SELECT 
                            p.product_id AS ""ID"",
                            p.title AS ""Ürün Adı"",
                            p.category AS ""Kategori"",
                            CASE WHEN p.sale_type = 'auction' THEN 'Müzayede' ELSE 'Sabit Fiyat' END AS ""Satış Türü"",
                            CASE 
                                WHEN p.sale_type = 'auction' AND COALESCE(p.current_bid, 0) > 0 THEN p.current_bid 
                                ELSE p.price 
                            END AS ""Fiyat / Güncel Pey (₺)"",
                            p.stock AS ""Stok"",
                            CASE WHEN p.rare_approved = TRUE THEN 'Nadir Eser (Sertifikalı)' ELSE 'Standart Ürün' END AS ""Sertifika"",
                            u.store_name AS ""Satıcı Mağaza"",
                            p.auction_end_time AS ""Müzayede Bitiş""
                        FROM products p
                        JOIN users u ON p.seller_id = u.user_id
                        WHERE p.stock > 0
                          AND u.role <> 'Banned'
                          AND (COALESCE(p.sale_type, 'direct') <> 'auction' OR p.auction_end_time > CURRENT_TIMESTAMP)";

                    if (chkOnlyRare.Checked)
                    {
                        query += " AND p.rare_approved = TRUE";
                    }

                    if (chkOnlyAuctions.Checked)
                    {
                        query += " AND p.sale_type = 'auction'";
                    }

                    if (cmbCategory.SelectedIndex > 0)
                    {
                        query += " AND p.category = @cat";
                    }

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += " AND p.title ILIKE @search";
                    }

                    query += " ORDER BY p.created_at DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        if (cmbCategory.SelectedIndex > 0)
                        {
                            cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedItem.ToString());
                        }

                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                        }

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvProducts.DataSource = dt;
                            if (dgvProducts.Columns.Contains("ID"))
                                dgvProducts.Columns["ID"].Width = 45;
                            if (dgvProducts.Columns.Contains("Fiyat / Güncel Pey (₺)"))
                                dgvProducts.Columns["Fiyat / Güncel Pey (₺)"].DefaultCellStyle.Format = "N2";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkOnlyRare_CheckedChanged(object sender, EventArgs e) => LoadProducts();
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();

        private void btnSellerAction_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Mağaza açma")) return;

            if (CurrentUser.SellerStatus == "Approved")
            {
                SellerDashboardForm sellerForm = new SellerDashboardForm();
                sellerForm.Show();
                this.Hide();
            }
            else if (CurrentUser.SellerStatus == "None" || CurrentUser.SellerStatus == "Rejected")
            {
                string storeName = Microsoft.VisualBasic.Interaction.InputBox("Mağaza Adınızı Girin:", "Satıcı Başvurusu", "Retro Koleksiyon");
                if (string.IsNullOrWhiteSpace(storeName)) return;

                string iban = Microsoft.VisualBasic.Interaction.InputBox("Ödemeler İçin IBAN Numaranızı Girin:", "Satıcı Başvurusu", "TR");
                if (string.IsNullOrWhiteSpace(iban)) return;

                try
                {
                    using (var conn = DbHelper.GetConnection())
                    {
                        string query = "UPDATE users SET seller_status = 'Pending', store_name = @store, iban = @iban WHERE user_id = @id";
                        using (var cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@store", storeName.Trim());
                            cmd.Parameters.AddWithValue("@iban", iban.Trim());
                            cmd.Parameters.AddWithValue("@id", CurrentUser.UserId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    CurrentUser.SellerStatus = "Pending";
                    UpdateSellerButton();
                    MessageBox.Show("Satıcı başvurunuz alındı! Admin onayından sonra ürün ekleyebilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Başvuru hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnViewDetail_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen incelemek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedProductId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ID"].Value);
            ProductDetailForm detailForm = new ProductDetailForm(selectedProductId);
            detailForm.ShowDialog();
            LoadProducts();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Sepet")) return;

            CartForm cartForm = new CartForm();
            cartForm.ShowDialog();
            LoadProducts();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            RedirectToLogin();
        }

        private void chkOnlyRare_CheckedChanged_1(object sender, EventArgs e) => chkOnlyRare_CheckedChanged(sender, e);
        private void cmbCategory_SelectedIndexChanged_1(object sender, EventArgs e) => cmbCategory_SelectedIndexChanged(sender, e);
        private void btnSellerAction_Click_1(object sender, EventArgs e) => btnSellerAction_Click(sender, e);
        private void btnCart_Click_1(object sender, EventArgs e) => btnCart_Click(sender, e);
        private void btnLogout_Click_1(object sender, EventArgs e) => btnLogout_Click(sender, e);
        private void btnViewDetail_Click_1(object sender, EventArgs e) => btnViewDetail_Click(sender, e);

        private void HomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (CurrentUser.UserId != 0 || CurrentUser.Role == "Guest")
            {
                Application.Exit();
            }
        }

        private void btnMyActivity_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Sipariş ve teklif takibi")) return;

            MyActivityForm activityForm = new MyActivityForm();
            activityForm.ShowDialog();
            LoadProducts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}