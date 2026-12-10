using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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
            btnCancelAuction.Click += btnCancelAuction_Click;
            btnAddAdmin.Click += btnAddAdmin_Click;
            btnChangeRole.Click += btnChangeRole_Click;
            btnRevokeAdmin.Click += btnRevokeAdmin_Click;
            btnRevokeCertificate.Click += btnRevokeCertificate_Click;
        }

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

        private void AdminPanelForm_Load(object sender, EventArgs e)
        {
            lblAdmin.Text = $"Yönetici: {CurrentUser.FullName} ({GetRoleDisplayName(CurrentUser.Role)})";

            cmbAdminRole.Items.Clear();
            cmbAdminRole.Items.Add("Standart Üye (User)");
            cmbAdminRole.Items.Add("Müzayede & Ekspertiz Admini (AuctionAdmin)");
            cmbAdminRole.Items.Add("Muhasebe Admini (AccountingAdmin)");
            cmbAdminRole.Items.Add("Moderasyon / Destek Admini (ModerationAdmin)");
            cmbAdminRole.Items.Add("Ana Admin (SuperAdmin)");
            cmbAdminRole.SelectedIndex = 1;

            ApplyRoleTabs();
            RefreshAll();
        }

        private string GetRoleDisplayName(string role)
        {
            switch (role)
            {
                case "SuperAdmin": return "Ana Admin";
                case "AuctionAdmin": return "Müzayede Admini";
                case "CuratorAdmin": return "Nadir Eser Eksperi";
                case "AccountingAdmin": return "Muhasebe Admini";
                case "ModerationAdmin": return "Moderasyon Admini";
                default: return role;
            }
        }

        // RAPOR BÖLÜM 2 & 5: 4 ADMIN ALT ROLÜNE GÖRE SEKME VE YETKİ MATRİSİ
        private void ApplyRoleTabs()
        {
            string role = CurrentUser.Role;

            TabControl tc = (TabControl)tabAuctions.Parent;
            TabPage tabSellers = tc.TabPages[0];
            TabPage tabRare = tc.TabPages[1];

            if (role == "CuratorAdmin")
            {
                tc.TabPages.Remove(tabSellers);
                tc.TabPages.Remove(tabAuctions);
                tc.TabPages.Remove(tabAdmins);
                tc.TabPages.Remove(tabAuditLogs);
            }
            else if (role == "AuctionAdmin")
            {
                // Rapor Matrisi: Müzayede Admini -> Nadir Eser Denetimi (19) + Müzayede Yönetimi (26)
                tc.TabPages.Remove(tabSellers);
                tc.TabPages.Remove(tabAdmins);
                tc.TabPages.Remove(tabAuditLogs);
            }
            else if (role == "AccountingAdmin")
            {
                // Rapor Matrisi: Muhasebe Admini -> IBAN/Mağaza inceleme (18 - salt okunur) + Kayıt/Raporlar (22)
                tc.TabPages.Remove(tabRare);
                tc.TabPages.Remove(tabAuctions);
                tc.TabPages.Remove(tabAdmins);

                btnApproveSeller.Enabled = false;
                btnRejectSeller.Enabled = false;
            }
            else if (role == "ModerationAdmin")
            {
                // Rapor Matrisi: Moderasyon Admini -> Başvuru/Kullanıcı Yönetimi (18) + Moderasyon
                tc.TabPages.Remove(tabRare);
                tc.TabPages.Remove(tabAuctions);
                tc.TabPages.Remove(tabAuditLogs);

                // Alt admin atama yetkisi yalnızca Ana Admin'dedir (Rapor Madde 18)
                btnAddAdmin.Enabled = false;
                btnChangeRole.Enabled = false;
            }
        }

        private void RefreshAll()
        {
            LoadSellerApplications();
            LoadRareRequests();
            LoadActiveAuctions();
            if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "ModerationAdmin")
            {
                LoadAllUsers();
            }
            if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "AccountingAdmin")
            {
                LoadAuditLogs();
            }
        }

        // RAPOR MADDE 22: DENETİM KAYDI (AUDIT LOG) YAZICI
        private void WriteAuditLog(string actionType, string targetInfo)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO audit_logs (admin_id, admin_name, admin_role, action_type, target_info) VALUES (@aid, @aname, @arole, @act, @target)", conn))
                {
                    cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@aname", CurrentUser.FullName);
                    cmd.Parameters.AddWithValue("@arole", CurrentUser.Role);
                    cmd.Parameters.AddWithValue("@act", actionType);
                    cmd.Parameters.AddWithValue("@target", targetInfo);
                    cmd.ExecuteNonQuery();
                }

                if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "AccountingAdmin")
                {
                    LoadAuditLogs();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Audit log yazma hatası: " + ex.Message);
            }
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
                       CASE WHEN p.rare_approved = TRUE THEN 'Onaylı (Sertifikalı)' ELSE 'Onay Bekliyor' END AS ""Durum"",
                       COALESCE(p.certificate_code, '-') AS ""Sertifika Kodu"",
                       p.price AS ""Fiyat (₺)"",
                       p.origin_country AS ""Menşei"",
                       p.estimated_value AS ""Tahmini Değer (₺)""
                FROM products p
                JOIN users u ON p.seller_id = u.user_id
                WHERE p.is_rare_request = TRUE OR p.rare_approved = TRUE
                ORDER BY p.rare_approved ASC, p.product_id DESC";
            FillGrid(dgvRare, sql);
        }

        private void LoadActiveAuctions()
        {
            string sql = @"
                SELECT p.product_id AS ""ID"",
                       p.title AS ""Ürün Adı"",
                       u.store_name AS ""Satıcı Mağaza"",
                       p.price AS ""Başlangıç (₺)"",
                       COALESCE(p.current_bid, 0) AS ""Güncel Pey (₺)"",
                       COALESCE(b.full_name, 'Henüz Pey Yok') AS ""Lider Teklif Sahibi"",
                       p.auction_end_time AS ""Bitiş Zamanı"",
                       CASE WHEN p.auction_end_time <= CURRENT_TIMESTAMP THEN 'Süresi Doldu' ELSE 'Aktif' END AS ""Durum""
                FROM products p
                JOIN users u ON p.seller_id = u.user_id
                LEFT JOIN users b ON p.highest_bidder_id = b.user_id
                WHERE p.sale_type = 'auction' AND p.stock > 0
                ORDER BY p.auction_end_time ASC";
            FillGrid(dgvAuctions, sql);
        }

        private void LoadAllUsers()
        {
            string sql = @"
                SELECT user_id AS ""ID"",
                       full_name AS ""Ad Soyad"",
                       email AS ""E-posta"",
                       role AS ""Sistem Rolü"",
                       CASE role
                            WHEN 'SuperAdmin' THEN 'Ana Admin (Tüm Yetkiler)'
                            WHEN 'AuctionAdmin' THEN 'Müzayede & Ekspertiz Admini'
                            WHEN 'CuratorAdmin' THEN 'Nadir Eser Eksperi'
                            WHEN 'AccountingAdmin' THEN 'Muhasebe Admini'
                            WHEN 'ModerationAdmin' THEN 'Moderasyon / Destek Admini'
                            WHEN 'Banned' THEN 'ASKIYA ALINDI (Giriş Engelli)'
                            ELSE 'Standart Üye' END AS ""Hesap Durumu / Yetki"",
                       seller_status AS ""Satıcı Durumu""
                FROM users
                ORDER BY 
                    CASE role 
                        WHEN 'SuperAdmin' THEN 1 
                        WHEN 'AuctionAdmin' THEN 2 
                        WHEN 'AccountingAdmin' THEN 3 
                        WHEN 'ModerationAdmin' THEN 4
                        WHEN 'CuratorAdmin' THEN 5
                        WHEN 'User' THEN 6 
                        ELSE 7 END, user_id";
            FillGrid(dgvAdmins, sql);
        }

        private void LoadAuditLogs()
        {
            string sql = @"
                SELECT log_id AS ""Kayıt No"",
                       admin_name AS ""Yönetici"",
                       admin_role AS ""Alt Rol"",
                       action_type AS ""İşlem Türü"",
                       target_info AS ""Hedef / Detay"",
                       created_at AS ""Tarih / Saat""
                FROM audit_logs
                ORDER BY log_id DESC";
            FillGrid(dgvAuditLogs, sql);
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

        private void btnApproveSeller_Click(object sender, EventArgs e) => SetSellerStatus("Approved", "onaylandı");
        private void btnRejectSeller_Click(object sender, EventArgs e) => SetSellerStatus("Rejected", "reddedildi");

        private void SetSellerStatus(string newStatus, string resultText)
        {
            int? id = GetSelectedId(dgvSellers);
            if (id == null) return;

            string storeName = dgvSellers.SelectedRows[0].Cells["Mağaza Adı"].Value?.ToString() ?? $"ID:{id.Value}";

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

                WriteAuditLog($"Satıcı Başvurusu ({resultText})", $"Kullanıcı ID: {id.Value} - Mağaza: {storeName}");
                MessageBox.Show("Satıcı başvurusu " + resultText + ".", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSellerApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- NADİR ESER ONAYLARI (4 KRİTER & SERTİFİKA İPTALİ) ----------

        private void btnApproveRare_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvRare);
            if (id == null) return;

            string status = dgvRare.SelectedRows[0].Cells["Durum"].Value?.ToString();
            if (status == "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Bu ürün zaten onaylanmış ve sertifikalandırılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!chkCritOrigin.Checked || !chkCritExpert.Checked || !chkCritValue.Checked || !chkCritImages.Checked)
            {
                MessageBox.Show(
                    "Rapor Madde 19 kuralı gereği nadir eser sertifikası verebilmek için 4 kriterin tamamını işaretlemelisiniz:\n" +
                    "1. Menşe Doğrulaması\n2. Ekspertiz Raporu\n3. Değer Tespiti\n4. Yeterli Görsel",
                    "Ekspertiz Kriterleri Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = dgvRare.SelectedRows[0].Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id.Value}";
            string code = txtCertificate.Text.Trim();
            if (code.Length == 0)
            {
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
                chkCritOrigin.Checked = false;
                chkCritExpert.Checked = false;
                chkCritValue.Checked = false;
                chkCritImages.Checked = false;

                WriteAuditLog("Nadir Eser Sertifika Onayı", $"{title} (ID:{id.Value}) -> {code}");
                MessageBox.Show("Ürün nadir eser olarak onaylandı.\nSertifika kodu: " + code, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Onay hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejectRare_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvRare);
            if (id == null) return;

            string status = dgvRare.SelectedRows[0].Cells["Durum"].Value?.ToString();
            if (status == "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Onaylı bir eseri reddetmek yerine 'Onaylı Sertifikayı İptal Et' butonunu kullanın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = dgvRare.SelectedRows[0].Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id.Value}";

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET is_rare_request = FALSE WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Nadir Eser Başvurusu Reddi", $"{title} (ID:{id.Value})");
                MessageBox.Show("Nadir eser talebi reddedildi. Ürün standart ürün olarak satışta kalır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRevokeCertificate_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvRare);
            if (id == null) return;

            string status = dgvRare.SelectedRows[0].Cells["Durum"].Value?.ToString();
            if (status != "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Yalnızca onaylanmış ve sertifikalı ürünlerin sertifikası iptal edilebilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = dgvRare.SelectedRows[0].Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id.Value}";
            string certCode = dgvRare.SelectedRows[0].Cells["Sertifika Kodu"].Value?.ToString() ?? "";

            var onay = MessageBox.Show(
                $"'{title}' eserinin '{certCode}' numaralı sertifikasını iptal edip ilanı yayından kaldırmak istediğinize emin misiniz?",
                "Sertifika İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET rare_approved = FALSE, is_rare_request = FALSE, certificate_code = NULL, stock = 0 WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Nadir Eser Sertifika İptali", $"{title} (ID:{id.Value}) - İptal Edilen Kod: {certCode}");
                MessageBox.Show("Sertifika iptal edildi ve ilan yayından kaldırıldı.", "Sertifika İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sertifika iptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- MÜZAYEDE YÖNETİMİ ----------

        private void btnCancelAuction_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvAuctions);
            if (id == null) return;

            string title = dgvAuctions.SelectedRows[0].Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{id.Value}";

            var onay = MessageBox.Show(
                "Seçili müzayedeyi iptal edip yayından kaldırmak istediğinize emin misiniz?",
                "Müzayede İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET stock = 0, auction_end_time = CURRENT_TIMESTAMP WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Müzayede İptali", $"{title} (Ürün ID:{id.Value})");
                MessageBox.Show("Müzayede iptal edildi ve vitrinden kaldırıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müzayede iptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- KULLANICI & YETKİLİ YÖNETİMİ ----------

        private string GetSelectedRoleCode()
        {
            switch (cmbAdminRole.SelectedIndex)
            {
                case 0: return "User";
                case 1: return "AuctionAdmin";
                case 2: return "AccountingAdmin";
                case 3: return "ModerationAdmin";
                default: return "SuperAdmin";
            }
        }

        private void btnAddAdmin_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Alt admin atama yetkisi yalnızca Ana Admin'e aittir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = txtAdminEmail.Text.Trim();
            string name = txtAdminName.Text.Trim();
            string pass = txtAdminPass.Text.Trim();
            string roleCode = GetSelectedRoleCode();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Lütfen en azından E-posta adresini girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    using (var checkCmd = new NpgsqlCommand("SELECT user_id FROM users WHERE email = @mail", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@mail", email);
                        object existingId = checkCmd.ExecuteScalar();

                        if (existingId != null)
                        {
                            using (var upCmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn))
                            {
                                upCmd.Parameters.AddWithValue("@role", roleCode);
                                upCmd.Parameters.AddWithValue("@id", Convert.ToInt32(existingId));
                                upCmd.ExecuteNonQuery();
                            }
                            WriteAuditLog("Kullanıcı Rol Ataması", $"{email} -> {roleCode}");
                            MessageBox.Show($"Mevcut kullanıcının rolü '{roleCode}' olarak güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass))
                            {
                                MessageBox.Show("Yeni hesap oluşturmak için Ad Soyad ve Şifre alanlarını da doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            string hashedPass = ComputeSha256(pass);

                            using (var insCmd = new NpgsqlCommand(
                                "INSERT INTO users (full_name, email, password_hash, role, seller_status) VALUES (@name, @mail, @pass, @role, 'None')", conn))
                            {
                                insCmd.Parameters.AddWithValue("@name", name);
                                insCmd.Parameters.AddWithValue("@mail", email);
                                insCmd.Parameters.AddWithValue("@pass", hashedPass);
                                insCmd.Parameters.AddWithValue("@role", roleCode);
                                insCmd.ExecuteNonQuery();
                            }
                            WriteAuditLog("Yeni Yetkili/Hesap Oluşturma", $"{name} ({email}) -> {roleCode}");
                            MessageBox.Show($"Yeni hesap oluşturuldu! ({roleCode})", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                txtAdminName.Clear();
                txtAdminEmail.Clear();
                txtAdminPass.Clear();
                LoadAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı/Yetkili ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Rol değiştirme yetkisi yalnızca Ana Admin'e aittir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? id = GetSelectedId(dgvAdmins);
            if (id == null) return;

            if (id.Value == CurrentUser.UserId)
            {
                MessageBox.Show("Kendi yöneticilik rolünüzü değiştiremezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetMail = dgvAdmins.SelectedRows[0].Cells["E-posta"].Value?.ToString() ?? $"ID:{id.Value}";
            string newRole = GetSelectedRoleCode();

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@role", newRole);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Rol Değişikliği", $"{targetMail} -> {newRole}");
                MessageBox.Show($"Seçili kullanıcının rolü '{newRole}' olarak güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rol güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRevokeAdmin_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId(dgvAdmins);
            if (id == null) return;

            if (id.Value == CurrentUser.UserId)
            {
                MessageBox.Show("Kendi hesabınızı askıya alamaz veya yetkinizi alamazsınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentRole = dgvAdmins.SelectedRows[0].Cells["Sistem Rolü"].Value.ToString();
            string targetMail = dgvAdmins.SelectedRows[0].Cells["E-posta"].Value?.ToString() ?? $"ID:{id.Value}";

            if (currentRole == "Banned")
            {
                MessageBox.Show("Bu hesap zaten askıya alınmış durumda. Tekrar aktif etmek için 'Standart Üye (User)' seçip rol güncelleyin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool isAdmin = (currentRole == "SuperAdmin" || currentRole == "CuratorAdmin" || currentRole == "AuctionAdmin" || currentRole == "AccountingAdmin" || currentRole == "ModerationAdmin");

            if (isAdmin && CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Yönetici yetkisini geri alma işlemi yalnızca Ana Admin tarafından yapılabilir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetRole = isAdmin ? "User" : "Banned";
            string msg = isAdmin
                ? "Seçili kişinin yönetici yetkisini alıp standart üyeye düşürmek istiyor musunuz?"
                : "Seçili standart üyenin hesabını askıya almak (girişini engellemek) istediğinize emin misiniz?";

            if (MessageBox.Show(msg, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@role", targetRole);
                    cmd.Parameters.AddWithValue("@id", id.Value);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog(isAdmin ? "Yönetici Yetkisi Alma" : "Kullanıcı Hesabı Askıya Alma", $"{targetMail} ({currentRole} -> {targetRole})");
                MessageBox.Show(isAdmin ? "Yönetici yetkisi geri alındı." : "Kullanıcı hesabı askıya alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- GENEL ----------

        private void btnRefresh_Click(object sender, EventArgs e) => RefreshAll();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.Clear();

            var login = Application.OpenForms.OfType<LoginForm>().FirstOrDefault();
            if (login != null) login.Show();
            else new LoginForm().Show();

            this.Close();
        }

        private void AdminPanelForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (CurrentUser.UserId != 0)
            {
                Application.Exit();
            }
        }
    }
}