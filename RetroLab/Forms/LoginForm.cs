using System;
using System.Drawing;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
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
            Theme.Apply(this);
            StyleLoginScreen();
            btnGuestBrowse.Click += btnGuestBrowse_Click;
        }

        // Rapor Bölüm 3: bakır başlık şeridi, krem zemin, Enter ile giriş, doğru Tab sırası
        private void StyleLoginScreen()
        {
            pnlHeader.BackColor = Theme.Bakir;
            lblBrand.ForeColor = Color.White;
            lblBrand.Font = new Font("Georgia", 18f, FontStyle.Bold);
            lblSubBrand.ForeColor = Theme.Krem;

            groupBox1.Text = "Üye Girişi";
            groupBox2.Text = "Yeni Koleksiyoner Kaydı";

            this.AcceptButton = btnLogin;

            groupBox1.TabIndex = 0;
            groupBox2.TabIndex = 1;
            txtLoginEmail.TabIndex = 0;
            txtLoginPass.TabIndex = 1;
            btnLogin.TabIndex = 2;
            btnGuestBrowse.TabIndex = 3;
            txtRegName.TabIndex = 0;
            txtRegEmail.TabIndex = 1;
            txtRegPass.TabIndex = 2;
            txtRegPass2.TabIndex = 3;
            chkKvkk.TabIndex = 4;
            btnRegister.TabIndex = 5;
        }

        // RAPOR BÖLÜM 10: Şifrelerin özetlenerek (SHA-256) saklanması
        private static string ComputeSha256(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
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

        // GİRİŞ YAP BUTONU (SHA-256 + Eski Düz Metin Test Hesapları İle Geriye Dönük Uyumlu)
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtLoginEmail.Text.Trim();
            string pass = txtLoginPass.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("E-posta ve şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPass = ComputeSha256(pass);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "SELECT user_id, full_name, email, role, seller_status, password_hash, COALESCE(is_deleted, FALSE), COALESCE(is_banned, FALSE), COALESCE(is_suspended, FALSE) FROM users WHERE LOWER(email) = LOWER(@email)";
                    int userId = 0;
                    string fullName = "";
                    string userEmail = "";
                    string role = "";
                    string sellerStatus = "None";
                    string storedHash = "";
                    bool isDeleted = false;
                    bool isBanned = false;
                    bool isSuspended = false;
                    bool authenticated = false;
                    bool needsMigration = false;

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userId = reader.GetInt32(0);
                                fullName = reader.GetString(1);
                                userEmail = reader.GetString(2);
                                role = reader.IsDBNull(3) ? "User" : reader.GetString(3);
                                sellerStatus = reader.IsDBNull(4) ? "None" : reader.GetString(4);
                                storedHash = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                isDeleted = !reader.IsDBNull(6) && reader.GetBoolean(6);
                                isBanned = !reader.IsDBNull(7) && reader.GetBoolean(7);
                                isSuspended = !reader.IsDBNull(8) && reader.GetBoolean(8);

                                if (string.Equals(storedHash, hashedPass, StringComparison.OrdinalIgnoreCase))
                                {
                                    authenticated = true;
                                }
                                else if (storedHash == pass)
                                {
                                    authenticated = true;
                                    needsMigration = true;
                                }
                            }
                        }
                    }

                    if (!authenticated)
                    {
                        MessageBox.Show("Hatalı e-posta veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (isDeleted)
                    {
                        MessageBox.Show("Bu hesap kapatılmış/silinmiştir. Sisteme giriş yapılamaz.", "Hesap Kapalı", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    if (isBanned || isSuspended)
                    {
                        MessageBox.Show("Hesabınız yönetici tarafından askıya alınmıştır. Sisteme giriş yapamazsınız.", "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    if (role == "Banned")
                    {
                        MessageBox.Show("Hesabınız yönetici tarafından askıya alınmıştır. Sisteme giriş yapamazsınız.", "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    if (needsMigration)
                    {
                        using (var upCmd = new NpgsqlCommand("UPDATE users SET password_hash = @hash WHERE user_id = @uid", conn))
                        {
                            upCmd.Parameters.AddWithValue("@hash", hashedPass);
                            upCmd.Parameters.AddWithValue("@uid", userId);
                            upCmd.ExecuteNonQuery();
                        }
                    }

                    CurrentUser.UserId = userId;
                    CurrentUser.FullName = fullName;
                    CurrentUser.Email = userEmail;
                    CurrentUser.Role = role;
                    CurrentUser.SellerStatus = sellerStatus;

                    MessageBox.Show($"Hoş geldin, {CurrentUser.FullName}!", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (CurrentUser.Role == "SuperAdmin" ||
                        CurrentUser.Role == "CuratorAdmin" ||
                        CurrentUser.Role == "AuctionAdmin" ||
                        CurrentUser.Role == "AccountingAdmin" ||
                        CurrentUser.Role == "ModerationAdmin")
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email && email.Substring(email.IndexOf('@')).Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // KAYIT OL BUTONU (RAPOR EKRAN 1 & BÖLÜM 10: KVKK Onayı Zorunlu)
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtRegName.Text.Trim();
            string email = txtRegEmail.Text.Trim().ToLowerInvariant();
            string pass = txtRegPass.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Lütfen geçerli bir e-posta adresi girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass != txtRegPass2.Text.Trim())
            {
                MessageBox.Show("Şifreler birbiriyle eşleşmiyor!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!chkKvkk.Checked)
            {
                MessageBox.Show("Kayıt olabilmek için Kullanım Koşulları ve KVKK aydınlatma metnini onaylamalısınız!", "KVKK Onayı Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPass = ComputeSha256(pass);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "INSERT INTO users (full_name, email, password_hash, role, seller_status) VALUES (@name, @email, @pass, 'User', 'None')";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", hashedPass);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRegName.Clear();
                txtRegEmail.Clear();
                txtRegPass.Clear();
                txtRegPass2.Clear();
                chkKvkk.Checked = false;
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