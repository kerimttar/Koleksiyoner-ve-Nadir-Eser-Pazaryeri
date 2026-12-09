using System;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnGuestBrowse.Click += btnGuestBrowse_Click;
        }

        // ZİYARETÇİ MODU: Giriş yapmadan vitrini ve ürün detaylarını salt okunur gezme
        private void btnGuestBrowse_Click(object sender, EventArgs e)
        {
            CurrentUser.Clear();
            CurrentUser.UserId = 0;
            CurrentUser.FullName = "Ziyaretçi";
            CurrentUser.Role = "Guest";
            CurrentUser.SellerStatus = "None";

            HomeForm homeForm = new HomeForm();
            homeForm.Show();
            this.Hide();
        }

        // GİRİŞ YAP BUTONU
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtLoginEmail.Text.Trim();
            string pass = txtLoginPass.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("E-posta ve şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "SELECT user_id, full_name, email, role, seller_status FROM users WHERE email = @email AND password_hash = @pass";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", pass);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader.GetString(3);

                                if (role == "Banned")
                                {
                                    MessageBox.Show("Hesabınız yönetici tarafından askıya alınmıştır. Sisteme giriş yapamazsınız.", "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return;
                                }

                                CurrentUser.UserId = reader.GetInt32(0);
                                CurrentUser.FullName = reader.GetString(1);
                                CurrentUser.Email = reader.GetString(2);
                                CurrentUser.Role = role;
                                CurrentUser.SellerStatus = reader.GetString(4);

                                MessageBox.Show($"Hoş geldin, {CurrentUser.FullName}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "CuratorAdmin" || CurrentUser.Role == "AuctionAdmin")
                                {
                                    AdminPanelForm adminForm = new AdminPanelForm();
                                    adminForm.Show();
                                }
                                else
                                {
                                    HomeForm homeForm = new HomeForm();
                                    homeForm.Show();
                                }
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Hatalı e-posta veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // KAYIT OL BUTONU
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtRegName.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string pass = txtRegPass.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "INSERT INTO users (full_name, email, password_hash, role, seller_status) VALUES (@name, @email, @pass, 'User', 'None')";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", pass);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRegName.Clear();
                txtRegEmail.Clear();
                txtRegPass.Clear();
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "23505")
            {
                MessageBox.Show("Bu e-posta adresi zaten kayıtlı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}