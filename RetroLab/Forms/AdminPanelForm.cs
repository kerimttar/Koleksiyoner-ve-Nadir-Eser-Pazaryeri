using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
        private bool _isLoadingGrid = false;

        // Ekran 26: Müzayede Teklif & Güvenlik Müdahale Kontrolleri
        private DataGridView _dgvAuctionBids;
        private Button _btnCancelBid;
        private Button _btnBanBidder;

        // D.1: Müzayede Teminatı Dört Göz Kontrolü (Karar -> Muhasebe İcra)
        private Button _btnDecideDeposit;
        private Button _btnExecuteDeposit;

        // D.2: Alıcı Uyarı & Teklif / Hemen Al Kısıtlama Butonu (Ekran 18)
        private Button _btnRestrictBuyer;

        // D.4: Anlaşmazlık Kısmi Paylaşım & Müzayede Admini Görüşü (Ekran 20)
        private Button _btnPartialSplit;
        private Button _btnAuctionAdminOpinion;

        // D.4: Şikayet Kuyruğu & Moderasyon Aksiyonları (Ekran 21 - reports tablosu)
        private DataGridView _dgvReports;
        private Button _btnDeleteReportedMessage;
        private Button _btnRemoveReportedListing;

        private Label _lblDepositHint;
        private Label _lblReportNote;

        public AdminPanelForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            InitializeAuctionInterventionControls();
            InitializeBuyerRestrictionControls();
            InitializeDisputeSplitAndOpinionControls();
            InitializeReportsQueueControls();
            InitializeResponsiveLayout();

            btnCancelAuction.Click += btnCancelAuction_Click;
            btnAddAdmin.Click += btnAddAdmin_Click;
            btnChangeRole.Click += btnChangeRole_Click;
            btnRevokeAdmin.Click += btnRevokeAdmin_Click;
            btnRevokeCertificate.Click += btnRevokeCertificate_Click;

            btnDecideDispute.Click += btnDecideDispute_Click;
            btnExecuteDispute.Click += btnExecuteDispute_Click;
            btnVerifyIban.Click += btnVerifyIban_Click;
            btnToggleSuspend.Click += btnToggleSuspend_Click;
            btnRevokeSeller.Click += btnRevokeSeller_Click;
            btnGrantReapply.Click += btnGrantReapply_Click;
            btnSaveParam.Click += btnSaveParam_Click;
        }

        private void InitializeBuyerRestrictionControls()
        {
            if (tabComplaintsUsers == null) return;

            _btnRestrictBuyer = new Button
            {
                Text = "Alıcı Uyarı / Teklif && Hemen Al Kısıtla",
                Width = 245,
                Height = 32,
                Location = new Point(Math.Max(12, btnGrantReapply.Right + 10), btnGrantReapply.Top)
            };
            _btnRestrictBuyer.Click += btnRestrictBuyer_Click;
            tabComplaintsUsers.Controls.Add(_btnRestrictBuyer);
        }

        private void InitializeDisputeSplitAndOpinionControls()
        {
            if (tabDisputesFourEyes == null) return;

            int yPos = Math.Max(12, btnExecuteDispute.Bottom + 8);
            int xStart = btnDecideDispute.Left;

            _btnPartialSplit = new Button
            {
                Text = "Kısmi Paylaşım Kararı (₺)",
                Location = new Point(xStart, yPos),
                Width = 205,
                Height = 32
            };
            _btnPartialSplit.Click += btnPartialSplit_Click;

            _btnAuctionAdminOpinion = new Button
            {
                Text = "Müzayede Admini Görüşü Ekle",
                Location = new Point(xStart + 215, yPos),
                Width = 225,
                Height = 32
            };
            _btnAuctionAdminOpinion.Click += btnAuctionAdminOpinion_Click;

            tabDisputesFourEyes.Controls.Add(_btnPartialSplit);
            tabDisputesFourEyes.Controls.Add(_btnAuctionAdminOpinion);
        }

        private void InitializeReportsQueueControls()
        {
            if (tabComplaintsUsers == null || dgvFlaggedUsers == null) return;

            int topY = dgvFlaggedUsers.Bottom + 8;
            int availHeight = Math.Max(130, tabComplaintsUsers.ClientSize.Height - topY - 12);

            _dgvReports = new DataGridView
            {
                Location = new Point(dgvFlaggedUsers.Left, topY),
                Width = Math.Max(480, dgvFlaggedUsers.Width - 235),
                Height = availHeight,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            int btnLeft = _dgvReports.Right + 10;
            int btnWidth = Math.Max(195, tabComplaintsUsers.ClientSize.Width - btnLeft - 12);

            _btnDeleteReportedMessage = new Button
            {
                Text = "Uygunsuz Yorum/Mesajı Sil",
                Location = new Point(btnLeft, topY),
                Width = btnWidth,
                Height = 34
            };
            _btnDeleteReportedMessage.Click += btnDeleteReportedMessage_Click;

            _btnRemoveReportedListing = new Button
            {
                Text = "İlanı Yayından Kaldır",
                Location = new Point(btnLeft, topY + 42),
                Width = btnWidth,
                Height = 34
            };
            _btnRemoveReportedListing.Click += btnRemoveReportedListing_Click;

            Label lblNote = new Label
            {
                Text = "Not: Teklif almış müzayede ilanı buradan tek başına kaldırılmaz; Müzayede sekmesine yönlendirilir.",
                Location = new Point(btnLeft, topY + 84),
                Width = btnWidth,
                Height = 52
            };

            tabComplaintsUsers.Controls.Add(_dgvReports);
            tabComplaintsUsers.Controls.Add(_btnDeleteReportedMessage);
            tabComplaintsUsers.Controls.Add(_btnRemoveReportedListing);
            tabComplaintsUsers.Controls.Add(lblNote);
            _lblReportNote = lblNote;
        }

        private void InitializeAuctionInterventionControls()
        {
            if (tabAuctions == null) return;

            int topY = dgvAuctions.Bottom + 8;
            int availHeight = Math.Max(150, tabAuctions.ClientSize.Height - topY - 12);

            _dgvAuctionBids = new DataGridView
            {
                Location = new Point(dgvAuctions.Left, topY),
                Width = Math.Max(480, dgvAuctions.Width - 235),
                Height = availHeight,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            int btnLeft = _dgvAuctionBids.Right + 10;
            int btnWidth = Math.Max(185, tabAuctions.ClientSize.Width - btnLeft - 12);

            _btnCancelBid = new Button
            {
                Text = "Hatalı/Şüpheli Teklifi İptal Et",
                Location = new Point(btnLeft, topY),
                Width = btnWidth,
                Height = 32
            };
            _btnCancelBid.Click += btnCancelBid_Click;

            _btnBanBidder = new Button
            {
                Text = "Kullanıcıyı Müzayededen Men Et",
                Location = new Point(btnLeft, topY + 38),
                Width = btnWidth,
                Height = 32
            };
            _btnBanBidder.Click += btnBanBidderFromAuction_Click;

            _btnDecideDeposit = new Button
            {
                Text = "Teminat Kesinti/İade Kararı Ver",
                Location = new Point(btnLeft, topY + 76),
                Width = btnWidth,
                Height = 32
            };
            _btnDecideDeposit.Click += btnDecideDeposit_Click;

            _btnExecuteDeposit = new Button
            {
                Text = "Teminat Kararını Uygula (4-Göz)",
                Location = new Point(btnLeft, topY + 114),
                Width = btnWidth,
                Height = 32
            };
            _btnExecuteDeposit.Click += btnExecuteDeposit_Click;

            Label lblHint = new Label
            {
                Text = "Dört Göz Kuralı: Karar ve uygulama farklı hesaplarca yapılır.",
                Location = new Point(btnLeft, topY + 150),
                Width = btnWidth,
                Height = 36
            };

            tabAuctions.Controls.Add(_dgvAuctionBids);
            tabAuctions.Controls.Add(_btnCancelBid);
            tabAuctions.Controls.Add(_btnBanBidder);
            tabAuctions.Controls.Add(_btnDecideDeposit);
            tabAuctions.Controls.Add(_btnExecuteDeposit);
            tabAuctions.Controls.Add(lblHint);
            _lblDepositHint = lblHint;

            dgvAuctions.SelectionChanged += (s, e) =>
            {
                if (_isLoadingGrid) return;
                var row = GetSelectedRowSilent(dgvAuctions);
                if (row != null && row.Cells["ID"].Value != null && row.Cells["ID"].Value != DBNull.Value)
                {
                    LoadBidsForSelectedAuction(Convert.ToInt32(row.Cells["ID"].Value));
                }
                else if (_dgvAuctionBids != null)
                {
                    _dgvAuctionBids.DataSource = null;
                }
            };
        }

        // ---------- YERLEŞİM: kontroller üst üste binmesin diye sekme boyutuna göre hesaplanır ----------

        private const int Gap = 8;

        private void InitializeResponsiveLayout()
        {
            // "&" tek başına kısayol işareti sayılıp görünmüyordu.
            btnCancelAuction.Text = "Müzayedeyi İptal Et && Teminat İade";

            tabAuctions.Layout += (s, e) => LayoutAuctionTab();
            tabDisputesFourEyes.Layout += (s, e) => LayoutDisputeTab();
            tabComplaintsUsers.Layout += (s, e) => LayoutComplaintsTab();

            LayoutAuctionTab();
            LayoutDisputeTab();
            LayoutComplaintsTab();
        }

        private static Size FitSize(Control c)
        {
            Size text = TextRenderer.MeasureText(c.Text, c.Font);
            if (c is Button) return new Size(text.Width + 28, Math.Max(34, text.Height + 16));
            if (c is Label) return text;
            return c.Size;
        }

        // Kontrolleri soldan sağa dizer, sığmayanı alt satıra atar. Toplam yüksekliği döndürür.
        private static int FlowRows(Control[] items, int left, int top, int width, bool apply)
        {
            int x = left, y = top, rowHeight = 0;
            foreach (Control c in items)
            {
                Size size = FitSize(c);
                if (x > left && x + size.Width > left + width)
                {
                    x = left;
                    y += rowHeight + Gap;
                    rowHeight = 0;
                }
                if (apply) c.SetBounds(x, y + (c is Button ? 0 : 8), size.Width, size.Height);
                x += size.Width + Gap;
                rowHeight = Math.Max(rowHeight, size.Height);
            }
            return y + rowHeight - top;
        }

        // Butonları alt alta dizer; altına açıklama etiketini koyar.
        private static void StackColumn(Button[] buttons, Label note, int left, int top, int width)
        {
            int y = top;
            foreach (Button b in buttons)
            {
                int h = FitSize(b).Height;
                b.SetBounds(left, y, width, h);
                y += h + 6;
            }
            note.SetBounds(left, y, width, TextRenderer.MeasureText(note.Text, note.Font,
                new Size(width, 0), TextFormatFlags.WordBreak).Height + 4);
        }

        private static int ColumnWidth(Button[] buttons)
        {
            return buttons.Max(b => FitSize(b).Width);
        }

        private static int ColumnHeight(Button[] buttons, Label note, int width)
        {
            int noteHeight = TextRenderer.MeasureText(note.Text, note.Font,
                new Size(width, 0), TextFormatFlags.WordBreak).Height + 4;
            return buttons.Sum(b => FitSize(b).Height + 6) + noteHeight;
        }

        private void LayoutAuctionTab()
        {
            if (_dgvAuctionBids == null || _lblDepositHint == null) return;

            var buttons = new[] { btnCancelAuction, _btnCancelBid, _btnBanBidder, _btnDecideDeposit, _btnExecuteDeposit };
            int w = tabAuctions.ClientSize.Width, h = tabAuctions.ClientSize.Height;
            int colWidth = ColumnWidth(buttons);
            int bottom = ColumnHeight(buttons, _lblDepositHint, colWidth);
            int topHeight = Math.Max(120, h - bottom - 3 * Gap);
            int lowerTop = 2 * Gap + topHeight;
            int bidsWidth = Math.Max(200, w - colWidth - 3 * Gap);

            tabAuctions.AutoScrollMinSize = new Size(0, lowerTop + bottom + Gap);
            Point o = tabAuctions.AutoScrollPosition;
            dgvAuctions.SetBounds(Gap + o.X, Gap + o.Y, w - 2 * Gap, topHeight);
            _dgvAuctionBids.SetBounds(Gap + o.X, lowerTop + o.Y, bidsWidth, bottom);
            StackColumn(buttons, _lblDepositHint, 2 * Gap + bidsWidth + o.X, lowerTop + o.Y, colWidth);
        }

        private void LayoutDisputeTab()
        {
            if (_btnPartialSplit == null || _btnAuctionAdminOpinion == null) return;

            var items = new Control[] { lblRefundPct, numBuyerRefundPct, btnDecideDispute, btnExecuteDispute, _btnPartialSplit, _btnAuctionAdminOpinion };
            int w = tabDisputesFourEyes.ClientSize.Width, h = tabDisputesFourEyes.ClientSize.Height;
            int rows = FlowRows(items, Gap, 0, w - 2 * Gap, false);
            int gridHeight = Math.Max(140, h - rows - 3 * Gap);

            tabDisputesFourEyes.AutoScrollMinSize = new Size(0, gridHeight + rows + 3 * Gap);
            Point o = tabDisputesFourEyes.AutoScrollPosition;
            dgvAdminDisputes.SetBounds(Gap + o.X, Gap + o.Y, w - 2 * Gap, gridHeight);
            FlowRows(items, Gap + o.X, 2 * Gap + gridHeight + o.Y, w - 2 * Gap, true);
        }

        private void LayoutComplaintsTab()
        {
            if (_dgvReports == null || _lblReportNote == null || _btnRestrictBuyer == null) return;

            var actions = new Control[] { btnVerifyIban, btnToggleSuspend, btnRevokeSeller, btnGrantReapply, _btnRestrictBuyer };
            var reportButtons = new[] { _btnDeleteReportedMessage, _btnRemoveReportedListing };
            int w = tabComplaintsUsers.ClientSize.Width, h = tabComplaintsUsers.ClientSize.Height;
            int rows = FlowRows(actions, Gap, 0, w - 2 * Gap, false);
            int colWidth = ColumnWidth(reportButtons);
            int bottom = Math.Max(140, ColumnHeight(reportButtons, _lblReportNote, colWidth));
            int usersHeight = Math.Max(120, h - rows - bottom - 4 * Gap);
            int actionsTop = 2 * Gap + usersHeight;
            int lowerTop = actionsTop + rows + Gap;
            int reportsWidth = Math.Max(200, w - colWidth - 3 * Gap);

            tabComplaintsUsers.AutoScrollMinSize = new Size(0, lowerTop + bottom + Gap);
            Point o = tabComplaintsUsers.AutoScrollPosition;
            dgvFlaggedUsers.SetBounds(Gap + o.X, Gap + o.Y, w - 2 * Gap, usersHeight);
            FlowRows(actions, Gap + o.X, actionsTop + o.Y, w - 2 * Gap, true);
            _dgvReports.SetBounds(Gap + o.X, lowerTop + o.Y, reportsWidth, bottom);
            StackColumn(reportButtons, _lblReportNote, 2 * Gap + reportsWidth + o.X, lowerTop + o.Y, colWidth);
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
            AuctionLifecycleService.ProcessAllAuctions();
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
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

        private void ApplyRoleTabs()
        {
            string role = CurrentUser.Role;

            if (role == "CuratorAdmin")
            {
                tabMain.TabPages.Remove(tabSellers);
                tabMain.TabPages.Remove(tabAuctions);
                tabMain.TabPages.Remove(tabDisputesFourEyes);
                tabMain.TabPages.Remove(tabComplaintsUsers);
                tabMain.TabPages.Remove(tabAdmins);
                tabMain.TabPages.Remove(tabSystemParams);
                tabMain.TabPages.Remove(tabAuditLogs);
            }
            else if (role == "AuctionAdmin")
            {
                tabMain.TabPages.Remove(tabSellers);
                tabMain.TabPages.Remove(tabDisputesFourEyes);
                tabMain.TabPages.Remove(tabComplaintsUsers);
                tabMain.TabPages.Remove(tabAdmins);
                tabMain.TabPages.Remove(tabSystemParams);
                tabMain.TabPages.Remove(tabAuditLogs);
            }
            else if (role == "AccountingAdmin")
            {
                tabMain.TabPages.Remove(tabRare);
                tabMain.TabPages.Remove(tabAdmins);
                tabMain.TabPages.Remove(tabSystemParams);

                btnCancelAuction.Enabled = false;
                if (_btnCancelBid != null) _btnCancelBid.Enabled = false;
                if (_btnBanBidder != null) _btnBanBidder.Enabled = false;
                if (_btnDecideDeposit != null) _btnDecideDeposit.Enabled = false;

                btnApproveSeller.Enabled = false;
                btnRejectSeller.Enabled = false;
                btnToggleSuspend.Enabled = false;
                btnRevokeSeller.Enabled = false;
                btnGrantReapply.Enabled = false;
                if (_btnRestrictBuyer != null) _btnRestrictBuyer.Enabled = false;
                if (_btnDeleteReportedMessage != null) _btnDeleteReportedMessage.Enabled = false;
                if (_btnRemoveReportedListing != null) _btnRemoveReportedListing.Enabled = false;
                btnDecideDispute.Enabled = false;
                if (_btnPartialSplit != null) _btnPartialSplit.Enabled = false;
            }
            else if (role == "ModerationAdmin")
            {
                tabMain.TabPages.Remove(tabRare);
                tabMain.TabPages.Remove(tabAuctions);
                tabMain.TabPages.Remove(tabSystemParams);
                tabMain.TabPages.Remove(tabAuditLogs);

                btnAddAdmin.Enabled = false;
                btnChangeRole.Enabled = false;
                btnGrantReapply.Enabled = false;
                btnExecuteDispute.Enabled = false;
            }
        }

        private void RefreshAll()
        {
            AuctionLifecycleService.ProcessAllAuctions();
            MessagesAndDisputesForm.RunDisputeTimeoutEscalations();
            LoadSellerApplications();
            LoadRareRequests();
            LoadActiveAuctions();
            LoadDisputesForFourEyes();
            LoadUsersAndSellersGovernance();
            LoadReportsQueue();
            if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "ModerationAdmin")
            {
                LoadAllUsers();
            }
            if (CurrentUser.Role == "SuperAdmin")
            {
                LoadSystemParams();
            }
            if (CurrentUser.Role == "SuperAdmin" || CurrentUser.Role == "AccountingAdmin")
            {
                LoadAuditLogs();
            }
        }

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

        private string PromptInput(string prompt, string title = "RetroLab - Gerekçe / Açıklama")
        {
            using (Form f = new Form()
            {
                Width = 440,
                Height = 175,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label lbl = new Label() { Left = 14, Top = 14, Width = 400, Text = prompt };
                TextBox txt = new TextBox() { Left = 14, Top = 42, Width = 396 };
                Button ok = new Button() { Text = "Onayla", Left = 310, Width = 100, Top = 82, DialogResult = DialogResult.OK };
                f.Controls.AddRange(new Control[] { lbl, txt, ok });
                f.AcceptButton = ok;
                return f.ShowDialog(this) == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        // ---------- 1. SATICI BAŞVURULARI ----------

        private void LoadSellerApplications()
        {
            string sql = @"
                SELECT sa.application_id AS ""ID"",
                       sa.user_id AS ""Kullanıcı ID"",
                       u.full_name AS ""Ad Soyad"",
                       u.email AS ""E-posta"",
                       sa.store_name AS ""Mağaza Adı"",
                       sa.tax_or_id_no AS ""Vergi/TC No"",
                       sa.iban AS ""IBAN"",
                       sa.description AS ""Açıklama"",
                       sa.created_at AS ""Başvuru Tarihi""
                FROM seller_applications sa
                JOIN users u ON sa.user_id = u.user_id
                WHERE sa.status = 'PENDING'
                ORDER BY sa.application_id ASC";
            FillGrid(dgvSellers, sql);
        }

        private void btnApproveSeller_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvSellers);
            if (row == null) return;

            int appId = Convert.ToInt32(row.Cells["ID"].Value);
            int userId = Convert.ToInt32(row.Cells["Kullanıcı ID"].Value);
            string storeName = row.Cells["Mağaza Adı"].Value?.ToString() ?? $"ID:{userId}";
            string iban = row.Cells["IBAN"].Value?.ToString() ?? "";

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd1 = new NpgsqlCommand(
                        "UPDATE seller_applications SET status = 'APPROVED', reviewed_by = @aid, reviewed_at = CURRENT_TIMESTAMP WHERE application_id = @appid", conn, tr))
                    {
                        cmd1.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        cmd1.Parameters.AddWithValue("@appid", appId);
                        cmd1.ExecuteNonQuery();
                    }

                    using (var cmd2 = new NpgsqlCommand(
                        "UPDATE users SET seller_status = 'Approved', store_name = @store, iban = @iban, iban_status = 'APPROVED' WHERE user_id = @uid", conn, tr))
                    {
                        cmd2.Parameters.AddWithValue("@store", storeName);
                        cmd2.Parameters.AddWithValue("@iban", iban);
                        cmd2.Parameters.AddWithValue("@uid", userId);
                        cmd2.ExecuteNonQuery();
                    }

                    NotificationService.Send(conn, tr, userId, "Sistem", "Mağaza Başvurunuz Onaylandı",
                        $"'{storeName}' mağazanız ve IBAN bilginiz onaylandı. Artık Satıcı Panelinden ürün listeleyebilirsiniz.", "Profile", userId);

                    tr.Commit();
                }

                WriteAuditLog("Satıcı Başvurusu (onaylandı)", $"Kullanıcı ID: {userId} - Mağaza: {storeName}");
                MessageBox.Show("Satıcı başvurusu ve IBAN bilgisi onaylandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSellerApplications();
                LoadUsersAndSellersGovernance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejectSeller_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvSellers);
            if (row == null) return;

            int appId = Convert.ToInt32(row.Cells["ID"].Value);
            int userId = Convert.ToInt32(row.Cells["Kullanıcı ID"].Value);
            string storeName = row.Cells["Mağaza Adı"].Value?.ToString() ?? $"ID:{userId}";
            string reason = PromptInput("Mağaza başvurusunu reddetme gerekçesini yazın (kullanıcı bu gerekçeyi görüp yeniden başvurabilir):");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd1 = new NpgsqlCommand(
                        "UPDATE seller_applications SET status = 'REJECTED', rejection_reason = @reason, reviewed_by = @aid, reviewed_at = CURRENT_TIMESTAMP WHERE application_id = @appid", conn, tr))
                    {
                        cmd1.Parameters.AddWithValue("@reason", reason);
                        cmd1.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        cmd1.Parameters.AddWithValue("@appid", appId);
                        cmd1.ExecuteNonQuery();
                    }

                    using (var cmd2 = new NpgsqlCommand(
                        "UPDATE users SET seller_status = 'Rejected' WHERE user_id = @uid", conn, tr))
                    {
                        cmd2.Parameters.AddWithValue("@uid", userId);
                        cmd2.ExecuteNonQuery();
                    }

                    NotificationService.Send(conn, tr, userId, "Sistem", "Mağaza Başvurunuz Reddedildi",
                        $"Gerekçe: {reason}. Bilgilerinizi güncelleyerek yeniden başvurabilirsiniz.", "Profile", userId);

                    tr.Commit();
                }

                WriteAuditLog("Satıcı Başvurusu (reddedildi)", $"Kullanıcı ID: {userId} - Mağaza: {storeName} | Gerekçe: {reason}");
                MessageBox.Show("Satıcı başvurusu gerekçeli olarak reddedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSellerApplications();
                LoadUsersAndSellersGovernance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 2. NADİR ESER ONAYLARI & SERTİFİKA İPTALİ (EKRAN 19) ----------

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

        private void btnApproveRare_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvRare);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Durum"].Value?.ToString();
            if (status == "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Bu ürün zaten onaylanmış ve sertifikalandırılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!chkCritOrigin.Checked || !chkCritExpert.Checked || !chkCritValue.Checked || !chkCritImages.Checked)
            {
                MessageBox.Show(
                    "Nadir eser sertifikası verebilmek için 4 kriterin tamamını işaretlemelisiniz:\n" +
                    "1. Menşe Doğrulaması\n2. Ekspertiz Raporu\n3. Değer Tespiti\n4. Yeterli Görsel",
                    "Ekspertiz Kriterleri Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id}";
            string code = txtCertificate.Text.Trim();
            if (code.Length == 0)
            {
                code = $"RL-CERT-{DateTime.Now.Year}-{id}-{Rng.Next(100, 1000)}";
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE products
                    SET rare_approved = TRUE,
                        certificate_code = @code,
                        auction_end_time = CASE
                            WHEN sale_type = 'auction' AND auction_start_time IS NOT NULL AND auction_start_time > CURRENT_TIMESTAMP
                                THEN auction_start_time + INTERVAL '24 hours'
                            ELSE auction_end_time
                        END,
                        initial_end_time = CASE
                            WHEN sale_type = 'auction' AND auction_start_time IS NOT NULL AND auction_start_time > CURRENT_TIMESTAMP
                                THEN auction_start_time + INTERVAL '24 hours'
                            ELSE initial_end_time
                        END
                    WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                txtCertificate.Clear();
                chkCritOrigin.Checked = false;
                chkCritExpert.Checked = false;
                chkCritValue.Checked = false;
                chkCritImages.Checked = false;

                WriteAuditLog("Nadir Eser Sertifika Onayı", $"{title} (ID:{id}) -> {code}");
                MessageBox.Show("Ürün nadir eser olarak onaylandı.\nSertifika kodu: " + code, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Onay hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejectRare_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvRare);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Durum"].Value?.ToString();
            if (status == "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Onaylı bir eseri reddetmek yerine 'Onaylı Sertifikayı İptal Et' butonunu kullanın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id}";

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET is_rare_request = FALSE WHERE product_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Nadir Eser Başvurusu Reddi", $"{title} (ID:{id})");
                MessageBox.Show("Nadir eser talebi reddedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRareRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRevokeCertificate_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvRare);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Durum"].Value?.ToString();
            if (status != "Onaylı (Sertifikalı)")
            {
                MessageBox.Show("Yalnızca onaylanmış ve sertifikalı ürünlerin sertifikası iptal edilebilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Ürün #{id}";
            string certCode = row.Cells["Sertifika Kodu"].Value?.ToString() ?? "";

            if (MessageBox.Show(
                $"'{title}' eserinin '{certCode}' sertifikasını iptal etmek istediğinize emin misiniz?\n\n" +
                "• Nadir eser rozeti kaldırılacak ve ilan yayından düşecek\n" +
                "• Açık teklifler ve varsa müzayede iptal edilecek\n" +
                "• Bloke katılım teminatları iade edilecek",
                "Sertifika İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    int sellerId = 0;

                    using (var infoCmd = new NpgsqlCommand(
                        "SELECT seller_id FROM products WHERE product_id = @id", conn, tr))
                    {
                        infoCmd.Parameters.AddWithValue("@id", id);
                        object r = infoCmd.ExecuteScalar();
                        if (r != null && r != DBNull.Value) sellerId = Convert.ToInt32(r);
                    }

                    using (var prodCmd = new NpgsqlCommand(@"
                        UPDATE products
                        SET rare_approved = FALSE,
                            is_rare_request = FALSE,
                            certificate_code = NULL,
                            stock = 0,
                            is_hidden_by_moderation = TRUE,
                            locked_by = NULL,
                            lock_expires_at = NULL,
                            auction_stage = CASE WHEN sale_type = 'auction' THEN 'CANCELLED' ELSE auction_stage END,
                            auction_end_time = CASE WHEN sale_type = 'auction' THEN CURRENT_TIMESTAMP ELSE auction_end_time END
                        WHERE product_id = @id", conn, tr))
                    {
                        prodCmd.Parameters.AddWithValue("@id", id);
                        prodCmd.ExecuteNonQuery();
                    }

                    using (var bidCmd = new NpgsqlCommand(@"
                        UPDATE bids
                        SET is_cancelled = TRUE,
                            cancelled_by = @aid,
                            cancelled_at = CURRENT_TIMESTAMP,
                            suspicious_reason = COALESCE(suspicious_reason || ' | ', '') || 'Sertifika iptali nedeniyle teklif iptal edildi'
                        WHERE product_id = @id AND COALESCE(is_cancelled, FALSE) = FALSE", conn, tr))
                    {
                        bidCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        bidCmd.Parameters.AddWithValue("@id", id);
                        bidCmd.ExecuteNonQuery();
                    }

                    using (var depCmd = new NpgsqlCommand(@"
                        UPDATE auction_deposits
                        SET status = 'Refunded',
                            refunded_at = CURRENT_TIMESTAMP
                        WHERE product_id = @id AND status = 'Blocked'", conn, tr))
                    {
                        depCmd.Parameters.AddWithValue("@id", id);
                        depCmd.ExecuteNonQuery();
                    }

                    var notifiedUsers = new HashSet<int>();
                    if (sellerId > 0) notifiedUsers.Add(sellerId);

                    using (var partCmd = new NpgsqlCommand(@"
                        SELECT DISTINCT user_id FROM auction_deposits WHERE product_id = @id
                        UNION
                        SELECT DISTINCT bidder_id FROM bids WHERE product_id = @id", conn, tr))
                    {
                        partCmd.Parameters.AddWithValue("@id", id);
                        using (var pr = partCmd.ExecuteReader())
                        {
                            while (pr.Read()) notifiedUsers.Add(pr.GetInt32(0));
                        }
                    }

                    foreach (int uid in notifiedUsers)
                    {
                        string msg = (uid == sellerId)
                            ? $"'{title}' eserinizin '{certCode}' nadir eser sertifikası iptal edildi; ilan yayından kaldırıldı ve açık teklif/müzayede/teminat süreçleri sonlandırıldı."
                            : $"'{title}' müzayedesinin sertifikası iptal edildiği için müzayede ve teklifler iptal edildi; varsa bloke teminatınız iade edildi.";

                        NotificationService.Send(conn, tr, uid, "Müzayede", "Sertifika ve Müzayede İptali",
                            msg, "ProductDetail", id);
                    }

                    tr.Commit();
                }

                WriteAuditLog("Nadir Eser Sertifika İptali", $"{title} (ID:{id}) - İptal Edilen Kod: {certCode} | İlan/Müzayede/Teklifler İptal, Teminatlar İade");
                MessageBox.Show("Sertifika iptal edildi; rozet kaldırıldı, ilan yayından düşürüldü, teklifler/müzayede iptal edildi ve teminatlar iade edildi.",
                    "Sertifika İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadRareRequests();
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sertifika iptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 3. MÜZAYEDE TAKVİMİ, TEKLİFLER, TEMİNAT 4-GÖZ & ADMİN MÜDAHALESİ ----------

        private void LoadActiveAuctions()
        {
            string sql = @"
                SELECT p.product_id AS ""ID"",
                       p.title AS ""Ürün Adı"",
                       u.store_name AS ""Satıcı Mağaza"",
                       CASE WHEN p.rare_approved = TRUE THEN 'Ekspertiz Onaylı' ELSE 'Standart' END AS ""Ekspertiz"",
                       p.price AS ""Başlangıç (₺)"",
                       COALESCE(p.current_bid, 0) AS ""Güncel Pey (₺)"",
                       COALESCE(b.full_name, 'Henüz Pey Yok') AS ""Lider Teklif Sahibi"",
                       COALESCE(p.auction_start_time, p.created_at) AS ""Takvim Başlangıç"",
                       p.auction_end_time AS ""Bitiş Zamanı"",
                       CASE 
                            WHEN COALESCE(p.auction_stage, '') = 'pending_admin_review' THEN 'Müzayede Admini Kararında'
                            WHEN p.auction_start_time > CURRENT_TIMESTAMP THEN 'Takvimde (Başlamadı)'
                            WHEN p.auction_end_time <= CURRENT_TIMESTAMP THEN 'Süresi Doldu'
                            ELSE 'Aktif' END AS ""Durum"",
                       (SELECT COUNT(1) FROM bids bd WHERE bd.product_id = p.product_id AND bd.is_suspicious = TRUE AND COALESCE(bd.is_cancelled, FALSE) = FALSE) AS ""Şüpheli Teklif"",
                       COALESCE((SELECT ad.decision_status || ' (Karar Admin:' || COALESCE(ad.decided_by_admin_id,0) || ')'
                                 FROM auction_deposits ad
                                 WHERE ad.product_id = p.product_id AND ad.status = 'Blocked'
                                 ORDER BY ad.deposit_id DESC LIMIT 1), 'Bloke Yok / Karar Yok') AS ""Teminat 4-Göz Durumu""
                FROM products p
                JOIN users u ON p.seller_id = u.user_id
                LEFT JOIN users b ON p.highest_bidder_id = b.user_id
                WHERE p.sale_type = 'auction'
                ORDER BY COALESCE(p.auction_start_time, p.created_at) ASC";
            FillGrid(dgvAuctions, sql);

            var row = GetSelectedRowSilent(dgvAuctions);
            if (row != null && row.Cells["ID"].Value != null && row.Cells["ID"].Value != DBNull.Value)
                LoadBidsForSelectedAuction(Convert.ToInt32(row.Cells["ID"].Value));
            else if (_dgvAuctionBids != null)
                _dgvAuctionBids.DataSource = null;
        }

        private void LoadBidsForSelectedAuction(int productId)
        {
            if (_dgvAuctionBids == null) return;

            string sql = @"
                SELECT bd.bid_id AS ""Teklif ID"",
                       bd.bidder_id AS ""Teklif Veren ID"",
                       u.full_name AS ""Teklif Veren"",
                       u.email AS ""E-posta"",
                       bd.bid_amount AS ""Pey (₺)"",
                       bd.max_auto_bid AS ""Oto-Üst Limit (₺)"",
                       CASE WHEN bd.is_auto_bid THEN 'Oto-Teklif' ELSE 'Manuel' END AS ""Tür"",
                       CASE WHEN COALESCE(bd.is_cancelled, FALSE) THEN 'İPTAL EDİLDİ' ELSE 'Geçerli' END AS ""Durum"",
                       CASE WHEN COALESCE(bd.is_suspicious, FALSE) THEN 'ŞÜPHELİ: ' || COALESCE(bd.suspicious_reason, 'İlişkili/Olağandışı') ELSE 'Normal' END AS ""Güvenlik Uyarısı"",
                       bd.bid_time AS ""Zaman""
                FROM bids bd
                JOIN users u ON bd.bidder_id = u.user_id
                WHERE bd.product_id = @pid
                ORDER BY bd.bid_id DESC";

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        _dgvAuctionBids.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Müzayede teklifleri yüklenemedi: " + ex.Message);
            }
        }

        private void btnDecideDeposit_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAuctions);
            if (row == null) return;

            int productId = Convert.ToInt32(row.Cells["ID"].Value);
            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{productId}";

            var choice = MessageBox.Show(
                $"'{title}' müzayedesindeki bloke teminatlar için kararınız nedir?\n\n" +
                "• EVET: Teminat Kesintisi Kararı (FORFEIT)\n" +
                "• HAYIR: Teminat İadesi Kararı (RELEASE)\n" +
                "• İPTAL: Vazgeç\n\n" +
                "(Karar sonrası uygulama Muhasebe Admini / farklı hesap tarafından yapılacaktır.)",
                "Müzayede Teminat Kararı (4-Göz Adım 1)", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (choice == DialogResult.Cancel) return;

            string proposedAction = choice == DialogResult.Yes ? "FORFEIT" : "RELEASE";
            string note = PromptInput($"{proposedAction} kararı için gerekçe girin:");
            if (string.IsNullOrWhiteSpace(note)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE auction_deposits
                    SET decision_status = @dstat,
                        decided_by_admin_id = @aid,
                        decided_at = CURRENT_TIMESTAMP,
                        decision_note = @note
                    WHERE product_id = @pid AND status = 'Blocked'", conn))
                {
                    cmd.Parameters.AddWithValue("@dstat", "PROPOSED_" + proposedAction);
                    cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@note", note);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    int updated = cmd.ExecuteNonQuery();

                    if (updated == 0)
                    {
                        MessageBox.Show("Bu müzayede için beklemede (Blocked) teminat kaydı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                WriteAuditLog("Müzayede Teminat Kararı (4-Göz Adım 1)", $"{title} (ID:{productId}) -> {proposedAction} | Not: {note}");
                MessageBox.Show($"Teminat kararı ({proposedAction}) kaydedildi. Muhasebe Admini (farklı hesap) tarafından uygulanmayı bekliyor.", "Karar Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teminat kararı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExecuteDeposit_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAuctions);
            if (row == null) return;

            int productId = Convert.ToInt32(row.Cells["ID"].Value);
            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{productId}";
            string dStatus = null;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    int? decidedById = null;
                    string dNote = null;

                    using (var selCmd = new NpgsqlCommand(@"
                        SELECT decision_status, decided_by_admin_id, decision_note
                        FROM auction_deposits
                        WHERE product_id = @pid AND status = 'Blocked' AND decision_status LIKE 'PROPOSED_%'
                        ORDER BY deposit_id DESC LIMIT 1", conn, tr))
                    {
                        selCmd.Parameters.AddWithValue("@pid", productId);
                        using (var r = selCmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                dStatus = r.IsDBNull(0) ? null : r.GetString(0);
                                decidedById = r.IsDBNull(1) ? (int?)null : r.GetInt32(1);
                                dNote = r.IsDBNull(2) ? "" : r.GetString(2);
                            }
                        }
                    }

                    if (string.IsNullOrEmpty(dStatus))
                    {
                        tr.Rollback();
                        MessageBox.Show("Uygulanmayı bekleyen önerilmiş bir teminat kesinti/iade kararı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (decidedById.HasValue && decidedById.Value == CurrentUser.UserId)
                    {
                        tr.Rollback();
                        MessageBox.Show(
                            "Dört Göz Kuralı Engeli: Teminat kesinti/iade kararını veren yönetici hesabı aynı işlemin muhasebe uygulamasını yapamaz! Farklı bir admin hesabı kullanılmalıdır.",
                            "Dört Göz Kuralı", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    bool isForfeit = dStatus == "PROPOSED_FORFEIT";
                    string finalDepositStatus = isForfeit ? "Forfeited" : "Released";

                    var affectedUsers = new List<int>();
                    using (var uCmd = new NpgsqlCommand("SELECT user_id FROM auction_deposits WHERE product_id = @pid AND status = 'Blocked'", conn, tr))
                    {
                        uCmd.Parameters.AddWithValue("@pid", productId);
                        using (var ur = uCmd.ExecuteReader())
                        {
                            while (ur.Read()) affectedUsers.Add(ur.GetInt32(0));
                        }
                    }

                    using (var updCmd = new NpgsqlCommand(@"
                        UPDATE auction_deposits
                        SET status = @fstat,
                            decision_status = @dstat,
                            executed_by_admin_id = @aid,
                            executed_at = CURRENT_TIMESTAMP
                        WHERE product_id = @pid AND status = 'Blocked'", conn, tr))
                    {
                        updCmd.Parameters.AddWithValue("@fstat", finalDepositStatus);
                        updCmd.Parameters.AddWithValue("@dstat", isForfeit ? "EXECUTED_FORFEIT" : "EXECUTED_RELEASE");
                        updCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        updCmd.Parameters.AddWithValue("@pid", productId);
                        updCmd.ExecuteNonQuery();
                    }

                    foreach (int uid in affectedUsers)
                    {
                        if (isForfeit)
                        {
                            using (var vioCmd = new NpgsqlCommand(@"
                                INSERT INTO user_violations (user_id, violation_type, reference_id, description)
                                VALUES (@uid, 'AUCTION_DEPOSIT_FORFEIT', @pid, @desc)", conn, tr))
                            {
                                vioCmd.Parameters.AddWithValue("@uid", uid);
                                vioCmd.Parameters.AddWithValue("@pid", productId);
                                vioCmd.Parameters.AddWithValue("@desc", $"Müzayede teminat kesintisi uygulandı. Gerekçe: {dNote}");
                                vioCmd.ExecuteNonQuery();
                            }

                            using (var uc = new NpgsqlCommand("UPDATE users SET violation_count = COALESCE(violation_count, 0) + 1 WHERE user_id = @uid", conn, tr))
                            {
                                uc.Parameters.AddWithValue("@uid", uid);
                                uc.ExecuteNonQuery();
                            }
                        }

                        NotificationService.Send(conn, tr, uid, "Müzayede",
                            isForfeit ? "Müzayede Teminatınız Kesildi" : "Müzayede Teminatınız İade Edildi",
                            $"'{title}' müzayedesi için teminat işlemi ({finalDepositStatus}) uygulandı. Not: {dNote}",
                            "ProductDetail", productId);
                    }

                    tr.Commit();
                }

                WriteAuditLog("Müzayede Teminat Uygulaması (4-Göz Adım 2)", $"{title} (ID:{productId}) | Karar: {dStatus}");
                MessageBox.Show("Dört Göz kuralı doğrulandı ve müzayede teminat işlemi uygulandı.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teminat uygulama hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RecalculateAuctionLeader(NpgsqlConnection conn, NpgsqlTransaction tr, int productId)
        {
            decimal startPrice = 0m;
            using (var pCmd = new NpgsqlCommand("SELECT price FROM products WHERE product_id = @pid", conn, tr))
            {
                pCmd.Parameters.AddWithValue("@pid", productId);
                object r = pCmd.ExecuteScalar();
                if (r != null && r != DBNull.Value) startPrice = Convert.ToDecimal(r);
            }

            int? nextBidderId = null;
            decimal nextBid = startPrice;
            decimal nextMax = startPrice;

            using (var bCmd = new NpgsqlCommand(@"
                SELECT bidder_id, bid_amount, max_auto_bid
                FROM bids
                WHERE product_id = @pid AND COALESCE(is_cancelled, FALSE) = FALSE
                ORDER BY bid_amount DESC, bid_id DESC
                LIMIT 1", conn, tr))
            {
                bCmd.Parameters.AddWithValue("@pid", productId);
                using (var br = bCmd.ExecuteReader())
                {
                    if (br.Read())
                    {
                        nextBidderId = br.GetInt32(0);
                        nextBid = br.GetDecimal(1);
                        nextMax = br.IsDBNull(2) ? nextBid : Math.Max(nextBid, br.GetDecimal(2));
                    }
                }
            }

            using (var uCmd = new NpgsqlCommand(@"
                UPDATE products
                SET current_bid = @bid,
                    highest_bidder_id = @uid,
                    highest_max_bid = @maxBid
                WHERE product_id = @pid", conn, tr))
            {
                uCmd.Parameters.AddWithValue("@bid", nextBid);
                uCmd.Parameters.AddWithValue("@uid", nextBidderId.HasValue ? (object)nextBidderId.Value : DBNull.Value);
                uCmd.Parameters.AddWithValue("@maxBid", nextMax);
                uCmd.Parameters.AddWithValue("@pid", productId);
                uCmd.ExecuteNonQuery();
            }
        }

        private void btnCancelBid_Click(object sender, EventArgs e)
        {
            var aucRow = GetSelectedRow(dgvAuctions);
            if (aucRow == null) return;

            var bidRow = GetSelectedRow(_dgvAuctionBids);
            if (bidRow == null) return;

            int productId = Convert.ToInt32(aucRow.Cells["ID"].Value);
            int bidId = Convert.ToInt32(bidRow.Cells["Teklif ID"].Value);
            int bidderId = Convert.ToInt32(bidRow.Cells["Teklif Veren ID"].Value);
            string bidderName = bidRow.Cells["Teklif Veren"].Value?.ToString() ?? "";
            decimal bidAmt = Convert.ToDecimal(bidRow.Cells["Pey (₺)"].Value);
            string auctionTitle = aucRow.Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{productId}";

            string reason = PromptInput($"#{bidId} numaralı ({bidderName} - {bidAmt:N2} ₺) teklifi iptal gerekçesini girin:");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE bids
                        SET is_cancelled = TRUE,
                            cancelled_by = @aid,
                            cancelled_at = CURRENT_TIMESTAMP,
                            suspicious_reason = COALESCE(suspicious_reason || ' | ', '') || 'İptal: ' || @reason
                        WHERE bid_id = @bidId", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@reason", reason);
                        cmd.Parameters.AddWithValue("@bidId", bidId);
                        cmd.ExecuteNonQuery();
                    }

                    RecalculateAuctionLeader(conn, tr, productId);

                    NotificationService.Send(conn, tr, bidderId, "Müzayede", "Teklifiniz Admin Tarafından İptal Edildi",
                        $"'{auctionTitle}' müzayedesindeki {bidAmt:N2} ₺ tutarındaki teklifiniz iptal edildi. Gerekçe: {reason}",
                        "ProductDetail", productId);

                    tr.Commit();
                }

                WriteAuditLog("Müzayede Teklifi İptali", $"{auctionTitle} (ID:{productId}) | Teklif #{bidId} ({bidderName}, {bidAmt:N2} ₺) | Gerekçe: {reason}");
                MessageBox.Show("Teklif iptal edildi ve müzayede liderliği güncellendi.", "Teklif İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklif iptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBanBidderFromAuction_Click(object sender, EventArgs e)
        {
            var aucRow = GetSelectedRow(dgvAuctions);
            if (aucRow == null) return;

            var bidRow = GetSelectedRow(_dgvAuctionBids);
            if (bidRow == null) return;

            int productId = Convert.ToInt32(aucRow.Cells["ID"].Value);
            int targetUserId = Convert.ToInt32(bidRow.Cells["Teklif Veren ID"].Value);
            string targetName = bidRow.Cells["Teklif Veren"].Value?.ToString() ?? $"ID:{targetUserId}";
            string auctionTitle = aucRow.Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{productId}";

            string reason = PromptInput($"'{targetName}' kullanıcısını '{auctionTitle}' müzayedesinden men etme gerekçesini girin:");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var banCmd = new NpgsqlCommand(@"
                        INSERT INTO auction_bans (product_id, user_id, banned_by, reason)
                        VALUES (@pid, @uid, @aid, @reason)
                        ON CONFLICT (product_id, user_id)
                        DO UPDATE SET reason = EXCLUDED.reason, banned_by = EXCLUDED.banned_by", conn, tr))
                    {
                        banCmd.Parameters.AddWithValue("@pid", productId);
                        banCmd.Parameters.AddWithValue("@uid", targetUserId);
                        banCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        banCmd.Parameters.AddWithValue("@reason", reason);
                        banCmd.ExecuteNonQuery();
                    }

                    using (var bidCancelCmd = new NpgsqlCommand(@"
                        UPDATE bids
                        SET is_cancelled = TRUE,
                            cancelled_by = @aid,
                            cancelled_at = CURRENT_TIMESTAMP,
                            suspicious_reason = COALESCE(suspicious_reason || ' | ', '') || 'Müzayede Men: ' || @reason
                        WHERE product_id = @pid AND bidder_id = @uid AND COALESCE(is_cancelled, FALSE) = FALSE", conn, tr))
                    {
                        bidCancelCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        bidCancelCmd.Parameters.AddWithValue("@reason", reason);
                        bidCancelCmd.Parameters.AddWithValue("@pid", productId);
                        bidCancelCmd.Parameters.AddWithValue("@uid", targetUserId);
                        bidCancelCmd.ExecuteNonQuery();
                    }

                    using (var depRelCmd = new NpgsqlCommand(@"
                        UPDATE auction_deposits
                        SET status = 'Refunded',
                            refunded_at = CURRENT_TIMESTAMP
                        WHERE product_id = @pid AND user_id = @uid AND status = 'Blocked'", conn, tr))
                    {
                        depRelCmd.Parameters.AddWithValue("@pid", productId);
                        depRelCmd.Parameters.AddWithValue("@uid", targetUserId);
                        depRelCmd.ExecuteNonQuery();
                    }

                    RecalculateAuctionLeader(conn, tr, productId);

                    NotificationService.Send(conn, tr, targetUserId, "Müzayede", "Müzayededen Men Edildiniz",
                        $"'{auctionTitle}' müzayedesinden men edildiniz ve teklifleriniz iptal edildi. Gerekçe: {reason}",
                        "ProductDetail", productId);

                    tr.Commit();
                }

                WriteAuditLog("Kullanıcıyı Müzayededen Men Etme", $"{auctionTitle} (ID:{productId}) | Kullanıcı: {targetName} (ID:{targetUserId}) | Gerekçe: {reason}");
                MessageBox.Show($"'{targetName}' müzayededen men edildi, teklifleri iptal edildi ve teminatı iade edildi.", "Men İşlemi Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Men işlemi hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelAuction_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAuctions);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string title = row.Cells["Ürün Adı"].Value?.ToString() ?? $"Müzayede #{id}";
            string reason = PromptInput($"'{title}' müzayedesini iptal etme ve TÜM teminatları iade etme gerekçesini yazın:");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE products
                        SET stock = 0,
                            auction_stage = 'CANCELLED',
                            auction_end_time = CURRENT_TIMESTAMP
                        WHERE product_id = @id", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    using (var depCmd = new NpgsqlCommand(@"
                        UPDATE auction_deposits
                        SET status = 'Refunded',
                            refunded_at = CURRENT_TIMESTAMP
                        WHERE product_id = @id AND status = 'Blocked'", conn, tr))
                    {
                        depCmd.Parameters.AddWithValue("@id", id);
                        depCmd.ExecuteNonQuery();
                    }

                    using (var partCmd = new NpgsqlCommand(@"
                        SELECT DISTINCT user_id FROM auction_deposits WHERE product_id = @id
                        UNION
                        SELECT DISTINCT bidder_id FROM bids WHERE product_id = @id", conn, tr))
                    using (var pr = partCmd.ExecuteReader())
                    {
                        var userIds = new List<int>();
                        while (pr.Read()) userIds.Add(pr.GetInt32(0));
                        pr.Close();

                        foreach (int uid in userIds)
                        {
                            NotificationService.Send(conn, tr, uid, "Müzayede", "Müzayede İptal Edildi — Teminat İadesi",
                                $"'{title}' müzayedesi iptal edildi. Gerekçe: {reason}. Bloke katılım teminatınız iade edildi.",
                                "ProductDetail", id);
                        }
                    }

                    tr.Commit();
                }

                WriteAuditLog("Müzayede İptali & Tüm Teminat İadeleri", $"{title} (Ürün ID:{id}) | Gerekçe: {reason}");
                MessageBox.Show("Müzayede iptal edildi ve tüm katılımcıların bloke teminatları iade edildi.", "Müzayede İptal Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müzayede iptal hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 4. ANLAŞMAZLIK, KISMİ PAYLAŞIM, MÜZAYEDE ADMİNİ GÖRÜŞÜ & DÖRT GÖZ (EKRAN 20) ----------

        private void LoadDisputesForFourEyes()
        {
            string sql = @"
                SELECT d.dispute_id AS ""ID"",
                       d.order_id AS ""Sipariş No"",
                       CASE WHEN COALESCE(d.dispute_type, 'PRE_RELEASE') = 'POST_ESCROW_14D' THEN 'Teslim Sonrası (14 Gün)' ELSE 'Escrow Öncesi' END AS ""Tür"",
                       b.full_name AS ""Alıcı"",
                       s.store_name AS ""Satıcı"",
                       d.reason AS ""Talep Gerekçesi"",
                       COALESCE(d.seller_response, '-') AS ""Satıcı Savunması"",
                       COALESCE(d.auction_admin_opinion, '-') AS ""Müzayede Admini Görüşü"",
                       d.status AS ""Durum"",
                       COALESCE(d.buyer_refund_percent, 0) AS ""İade Oranı (%)"",
                       COALESCE(d.buyer_refund_amount, 0) AS ""Alıcı Payı (₺)"",
                       COALESCE(d.seller_payout_amount, 0) AS ""Satıcı Payı (₺)"",
                       COALESCE(d.decided_by_admin_id, 0) AS ""Karar Veren Admin ID"",
                       COALESCE(d.admin_note, '-') AS ""Moderasyon Notu""
                FROM disputes d
                JOIN users b ON d.buyer_id = b.user_id
                JOIN users s ON d.seller_id = s.user_id
                ORDER BY d.dispute_id DESC";
            FillGrid(dgvAdminDisputes, sql);
        }

        private decimal GetOrderTotal(NpgsqlConnection conn, int orderId)
        {
            using (var cmd = new NpgsqlCommand(
                "SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0) FROM order_items oi WHERE oi.order_id = @oid", conn))
            {
                cmd.Parameters.AddWithValue("@oid", orderId);
                object r = cmd.ExecuteScalar();
                return (r != null && r != DBNull.Value) ? Convert.ToDecimal(r) : 0m;
            }
        }

        private void btnDecideDispute_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAdminDisputes);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            int orderId = Convert.ToInt32(row.Cells["Sipariş No"].Value);
            int pct = (int)numBuyerRefundPct.Value;
            string note = PromptInput($"Alıcıya %{pct} iade kararı için moderasyon gerekçesi girin:");
            if (string.IsNullOrWhiteSpace(note)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    decimal total = GetOrderTotal(conn, orderId);
                    decimal buyerAmt = Math.Round(total * (pct / 100m), 2);
                    decimal sellerAmt = Math.Max(0m, Math.Round(total - buyerAmt, 2));

                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE disputes 
                        SET status = 'AWAITING_SECOND_APPROVAL',
                            buyer_refund_percent = @pct,
                            buyer_refund_amount = @bAmt,
                            seller_payout_amount = @sAmt,
                            decided_by_admin_id = @aid,
                            admin_note = @note
                        WHERE dispute_id = @id AND status IN ('OPEN', 'ESCALATED_ADMIN', 'WAITING_SELLER', 'AWAITING_SECOND_APPROVAL')", conn))
                    {
                        cmd.Parameters.AddWithValue("@pct", pct);
                        cmd.Parameters.AddWithValue("@bAmt", buyerAmt);
                        cmd.Parameters.AddWithValue("@sAmt", sellerAmt);
                        cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@note", note);
                        cmd.Parameters.AddWithValue("@id", id);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0)
                        {
                            MessageBox.Show("Bu anlaşmazlık zaten sonuçlandırılmış veya iade kargo aşamasında.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    WriteAuditLog("Anlaşmazlık 1. Aşama Kararı", $"Dispute #{id} | Alıcı: {buyerAmt:N2} ₺ (%{pct}), Satıcı: {sellerAmt:N2} ₺ | Not: {note}");
                }

                MessageBox.Show("1. Aşama kararı kaydedildi. Dört Göz Kuralı gereği farklı bir yetkili (Muhasebe Admini) 2. Aşama uygulamasını yapmalıdır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDisputesForFourEyes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Karar kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPartialSplit_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAdminDisputes);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            int orderId = Convert.ToInt32(row.Cells["Sipariş No"].Value);

            try
            {
                decimal total;
                using (var conn = DbHelper.GetConnection())
                {
                    total = GetOrderTotal(conn, orderId);
                }

                string amtStr = PromptInput(
                    $"Sipariş Toplamı: {total:N2} ₺\nAlıcıya ödenecek kısmi tutarı (₺) girin (kalan tutar satıcıya aktarılır, örn. 1125):",
                    "Kısmi Paylaşım Tutarı");
                if (string.IsNullOrWhiteSpace(amtStr)) return;

                amtStr = amtStr.Replace("₺", "").Trim();
                if (!decimal.TryParse(amtStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out decimal buyerAmt) &&
                    !decimal.TryParse(amtStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out buyerAmt))
                {
                    MessageBox.Show("Geçerli bir tutar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (buyerAmt < 0m || (total > 0m && buyerAmt > total))
                {
                    MessageBox.Show($"Alıcı tutarı 0,00 ₺ ile {total:N2} ₺ arasında olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal sellerAmt = Math.Max(0m, Math.Round(total - buyerAmt, 2));
                int pct = total > 0m ? (int)Math.Round((buyerAmt / total) * 100m) : 0;

                string note = PromptInput($"Alıcıya {buyerAmt:N2} ₺ / Satıcıya {sellerAmt:N2} ₺ kısmi paylaşım gerekçesi:");
                if (string.IsNullOrWhiteSpace(note)) return;

                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE disputes
                    SET status = 'AWAITING_SECOND_APPROVAL',
                        buyer_refund_percent = @pct,
                        buyer_refund_amount = @bAmt,
                        seller_payout_amount = @sAmt,
                        decided_by_admin_id = @aid,
                        admin_note = @note
                    WHERE dispute_id = @id AND status IN ('OPEN', 'ESCALATED_ADMIN', 'WAITING_SELLER', 'AWAITING_SECOND_APPROVAL')", conn))
                {
                    cmd.Parameters.AddWithValue("@pct", pct);
                    cmd.Parameters.AddWithValue("@bAmt", buyerAmt);
                    cmd.Parameters.AddWithValue("@sAmt", sellerAmt);
                    cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@note", note);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        MessageBox.Show("Bu anlaşmazlık zaten sonuçlandırılmış.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                WriteAuditLog("Anlaşmazlık Kısmi Paylaşım Kararı (1. Aşama)", $"Dispute #{id} | Alıcı: {buyerAmt:N2} ₺, Satıcı: {sellerAmt:N2} ₺ | Not: {note}");
                MessageBox.Show($"Kısmi paylaşım kararı kaydedildi (Alıcı: {buyerAmt:N2} ₺, Satıcı: {sellerAmt:N2} ₺). Muhasebe Admini onayını bekliyor.",
                    "Kısmi Paylaşım Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDisputesForFourEyes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kısmi paylaşım hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAuctionAdminOpinion_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "AuctionAdmin" && CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Müzayede kaynaklı itiraz görüşü yalnızca Müzayede Admini veya Ana Admin tarafından eklenebilir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = GetSelectedRow(dgvAdminDisputes);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string opinion = PromptInput("Müzayede kaynaklı anlaşmazlık için Müzayede Admini görüşünü girin:", "Müzayede Admini Görüşü");
            if (string.IsNullOrWhiteSpace(opinion)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE disputes
                    SET auction_admin_opinion = @op,
                        auction_admin_id = @aid,
                        auction_admin_reviewed_at = CURRENT_TIMESTAMP
                    WHERE dispute_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@op", opinion);
                    cmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Müzayede Admini İtiraz Görüşü", $"Dispute #{id} | Görüş: {opinion}");
                MessageBox.Show("Müzayede Admini görüşü anlaşmazlık kaydına eklendi.", "Görüş Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDisputesForFourEyes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüş kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExecuteDispute_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvAdminDisputes);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Durum"].Value?.ToString();
            int firstAdminId = Convert.ToInt32(row.Cells["Karar Veren Admin ID"].Value);
            int orderId = Convert.ToInt32(row.Cells["Sipariş No"].Value);
            int pct = Convert.ToInt32(row.Cells["İade Oranı (%)"].Value);

            if (status != "AWAITING_SECOND_APPROVAL")
            {
                MessageBox.Show("Önce 1. Aşama moderasyon kararı verilmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (firstAdminId == CurrentUser.UserId)
            {
                MessageBox.Show(
                    "Dört Göz Kuralı Engeli: Anlaşmazlık para kararını veren hesap (birden fazla rol atanmış olsa bile) aynı tutarın iadesini/aktarımını uygulayamaz! Farklı bir admin hesabı kullanılmalıdır.",
                    "Dört Göz Kuralı", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            decimal buyerAmt = 0m;
            decimal sellerAmt = 0m;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    string dType = "PRE_RELEASE";
                    int buyerId = 0, sellerId = 0;
                    decimal orderTotal = 0m;
                    decimal? savedBuyerAmt = null;
                    decimal? savedSellerAmt = null;

                    using (var infoCmd = new NpgsqlCommand(@"
                        SELECT COALESCE(d.dispute_type, 'PRE_RELEASE'), d.buyer_id, d.seller_id,
                               COALESCE((SELECT SUM(oi.quantity * oi.unit_price) FROM order_items oi WHERE oi.order_id = d.order_id), 0),
                               d.buyer_refund_amount, d.seller_payout_amount
                        FROM disputes d
                        WHERE d.dispute_id = @id", conn, tr))
                    {
                        infoCmd.Parameters.AddWithValue("@id", id);
                        using (var r = infoCmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                dType = r.GetString(0);
                                buyerId = r.GetInt32(1);
                                sellerId = r.GetInt32(2);
                                orderTotal = r.GetDecimal(3);
                                if (!r.IsDBNull(4)) savedBuyerAmt = r.GetDecimal(4);
                                if (!r.IsDBNull(5)) savedSellerAmt = r.GetDecimal(5);
                            }
                        }
                    }

                    buyerAmt = savedBuyerAmt ?? Math.Round(orderTotal * (pct / 100m), 2);
                    sellerAmt = savedSellerAmt ?? Math.Max(0m, Math.Round(orderTotal - buyerAmt, 2));

                    decimal clawback = (dType == "POST_ESCROW_14D" && buyerAmt > 0m)
                        ? buyerAmt
                        : 0m;

                    using (var cmd1 = new NpgsqlCommand(@"
                        UPDATE disputes 
                        SET status = 'RESOLVED',
                            executed_by_admin_id = @aid,
                            buyer_refund_amount = @bAmt,
                            seller_payout_amount = @sAmt,
                            clawback_amount = @cb,
                            resolved_at = CURRENT_TIMESTAMP
                        WHERE dispute_id = @id", conn, tr))
                    {
                        cmd1.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        cmd1.Parameters.AddWithValue("@bAmt", buyerAmt);
                        cmd1.Parameters.AddWithValue("@sAmt", sellerAmt);
                        cmd1.Parameters.AddWithValue("@cb", clawback);
                        cmd1.Parameters.AddWithValue("@id", id);
                        cmd1.ExecuteNonQuery();
                    }

                    string orderStatus;
                    if (buyerAmt >= orderTotal && orderTotal > 0m)
                        orderStatus = "İade Edildi (Alıcıya Tam İade)";
                    else if (buyerAmt <= 0m)
                        orderStatus = "Tamamlandı (Satıcıya Aktarıldı)";
                    else
                        orderStatus = $"Kısmi Paylaşım Tamamlandı (Alıcı: {buyerAmt:N2} ₺ / Satıcı: {sellerAmt:N2} ₺)";

                    using (var cmd2 = new NpgsqlCommand("UPDATE orders SET status = @st WHERE order_id = @oid", conn, tr))
                    {
                        cmd2.Parameters.AddWithValue("@st", orderStatus);
                        cmd2.Parameters.AddWithValue("@oid", orderId);
                        cmd2.ExecuteNonQuery();
                    }

                    if (buyerAmt >= orderTotal && orderTotal > 0m)
                    {
                        using (var restockCmd = new NpgsqlCommand(@"
                            UPDATE products p
                            SET stock = p.stock + oi.quantity,
                                locked_by = NULL,
                                lock_expires_at = NULL
                            FROM order_items oi
                            WHERE oi.order_id = @oid AND p.product_id = oi.product_id", conn, tr))
                        {
                            restockCmd.Parameters.AddWithValue("@oid", orderId);
                            restockCmd.ExecuteNonQuery();
                        }
                    }

                    if (buyerId > 0)
                    {
                        NotificationService.Send(conn, tr, buyerId, "İade / İtiraz", "Anlaşmazlık Kararı Uygulandı",
                            $"#{orderId} numaralı sipariş anlaşmazlığınız sonuçlandı. Alıcı payı/iadesi: {buyerAmt:N2} ₺.", "Orders", orderId);
                    }

                    if (sellerId > 0)
                    {
                        string sellerMsg = clawback > 0
                            ? $"#{orderId} numaralı teslim sonrası anlaşmazlıkta alıcıya {buyerAmt:N2} ₺ ayrıldı; {clawback:N2} ₺ tutar mahsup edildi (Satıcı payı: {sellerAmt:N2} ₺)."
                            : $"#{orderId} numaralı sipariş anlaşmazlığı sonuçlandı. Satıcı payı: {sellerAmt:N2} ₺, Alıcı payı: {buyerAmt:N2} ₺.";
                        NotificationService.Send(conn, tr, sellerId, "İade / İtiraz", "Anlaşmazlık Sonuçlandı",
                            sellerMsg, "SellerDashboard", orderId);
                    }

                    tr.Commit();
                }

                WriteAuditLog("Anlaşmazlık 2. Aşama (Dört Göz İcrası)", $"Dispute #{id} | Sipariş #{orderId} | Alıcı: {buyerAmt:N2} ₺, Satıcı: {sellerAmt:N2} ₺");
                MessageBox.Show("Dört Göz onayı tamamlandı ve kısmi paylaşım / Escrow dağıtımı uygulandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDisputesForFourEyes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dört Göz icra hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 5. İHLAL, IBAN ONAYI, SATICI YAPTIRIMLARI, ALICI KISITLAMA & ŞİKAYET KUYRUĞU (EKRAN 18 & 21) ----------

        private void LoadUsersAndSellersGovernance()
        {
            string sql = @"
                SELECT user_id AS ""ID"",
                       full_name AS ""Ad Soyad"",
                       email AS ""E-posta"",
                       role AS ""Rol"",
                       COALESCE(seller_status, 'None') AS ""Mağaza Durumu"",
                       COALESCE(store_name, '-') AS ""Mağaza Adı"",
                       COALESCE(iban, '-') AS ""IBAN"",
                       COALESCE(iban_status, '-') AS ""IBAN Durumu"",
                       COALESCE(warning_count, 0) AS ""Uyarı"",
                       CASE WHEN COALESCE(bid_restricted, FALSE) THEN 'Kısıtlı' ELSE 'Açık' END AS ""Teklif"",
                       CASE WHEN COALESCE(buy_restricted, FALSE) THEN 'Kısıtlı' ELSE 'Açık' END AS ""Hemen Al"",
                       seller_revoked_at AS ""Yetki Geri Alma Tarihi"",
                       COALESCE(seller_reapply_override, FALSE) AS ""90Gün İstisnası""
                FROM users
                WHERE COALESCE(is_deleted, FALSE) = FALSE
                ORDER BY user_id DESC";
            FillGrid(dgvFlaggedUsers, sql);
        }

        private void LoadReportsQueue()
        {
            if (_dgvReports == null) return;

            string sql = @"
                SELECT r.report_id AS ""ID"",
                       r.target_type AS ""Hedef Tür"",
                       r.target_id AS ""Hedef ID"",
                       COALESCE(r.target_summary, '-') AS ""Hedef Özeti"",
                       COALESCE(u.full_name, 'Kullanıcı #' || r.reporter_id) AS ""Şikayet Eden"",
                       r.reason_category AS ""Kategori"",
                       r.description AS ""Açıklama"",
                       COALESCE(r.evidence_note, '-') AS ""Kanıt Notu"",
                       r.status AS ""Durum"",
                       COALESCE(r.admin_note, '-') AS ""Admin Notu"",
                       r.created_at AS ""Tarih""
                FROM reports r
                LEFT JOIN users u ON r.reporter_id = u.user_id
                ORDER BY CASE WHEN r.status = 'OPEN' THEN 0 ELSE 1 END, r.report_id DESC";

            FillGrid(_dgvReports, sql);
        }

        private void btnDeleteReportedMessage_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(_dgvReports);
            if (row == null) return;

            int reportId = Convert.ToInt32(row.Cells["ID"].Value);
            string targetType = row.Cells["Hedef Tür"].Value?.ToString() ?? "";
            int targetId = Convert.ToInt32(row.Cells["Hedef ID"].Value);

            if (targetType != "MESSAGE" && targetType != "REVIEW")
            {
                MessageBox.Show("Bu işlem yalnızca MESSAGE veya REVIEW türündeki şikayetler için kullanılabilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string note = PromptInput("Uygunsuz yorum/mesaj silme gerekçesini girin:");
            if (string.IsNullOrWhiteSpace(note)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    if (targetType == "MESSAGE" || targetType == "REVIEW")
                    {
                        using (var msgCmd = new NpgsqlCommand(@"
                            UPDATE messages
                            SET is_deleted = TRUE,
                                deleted_by = @aid,
                                deleted_at = CURRENT_TIMESTAMP
                            WHERE message_id = @mid", conn, tr))
                        {
                            msgCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                            msgCmd.Parameters.AddWithValue("@mid", targetId);
                            msgCmd.ExecuteNonQuery();
                        }
                    }

                    using (var repCmd = new NpgsqlCommand(@"
                        UPDATE reports
                        SET status = 'REVIEWED',
                            reviewed_by = @aid,
                            admin_note = @note,
                            resolved_at = CURRENT_TIMESTAMP
                        WHERE report_id = @repid", conn, tr))
                    {
                        repCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        repCmd.Parameters.AddWithValue("@note", $"{targetType} silindi: {note}");
                        repCmd.Parameters.AddWithValue("@repid", reportId);
                        repCmd.ExecuteNonQuery();
                    }

                    tr.Commit();
                }

                WriteAuditLog("Şikayet Kuyruğu — Mesaj/Yorum Silme", $"Şikayet #{reportId} | Hedef: {targetType} #{targetId} | Not: {note}");
                MessageBox.Show("Uygunsuz yorum/mesaj silindi ve şikayet 'REVIEWED' olarak işaretlendi.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReportsQueue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj/yorum silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveReportedListing_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(_dgvReports);
            if (row == null) return;

            int reportId = Convert.ToInt32(row.Cells["ID"].Value);
            string targetType = row.Cells["Hedef Tür"].Value?.ToString() ?? "";
            int targetId = Convert.ToInt32(row.Cells["Hedef ID"].Value);

            if (targetType != "PRODUCT")
            {
                MessageBox.Show("Seçili şikayet kaydı bir ilana (PRODUCT) ait değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool isAuctionWithBids = false;
                string title = $"Ürün #{targetId}";

                using (var conn = DbHelper.GetConnection())
                using (var chkCmd = new NpgsqlCommand(@"
                    SELECT p.title, p.sale_type,
                           (SELECT COUNT(1) FROM bids b WHERE b.product_id = p.product_id AND COALESCE(b.is_cancelled, FALSE) = FALSE)
                    FROM products p
                    WHERE p.product_id = @pid", conn))
                {
                    chkCmd.Parameters.AddWithValue("@pid", targetId);
                    using (var r = chkCmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            title = r.IsDBNull(0) ? title : r.GetString(0);
                            string saleType = r.IsDBNull(1) ? "" : r.GetString(1);
                            int bidCount = r.IsDBNull(2) ? 0 : r.GetInt32(2);
                            if (saleType == "auction" && bidCount > 0)
                            {
                                isAuctionWithBids = true;
                            }
                        }
                    }
                }

                if (isAuctionWithBids && CurrentUser.Role != "SuperAdmin")
                {
                    using (var escConn = DbHelper.GetConnection())
                    using (var escCmd = new NpgsqlCommand(@"
                        UPDATE reports
                        SET reviewed_by = @aid,
                            admin_note = 'Teklif almış müzayede ilanı; Müzayede sekmesine (Ekran 26) yönlendirildi.'
                        WHERE report_id = @repid", escConn))
                    {
                        escCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        escCmd.Parameters.AddWithValue("@repid", reportId);
                        escCmd.ExecuteNonQuery();
                    }

                    WriteAuditLog("Şikayet Kuyruğu — Teklifli Müzayede Yönlendirme", $"Şikayet #{reportId} | '{title}' (ID:{targetId}) teklif aldığı için Müzayede sekmesine yönlendirildi.");
                    MessageBox.Show(
                        $"'{title}' müzayedesi geçerli teklifler aldığı için Moderasyon tarafından tek başına yayından kaldırılamaz.\n\n" +
                        "Şikayet Müzayede Adminine yönlendirildi ve Müzayede (Ekran 26) sekmesine aktarılıyorsunuz.",
                        "Müzayede Sekmesine Yönlendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadReportsQueue();
                    if (tabMain.TabPages.Contains(tabAuctions))
                    {
                        tabMain.SelectedTab = tabAuctions;
                        LoadActiveAuctions();
                    }
                    return;
                }

                string reason = PromptInput($"'{title}' ilanını yayından kaldırma gerekçesini girin:");
                if (string.IsNullOrWhiteSpace(reason)) return;

                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var pCmd = new NpgsqlCommand(@"
                        UPDATE products
                        SET stock = 0,
                            is_hidden_by_moderation = TRUE,
                            locked_by = NULL,
                            lock_expires_at = NULL
                        WHERE product_id = @pid", conn, tr))
                    {
                        pCmd.Parameters.AddWithValue("@pid", targetId);
                        pCmd.ExecuteNonQuery();
                    }

                    using (var rCmd = new NpgsqlCommand(@"
                        UPDATE reports
                        SET status = 'REVIEWED',
                            reviewed_by = @aid,
                            admin_note = @note,
                            resolved_at = CURRENT_TIMESTAMP
                        WHERE report_id = @repid", conn, tr))
                    {
                        rCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                        rCmd.Parameters.AddWithValue("@note", "İlan yayından kaldırıldı: " + reason);
                        rCmd.Parameters.AddWithValue("@repid", reportId);
                        rCmd.ExecuteNonQuery();
                    }

                    tr.Commit();
                }

                WriteAuditLog("Şikayet Kuyruğu — İlan Kaldırma", $"Şikayet #{reportId} | '{title}' (ID:{targetId}) | Gerekçe: {reason}");
                MessageBox.Show("İlan yayından kaldırıldı ve şikayet 'REVIEWED' olarak işaretlendi.", "İşlem Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadReportsQueue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan kaldırma hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplySellerSanctionEffects(NpgsqlConnection conn, NpgsqlTransaction tr, int sellerId, string reason, bool permanentRevoke)
        {
            using (var hideProdCmd = new NpgsqlCommand(@"
                UPDATE products
                SET is_hidden_by_moderation = TRUE,
                    locked_by = NULL,
                    lock_expires_at = NULL,
                    stock = CASE WHEN sale_type <> 'auction' THEN 0 ELSE stock END,
                    auction_stage = CASE
                        WHEN sale_type = 'auction'
                             AND (highest_bidder_id IS NOT NULL OR COALESCE(current_bid, 0) > price)
                        THEN 'pending_admin_review'
                        ELSE auction_stage
                    END
                WHERE seller_id = @sid", conn, tr))
            {
                hideProdCmd.Parameters.AddWithValue("@sid", sellerId);
                hideProdCmd.ExecuteNonQuery();
            }

            var reviewedAuctions = new List<Tuple<int, string>>();
            using (var aucSel = new NpgsqlCommand(@"
                SELECT product_id, title
                FROM products
                WHERE seller_id = @sid AND sale_type = 'auction' AND auction_stage = 'pending_admin_review'", conn, tr))
            {
                aucSel.Parameters.AddWithValue("@sid", sellerId);
                using (var ar = aucSel.ExecuteReader())
                {
                    while (ar.Read())
                    {
                        reviewedAuctions.Add(Tuple.Create(ar.GetInt32(0), ar.GetString(1)));
                    }
                }
            }

            if (reviewedAuctions.Count > 0)
            {
                var auctionAdmins = new List<int>();
                using (var aaCmd = new NpgsqlCommand(
                    "SELECT user_id FROM users WHERE role IN ('AuctionAdmin', 'SuperAdmin') AND COALESCE(is_deleted, FALSE) = FALSE", conn, tr))
                using (var aar = aaCmd.ExecuteReader())
                {
                    while (aar.Read()) auctionAdmins.Add(aar.GetInt32(0));
                }

                foreach (var auc in reviewedAuctions)
                {
                    foreach (int adminId in auctionAdmins)
                    {
                        NotificationService.Send(conn, tr, adminId, "Müzayede", "Satıcı Yaptırımı — Müzayede Kararı Bekliyor",
                            $"Satıcı #{sellerId} yaptırımı nedeniyle '{auc.Item2}' (ID:{auc.Item1}) müzayedesi Müzayede Admini kararına bırakıldı.",
                            "AdminPanel", auc.Item1);
                    }
                }
            }

            using (var cancelBidsCmd = new NpgsqlCommand(@"
                UPDATE bids bd
                SET is_cancelled = TRUE,
                    cancelled_by = @aid,
                    cancelled_at = CURRENT_TIMESTAMP,
                    suspicious_reason = COALESCE(suspicious_reason || ' | ', '') || 'Satıcı yaptırımı nedeniyle iptal: ' || @reason
                FROM products p
                WHERE bd.product_id = p.product_id
                  AND p.seller_id = @sid
                  AND COALESCE(bd.is_cancelled, FALSE) = FALSE", conn, tr))
            {
                cancelBidsCmd.Parameters.AddWithValue("@aid", CurrentUser.UserId);
                cancelBidsCmd.Parameters.AddWithValue("@reason", reason);
                cancelBidsCmd.Parameters.AddWithValue("@sid", sellerId);
                cancelBidsCmd.ExecuteNonQuery();
            }

            string freezeNote = permanentRevoke
                ? "Satıcı yetkisi kalıcı geri alındığı için IBAN ödemesi donduruldu."
                : "Satıcı hesabı askıya alındığı için IBAN ödemesi donduruldu.";

            using (var freezeCmd = new NpgsqlCommand(@"
                UPDATE seller_payouts
                SET status = 'FROZEN_SUSPENDED',
                    note = COALESCE(note || ' | ', '') || @fnote
                WHERE seller_id = @sid AND status = 'PENDING'", conn, tr))
            {
                freezeCmd.Parameters.AddWithValue("@fnote", freezeNote);
                freezeCmd.Parameters.AddWithValue("@sid", sellerId);
                freezeCmd.ExecuteNonQuery();
            }

            using (var pauseShipCmd = new NpgsqlCommand(@"
                UPDATE orders o
                SET shipping_timer_paused = TRUE,
                    shipping_paused_at = CURRENT_TIMESTAMP
                WHERE o.shipping_timer_paused = FALSE
                  AND o.status NOT ILIKE '%Teslim%'
                  AND o.status NOT ILIKE '%İptal%'
                  AND o.status NOT ILIKE '%İade%'
                  AND EXISTS (
                      SELECT 1 FROM order_items oi
                      JOIN products p ON p.product_id = oi.product_id
                      WHERE oi.order_id = o.order_id AND p.seller_id = @sid
                  )", conn, tr))
            {
                pauseShipCmd.Parameters.AddWithValue("@sid", sellerId);
                pauseShipCmd.ExecuteNonQuery();
            }
        }

        private void RestoreSellerSanctionEffects(NpgsqlConnection conn, NpgsqlTransaction tr, int sellerId)
        {
            using (var unhideCmd = new NpgsqlCommand(@"
                UPDATE products
                SET is_hidden_by_moderation = FALSE,
                    stock = CASE WHEN sale_type <> 'auction' AND stock = 0 THEN 1 ELSE stock END
                WHERE seller_id = @sid AND is_hidden_by_moderation = TRUE", conn, tr))
            {
                unhideCmd.Parameters.AddWithValue("@sid", sellerId);
                unhideCmd.ExecuteNonQuery();
            }

            using (var resumeShipCmd = new NpgsqlCommand(@"
                UPDATE orders o
                SET shipping_timer_paused = FALSE,
                    shipping_paused_at = NULL
                WHERE o.shipping_timer_paused = TRUE
                  AND EXISTS (
                      SELECT 1 FROM order_items oi
                      JOIN products p ON p.product_id = oi.product_id
                      WHERE oi.order_id = o.order_id AND p.seller_id = @sid
                  )", conn, tr))
            {
                resumeShipCmd.Parameters.AddWithValue("@sid", sellerId);
                resumeShipCmd.ExecuteNonQuery();
            }
        }

        private void btnVerifyIban_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvFlaggedUsers);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string iban = row.Cells["IBAN"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(iban) || iban == "-")
            {
                MessageBox.Show("Seçili kullanıcının kayıtlı bir IBAN numarası bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE users SET iban_status = 'APPROVED' WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                NotificationService.Send(id, "Sistem", "IBAN Doğrulaması Onaylandı",
                    $"IBAN bilginiz ({iban}) Muhasebe Admini tarafından onaylandı. Hak ediş ödemeleriniz aktif edildi.", "Profile", id);
                WriteAuditLog("Satıcı IBAN Onayı", $"Kullanıcı ID: {id} | IBAN: {iban}");
                MessageBox.Show("Satıcı IBAN bilgisi onaylandı. Hakediş ödemeleri artık bu IBAN'a yapılabilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersAndSellersGovernance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("IBAN onay hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnToggleSuspend_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvFlaggedUsers);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            if (id == CurrentUser.UserId)
            {
                MessageBox.Show("Kendi hesabınızı askıya alamazsınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = row.Cells["Rol"].Value?.ToString();
            bool suspend = role != "Banned";
            string reason = PromptInput(suspend ? "Hesabı askıya alma gerekçesi:" : "Askıyı kaldırma açıklaması:");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@role", suspend ? "Banned" : "User");
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    if (suspend)
                    {
                        ApplySellerSanctionEffects(conn, tr, id, reason, permanentRevoke: false);
                    }
                    else
                    {
                        RestoreSellerSanctionEffects(conn, tr, id);
                    }

                    tr.Commit();
                }

                WriteAuditLog(suspend ? "Hesap Askıya Alma" : "Hesap Askısı Kaldırma", $"Kullanıcı ID: {id} | Gerekçe: {reason}");
                MessageBox.Show(suspend
                    ? "Hesap askıya alındı: ilanlar gizlendi, teklif/kilitler iptal edildi, kazançlar donduruldu, kargo sayacı durduruldu ve teklifli müzayedeler Müzayede Admini kararına bırakıldı."
                    : "Hesap askısı kaldırıldı ve kargo sayacı/ilanlar güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersAndSellersGovernance();
                LoadAllUsers();
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRevokeSeller_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvFlaggedUsers);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = row.Cells["Mağaza Durumu"].Value?.ToString();
            if (status != "Approved")
            {
                MessageBox.Show("Yalnızca onaylı bir mağazanın satıcı yetkisi geri alınabilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = PromptInput("Satıcı yetkisini kalıcı geri alma gerekçesi (90 gün bekleme süresi başlar):");
            if (string.IsNullOrWhiteSpace(reason)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand(@"
                        UPDATE users 
                        SET seller_status = 'Revoked',
                            role = CASE WHEN role = 'seller' THEN 'User' ELSE role END,
                            seller_revoked_at = CURRENT_TIMESTAMP,
                            seller_reapply_override = FALSE
                        WHERE user_id = @id", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    ApplySellerSanctionEffects(conn, tr, id, reason, permanentRevoke: true);

                    tr.Commit();
                }

                NotificationService.Send(id, "Sistem", "Satıcı Yetkiniz Geri Alındı",
                    $"Gerekçe: {reason}. İlanlarınız gizlendi, bekleyen teklif/kilitler iptal edildi, kargo sayacı durduruldu ve kazançlarınız donduruldu. 90 gün dolmadan veya Ana Admin özel izni olmadan yeniden başvuramazsınız.", "Profile", id);
                WriteAuditLog("Satıcı Yetkisi Geri Alma (90 Gün Kuralı)", $"Kullanıcı ID: {id} | Gerekçe: {reason}");
                MessageBox.Show("Satıcı yetkisi kalıcı geri alındı; ilanlar gizlendi, teklif/kilitler iptal edildi, kargo sayacı durduruldu ve kazançlar donduruldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersAndSellersGovernance();
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestrictBuyer_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "ModerationAdmin" && CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Alıcı uyarma ve teklif/Hemen Al kısıtlama yetkisi Moderasyon Admini veya Ana Admin'e aittir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = GetSelectedRow(dgvFlaggedUsers);
            if (row == null) return;

            int userId = Convert.ToInt32(row.Cells["ID"].Value);
            string fullName = row.Cells["Ad Soyad"].Value?.ToString() ?? $"ID:{userId}";

            using (Form dlg = new Form()
            {
                Width = 440,
                Height = 255,
                Text = $"Alıcı Moderasyonu — {fullName}",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                CheckBox chkWarn = new CheckBox() { Left = 16, Top = 14, Width = 390, Text = "Resmi Uyarı Ver (Uyarı sayacı +1 & bildirim)", Checked = true };
                CheckBox chkRestrictBid = new CheckBox() { Left = 16, Top = 42, Width = 390, Text = "Müzayede Teklif (Pey) Yetkisini Kısıtla" };
                CheckBox chkRestrictBuy = new CheckBox() { Left = 16, Top = 70, Width = 390, Text = "Hemen Al Yetkisini Kısıtla" };
                Label lblReason = new Label() { Left = 16, Top = 102, Width = 390, Text = "Moderasyon Gerekçesi:" };
                TextBox txtReason = new TextBox() { Left = 16, Top = 124, Width = 392 };
                Button btnOk = new Button() { Text = "Uygula", Left = 308, Top = 166, Width = 100, DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { chkWarn, chkRestrictBid, chkRestrictBuy, lblReason, txtReason, btnOk });
                dlg.AcceptButton = btnOk;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string reason = txtReason.Text.Trim();
                if (string.IsNullOrWhiteSpace(reason))
                {
                    MessageBox.Show("Lütfen bir gerekçe girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var conn = DbHelper.GetConnection())
                    using (var tr = conn.BeginTransaction())
                    {
                        using (var cmd = new NpgsqlCommand(@"
                            UPDATE users
                            SET warning_count = COALESCE(warning_count, 0) + @wInc,
                                bid_restricted = CASE WHEN @rBid THEN TRUE ELSE bid_restricted END,
                                buy_restricted = CASE WHEN @rBuy THEN TRUE ELSE buy_restricted END,
                                restriction_reason = @reason
                            WHERE user_id = @uid", conn, tr))
                        {
                            cmd.Parameters.AddWithValue("@wInc", chkWarn.Checked ? 1 : 0);
                            cmd.Parameters.AddWithValue("@rBid", chkRestrictBid.Checked);
                            cmd.Parameters.AddWithValue("@rBuy", chkRestrictBuy.Checked);
                            cmd.Parameters.AddWithValue("@reason", reason);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.ExecuteNonQuery();
                        }

                        string summary = $"Gerekçe: {reason}";
                        if (chkRestrictBid.Checked) summary += " | Teklif yetkisi kısıtlandı.";
                        if (chkRestrictBuy.Checked) summary += " | Hemen Al yetkisi kısıtlandı.";

                        NotificationService.Send(conn, tr, userId, "Moderasyon",
                            chkWarn.Checked ? "Hesabınıza Moderasyon Uyarısı Verildi" : "Hesabınızda Kısıtlama Uygulandı",
                            summary, "Profile", userId);

                        tr.Commit();
                    }

                    WriteAuditLog("Alıcı Uyarı / Kısıtlama", $"Kullanıcı: {fullName} (ID:{userId}) | Uyarı:{chkWarn.Checked} | TeklifKısıt:{chkRestrictBid.Checked} | HemenAlKısıt:{chkRestrictBuy.Checked} | Gerekçe: {reason}");
                    MessageBox.Show("Alıcı moderasyon işlemi uygulandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsersAndSellersGovernance();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Moderasyon hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGrantReapply_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("90 gün bekleme istisnası yalnızca Ana Admin tarafından verilebilir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = GetSelectedRow(dgvFlaggedUsers);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE users SET seller_reapply_override = TRUE WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                NotificationService.Send(id, "Sistem", "Yeniden Mağaza Başvurusu İzni Tanımlandı",
                    "Ana Admin tarafından 90 gün bekleme süresi istisnası tanımlandı. Profil ekranından yeniden mağaza başvurusu yapabilirsiniz.", "Profile", id);
                WriteAuditLog("90 Gün Yeniden Başvuru İstisnası", $"Kullanıcı ID: {id}");
                MessageBox.Show("Kullanıcıya 90 gün bekleme süresi dolmadan yeniden başvurma izni tanımlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsersAndSellersGovernance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 6. ADMIN & ROL YÖNETİMİ ----------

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
                WHERE COALESCE(is_deleted, FALSE) = FALSE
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

            var row = GetSelectedRow(dgvAdmins);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            if (id == CurrentUser.UserId)
            {
                MessageBox.Show("Kendi yöneticilik rolünüzü değiştiremezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetMail = row.Cells["E-posta"].Value?.ToString() ?? $"ID:{id}";
            string newRole = GetSelectedRoleCode();

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@role", newRole);
                    cmd.Parameters.AddWithValue("@id", id);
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
            var row = GetSelectedRow(dgvAdmins);
            if (row == null) return;

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            if (id == CurrentUser.UserId)
            {
                MessageBox.Show("Kendi hesabınızı askıya alamaz veya yetkinizi alamazsınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentRole = row.Cells["Sistem Rolü"].Value?.ToString() ?? "";
            string targetMail = row.Cells["E-posta"].Value?.ToString() ?? $"ID:{id}";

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
                using (var tr = conn.BeginTransaction())
                {
                    using (var cmd = new NpgsqlCommand("UPDATE users SET role = @role WHERE user_id = @id", conn, tr))
                    {
                        cmd.Parameters.AddWithValue("@role", targetRole);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    if (targetRole == "Banned")
                    {
                        ApplySellerSanctionEffects(conn, tr, id, "Yönetim paneli üzerinden hesap askıya alındı.", permanentRevoke: false);
                    }

                    tr.Commit();
                }

                WriteAuditLog(isAdmin ? "Yönetici Yetkisi Alma" : "Kullanıcı Hesabı Askıya Alma", $"{targetMail} ({currentRole} -> {targetRole})");
                MessageBox.Show(isAdmin
                    ? "Yönetici yetkisi geri alındı."
                    : "Kullanıcı hesabı askıya alındı ve satıcı/kargo/kazanç/teklif yaptırımları uygulandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllUsers();
                LoadUsersAndSellersGovernance();
                LoadActiveAuctions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 7. SİSTEM PARAMETRELERİ ----------

        private void LoadSystemParams()
        {
            string sql = @"
                SELECT param_key AS ""Parametre Anahtarı"",
                       param_value AS ""Değer"",
                       description AS ""Açıklama"",
                       updated_at AS ""Son Güncelleme""
                FROM system_parameters
                ORDER BY param_key";
            FillGrid(dgvSystemParams, sql);
        }

        private void btnSaveParam_Click(object sender, EventArgs e)
        {
            if (CurrentUser.Role != "SuperAdmin")
            {
                MessageBox.Show("Sistem parametrelerini yalnızca Ana Admin değiştirebilir.", "Yetki Engeli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = GetSelectedRow(dgvSystemParams);
            if (row == null) return;

            string key = row.Cells["Parametre Anahtarı"].Value?.ToString() ?? "";
            string oldVal = row.Cells["Değer"].Value?.ToString() ?? "";
            string newVal = txtParamNewValue.Text.Trim();

            if (string.IsNullOrEmpty(newVal))
            {
                MessageBox.Show("Lütfen yeni değeri girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE system_parameters SET param_value = @val, updated_by = @uid, updated_at = CURRENT_TIMESTAMP WHERE param_key = @key", conn))
                {
                    cmd.Parameters.AddWithValue("@val", newVal);
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@key", key);
                    cmd.ExecuteNonQuery();
                }

                WriteAuditLog("Sistem Parametresi Güncelleme", $"{key}: {oldVal} -> {newVal}");
                txtParamNewValue.Clear();
                MessageBox.Show("Parametre güncellendi ve denetim kaydına işlendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadSystemParams();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Parametre güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 8. DENETİM KAYITLARI & YARDIMCILAR ----------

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
            if (grid == null) return;
            _isLoadingGrid = true;
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                    if (grid.Rows.Count > 0)
                    {
                        grid.Rows[0].Selected = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingGrid = false;
            }
        }

        private DataGridViewRow GetSelectedRowSilent(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return null;
            if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0];
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0) return grid.CurrentRow;
            return null;
        }

        private DataGridViewRow GetSelectedRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("Listede işlem yapılacak kayıt bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            var row = GetSelectedRowSilent(grid);
            if (row == null)
            {
                MessageBox.Show("Lütfen listeden bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return row;
        }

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