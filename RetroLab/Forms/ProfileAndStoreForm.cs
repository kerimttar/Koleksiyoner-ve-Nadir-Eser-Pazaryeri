using System;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class ProfileAndStoreForm : Form
    {
        private bool _isApprovedSeller = false;
        private bool _isPendingApplication = false;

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
                string role = "User";
                string sellerStatus = "None";
                string storeName = "";
                string iban = "";
                string ibanStatus = "PENDING";

                using (var conn = DbHelper.GetConnection())
                {
                    using (var cmd = new NpgsqlCommand(
                        @"SELECT full_name, email, COALESCE(role, 'User'), COALESCE(seller_status, 'None'), 
                                 COALESCE(store_name, ''), COALESCE(iban, ''), COALESCE(iban_status, 'PENDING') 
                          FROM users WHERE user_id = @uid",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string fullName = dr.IsDBNull(0) ? "" : dr.GetString(0);
                                string email = dr.IsDBNull(1) ? "" : dr.GetString(1);
                                role = dr.IsDBNull(2) ? "User" : dr.GetString(2);
                                sellerStatus = dr.IsDBNull(3) ? "None" : dr.GetString(3);
                                storeName = dr.IsDBNull(4) ? "" : dr.GetString(4);
                                iban = dr.IsDBNull(5) ? "" : dr.GetString(5);
                                ibanStatus = dr.IsDBNull(6) ? "PENDING" : dr.GetString(6);

                                CurrentUser.Role = role;
                                CurrentUser.SellerStatus = sellerStatus;

                                string storeLine = string.IsNullOrWhiteSpace(storeName) ? "" : $" | Mağaza: {storeName}";
                                lblUserInfo.Text = $"Ad Soyad: {fullName} | E-posta: {email}\nAktif Rol: {role} (Satıcı Durumu: {sellerStatus}){storeLine}";
                                txtIban.Text = iban;
                                txtAppIban.Text = iban;

                                string ibanStatusText = (ibanStatus == "VERIFIED" || ibanStatus == "APPROVED")
                                    ? "Onaylı (Ödemeye Açık)"
                                    : ibanStatus == "REJECTED"
                                        ? "Reddedildi"
                                        : "Beklemede (Admin Onayı Bekliyor)";
                                lblIbanStatus.Text = $"IBAN Doğrulama Durumu: {ibanStatusText}";
                            }
                        }
                    }

                    // Kullanıcının son başvuru bilgilerini kutulara doldur (varsa)
                    using (var appCmd = new NpgsqlCommand(
                        @"SELECT COALESCE(store_name, ''), COALESCE(tax_or_id_no, ''), COALESCE(iban, ''), COALESCE(description, ''), COALESCE(status, '')
                          FROM seller_applications 
                          WHERE user_id = @uid 
                          ORDER BY application_id DESC LIMIT 1",
                        conn))
                    {
                        appCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var appDr = appCmd.ExecuteReader())
                        {
                            if (appDr.Read())
                            {
                                txtStoreName.Text = appDr.GetString(0);
                                txtTaxNo.Text = appDr.GetString(1);
                                if (!string.IsNullOrWhiteSpace(appDr.GetString(2)))
                                    txtAppIban.Text = appDr.GetString(2);
                                txtAppDesc.Text = appDr.GetString(3);
                            }
                        }
                    }
                }

                _isApprovedSeller = string.Equals(sellerStatus, "Approved", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(role, "seller", StringComparison.OrdinalIgnoreCase);

                _isPendingApplication = string.Equals(sellerStatus, "Pending", StringComparison.OrdinalIgnoreCase);

                string banner = "";
                bool canApply = !_isApprovedSeller
                             && !_isPendingApplication
                             && AccountAndStoreService.CanApplyForStore(CurrentUser.UserId, out banner);

                if (_isApprovedSeller)
                {
                    if (!string.IsNullOrWhiteSpace(storeName))
                        txtStoreName.Text = storeName;

                    lblAppBanner.Text = "Mağazanız onaylıdır. Yeni mağaza başvurusu kapalıdır; yalnızca yukarıdan IBAN bilginizi güncelleyebilirsiniz.";
                    SetApplicationFormEditable(false);
                }
                else if (_isPendingApplication)
                {
                    lblAppBanner.Text = "Satıcı başvurunuz şu anda admin incelemesindedir. Sonuçlanana kadar yeni başvuru gönderemezsiniz.";
                    SetApplicationFormEditable(false);
                }
                else if (!canApply)
                {
                    lblAppBanner.Text = banner;
                    SetApplicationFormEditable(false);
                }
                else
                {
                    lblAppBanner.Text = "Henüz onaylı bir mağazanız yok. Aşağıdaki formu doldurarak satıcı başvurusu yapabilirsiniz.";
                    SetApplicationFormEditable(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil ve başvuru bilgileri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetApplicationFormEditable(bool editable)
        {
            txtStoreName.ReadOnly = !editable;
            txtTaxNo.ReadOnly = !editable;
            txtAppIban.ReadOnly = !editable;
            txtAppDesc.ReadOnly = !editable;

            btnSubmitApplication.Enabled = editable;
            btnSubmitApplication.Visible = editable;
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
            if (_isApprovedSeller)
            {
                MessageBox.Show("Zaten onaylı bir mağazanız var. Tekrar başvuru yapamazsınız, yalnızca IBAN güncelleyebilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProfileAndApplicationState();
                return;
            }

            if (_isPendingApplication)
            {
                MessageBox.Show("İncelenmekte olan bir satıcı başvurunuz zaten bulunuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProfileAndApplicationState();
                return;
            }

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