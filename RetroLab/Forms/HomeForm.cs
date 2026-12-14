using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class HomeForm : Form
    {
        private bool IsGuest => CurrentUser.UserId == 0 || string.Equals(CurrentUser.Role, "Guest", StringComparison.OrdinalIgnoreCase);
        private bool _isLoaded = false;

        public HomeForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            chkOnlyAuctions.CheckedChanged += (s, e) => { if (_isLoaded) LoadProducts(); };
            chkOnlyFavorites.CheckedChanged += chkOnlyFavorites_CheckedChanged;
            txtSearch.TextChanged += (s, e) => { if (_isLoaded) LoadProducts(); };

            btnNotifications.Click += btnNotifications_Click;
            btnMessages.Click += btnMessages_Click;
            btnProfile.Click += btnProfile_Click;

            lblWelcome.Cursor = Cursors.Hand;
            lblWelcome.Click += (s, e) =>
            {
                if (!IsGuest) OpenFavoritesAndFollows();
            };
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                lblWelcome.Text = "RetroLab | Ziyaretçi (Salt Okunur Vitrin)";
                btnLogout.Text = "Giriş / Kayıt";
                btnNotifications.Text = "Bildirimler (0)";
                chkOnlyFavorites.Enabled = false;
            }
            else
            {
                lblWelcome.Text = $"RetroLab | {CurrentUser.FullName}  [Favori & Takip Listem ★]";
                btnLogout.Text = "Çıkış Yap";
                UpdateNotificationBadge();
            }

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            UpdateSellerButton();
            _isLoaded = true;
            LoadProducts();
        }

        private void chkOnlyFavorites_CheckedChanged(object sender, EventArgs e)
        {
            if (!_isLoaded) return;

            LoadProducts();
            if (chkOnlyFavorites.Checked && !IsGuest)
            {
                var ans = MessageBox.Show(
                    "Vitrin favori ürünlerinizle filtrelendi.\n\nÜrün, Satıcı ve Müzayede takip listelerinin tamamını içeren 'Favoriler & Takip Listesi' ekranını açmak ister misiniz?",
                    "Favoriler & Takip Listesi (Ekran 6)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (ans == DialogResult.Yes)
                {
                    OpenFavoritesAndFollows();
                }
            }
        }

        private void OpenFavoritesAndFollows()
        {
            using (var favForm = new FavoritesAndFollowsForm())
            {
                favForm.ShowDialog(this);
            }
            UpdateNotificationBadge();
            LoadProducts();
        }

        private void UpdateNotificationBadge()
        {
            if (IsGuest) return;
            try
            {
                int unread = NotificationService.GetUnreadCount(CurrentUser.UserId);
                btnNotifications.Text = $"Bildirimler ({unread})";
                btnNotifications.ForeColor = unread > 0
                    ? Theme.UyariAcik
                    : Color.White;
            }
            catch
            {
                btnNotifications.Text = "Bildirimler (0)";
            }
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

        private bool IsApprovedSeller()
        {
            return string.Equals(CurrentUser.SellerStatus, "Approved", StringComparison.OrdinalIgnoreCase)
                || string.Equals(CurrentUser.Role, "seller", StringComparison.OrdinalIgnoreCase);
        }

        private void UpdateSellerButton()
        {
            if (IsGuest)
            {
                btnSellerAction.Visible = false;
                btnProfile.Text = "Hesabım / Satıcı Ol";
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("SELECT role, seller_status FROM users WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", CurrentUser.UserId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            CurrentUser.Role = r.IsDBNull(0) ? "User" : r.GetString(0);
                            CurrentUser.SellerStatus = r.IsDBNull(1) ? "None" : r.GetString(1);
                        }
                    }
                }
            }
            catch { }

            if (IsApprovedSeller())
            {
                btnSellerAction.Visible = true;
                btnSellerAction.Enabled = true;
                btnSellerAction.Text = "Mağaza Paneli";
                btnProfile.Text = "Hesabım & Mağaza Ayarları";
            }
            else
            {
                // Onaylı satıcı değilken ikinci aynı işlevli butonu tamamen gizle
                btnSellerAction.Visible = false;

                if (string.Equals(CurrentUser.SellerStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                    btnProfile.Text = "Hesabım (Başvuru İnceleniyor)";
                else if (string.Equals(CurrentUser.SellerStatus, "Rejected", StringComparison.OrdinalIgnoreCase))
                    btnProfile.Text = "Hesabım (Başvuru Reddedildi)";
                else if (string.Equals(CurrentUser.SellerStatus, "Revoked", StringComparison.OrdinalIgnoreCase))
                    btnProfile.Text = "Hesabım (Yetki Geri Alındı)";
                else
                    btnProfile.Text = "Hesabım & Satıcı Başvurusu";
            }
        }

        private void LoadProducts()
        {
            if (!_isLoaded) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT 
                            p.product_id AS ""ID"",
                            p.title AS ""Ürün Adı"",
                            p.category AS ""Kategori"",
                            CASE 
                                WHEN p.sale_type = 'auction' AND p.auction_start_time > CURRENT_TIMESTAMP THEN 'Müzayede (Yakında)'
                                WHEN p.sale_type = 'auction' THEN 'Müzayede (Canlı)'
                                ELSE 'Sabit Fiyat' 
                            END AS ""Satış Türü"",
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
                          AND COALESCE(p.is_hidden_by_moderation, FALSE) = FALSE
                          AND COALESCE(u.is_deleted, FALSE) = FALSE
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

                    if (chkOnlyFavorites.Checked && !IsGuest)
                    {
                        query += " AND EXISTS (SELECT 1 FROM favorites f WHERE f.product_id = p.product_id AND f.user_id = @uid)";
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
                        if (chkOnlyFavorites.Checked && !IsGuest)
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        }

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
                            if (dgvProducts.Rows.Count > 0)
                                dgvProducts.Rows[0].Selected = true;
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
                Debug.WriteLine("Ürünler yüklenirken hata: " + ex.Message);
            }
        }

        private void chkOnlyRare_CheckedChanged(object sender, EventArgs e)
        {
            if (_isLoaded) LoadProducts();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoaded) LoadProducts();
        }

        private void btnSellerAction_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Mağaza paneli")) return;

            if (IsApprovedSeller())
            {
                SellerDashboardForm sellerForm = new SellerDashboardForm();
                sellerForm.Show();
                this.Hide();
            }
            else
            {
                UpdateSellerButton();
                MessageBox.Show("Mağaza paneline erişmek için önce satıcı başvurunuzun onaylanması gerekir.", "Yetki Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Hesabım & Mağaza Ayarları")) return;
            OpenProfileAndStore();
        }

        private void OpenProfileAndStore()
        {
            using (var profileForm = new ProfileAndStoreForm())
            {
                profileForm.ShowDialog(this);
            }

            if (CurrentUser.UserId == 0)
            {
                RedirectToLogin();
                return;
            }

            UpdateSellerButton();
            UpdateNotificationBadge();
            LoadProducts();
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Bildirim merkezi")) return;

            using (var notifForm = new NotificationsForm())
            {
                notifForm.ShowDialog(this);
            }
            UpdateNotificationBadge();
        }

        private void btnMessages_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Mesajlar & İade Talepleri")) return;

            using (var msgForm = new MessagesAndDisputesForm())
            {
                msgForm.ShowDialog(this);
            }
            UpdateNotificationBadge();
        }

        private void btnViewDetail_Click(object sender, EventArgs e)
        {
            var row = dgvProducts.SelectedRows.Count > 0
                ? dgvProducts.SelectedRows[0]
                : (dgvProducts.CurrentRow != null && dgvProducts.CurrentRow.Index >= 0 ? dgvProducts.CurrentRow : null);

            if (row == null)
            {
                MessageBox.Show("Lütfen incelemek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedProductId = Convert.ToInt32(row.Cells["ID"].Value);
            ProductDetailForm detailForm = new ProductDetailForm(selectedProductId);
            detailForm.ShowDialog();
            UpdateNotificationBadge();
            LoadProducts();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Sepet")) return;

            CartForm cartForm = new CartForm();
            cartForm.ShowDialog();
            UpdateNotificationBadge();
            LoadProducts();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            RedirectToLogin();
        }

        // Designer'da çift bağlanmış olaylar için boş yönlendiriciler (çift açılmayı önler)
        private void chkOnlyRare_CheckedChanged_1(object sender, EventArgs e) { }
        private void cmbCategory_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void btnSellerAction_Click_1(object sender, EventArgs e) { }
        private void btnCart_Click_1(object sender, EventArgs e) { }
        private void btnLogout_Click_1(object sender, EventArgs e) { }
        private void btnViewDetail_Click_1(object sender, EventArgs e) { }

        private void HomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (CurrentUser.UserId != 0 || string.Equals(CurrentUser.Role, "Guest", StringComparison.OrdinalIgnoreCase))
            {
                Application.Exit();
            }
        }

        private void btnMyActivity_Click(object sender, EventArgs e)
        {
            if (!RequireLogin("Sipariş ve teklif takibi")) return;

            MyActivityForm activityForm = new MyActivityForm();
            activityForm.ShowDialog();
            UpdateNotificationBadge();
            LoadProducts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            UpdateSellerButton();
            UpdateNotificationBadge();
            LoadProducts();
        }
    }
}