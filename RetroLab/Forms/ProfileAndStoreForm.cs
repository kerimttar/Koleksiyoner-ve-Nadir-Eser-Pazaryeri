using System;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class ProfileAndStoreForm : Form
    {
        public ProfileAndStoreForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            this.Load += ProfileAndStoreForm_Load;
            btnUpdateIban.Click += btnUpdateIban_Click;
            btnSubmitApplication.Click += btnSubmitApplication_Click;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
        }

        private void ProfileAndStoreForm_Load(object sender, EventArgs e)
        {
            LoadProfileAndApplicationState();
        }

        private void LoadProfileAndApplicationState()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "SELECT full_name, email, role, COALESCE(iban, ''), COALESCE(iban_status, 'PENDING') FROM users WHERE user_id = @uid",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string fullName = dr.IsDBNull(0) ? "" : dr.GetString(0);
                            string email = dr.IsDBNull(1) ? "" : dr.GetString(1);
                            string role = dr.IsDBNull(2) ? "User" : dr.GetString(2);
                            string iban = dr.IsDBNull(3) ? "" : dr.GetString(3);
                            string st = dr.IsDBNull(4) ? "PENDING" : dr.GetString(4);

                            lblUserInfo.Text = $"Ad Soyad: {fullName} | E-posta: {email}\nAktif Rol: {role}";
                            txtIban.Text = iban;
                            txtAppIban.Text = iban;
                            lblIbanStatus.Text = $"IBAN Doğrulama Durumu: {(st == "VERIFIED" ? "Onaylı (Ödemeye Açık)" : st == "REJECTED" ? "Reddedildi" : "Beklemede (Admin Onayı Bekliyor)")}";
                        }
                    }
                }

                bool canApply = AccountAndStoreService.CanApplyForStore(CurrentUser.UserId, out string banner);
                lblAppBanner.Text = banner;
                btnSubmitApplication.Enabled = canApply;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil ve başvuru bilgileri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateIban_Click(object sender, EventArgs e)
        {
            if (AccountAndStoreService.UpdateSellerIban(CurrentUser.UserId, txtIban.Text, out string msg))
            {
                MessageBox.Show(msg, "IBAN Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProfileAndApplicationState();
            }
            else
            {
                MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSubmitApplication_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStoreName.Text) || string.IsNullOrWhiteSpace(txtTaxNo.Text))
            {
                MessageBox.Show("Mağaza adı ve TC/Vergi numarası zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AccountAndStoreService.SubmitStoreApplication(CurrentUser.UserId, txtStoreName.Text, txtTaxNo.Text, txtAppIban.Text, txtAppDesc.Text, out string msg))
            {
                MessageBox.Show(msg, "Başvuru Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProfileAndApplicationState();
            }
            else
            {
                MessageBox.Show(msg, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Hesabınızı kalıcı olarak silmek istediğinize emin misiniz?", "Hesap Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            if (AccountAndStoreService.TryDeleteAccount(CurrentUser.UserId, out string msg))
            {
                MessageBox.Show(msg, "Hesap Kapatıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CurrentUser.Clear();
                Application.Restart();
            }
            else
            {
                MessageBox.Show(msg, "Hesap Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    }
}