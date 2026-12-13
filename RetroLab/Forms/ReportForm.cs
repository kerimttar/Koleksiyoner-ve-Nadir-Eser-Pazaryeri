using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class ReportForm : Form
    {
        private readonly string _presetTargetType;
        private readonly int? _presetTargetId;
        private readonly string _presetSummary;

        public ReportForm() : this(null, null, null) { }

        public ReportForm(string targetType, int? targetId, string targetSummary)
        {
            _presetTargetType = targetType;
            _presetTargetId = targetId;
            _presetSummary = targetSummary;
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            cmbTargetType.Items.Clear();
            cmbTargetType.Items.Add("İlan / Ürün (PRODUCT)");
            cmbTargetType.Items.Add("Mağaza Yorumu (REVIEW)");
            cmbTargetType.Items.Add("Mesaj İçeriği (MESSAGE)");
            cmbTargetType.Items.Add("Kullanıcı / Satıcı Hesabı (USER)");

            cmbReason.Items.Clear();
            cmbReason.Items.Add("Sahte / Replika Eser veya Yanıltıcı Sertifika");
            cmbReason.Items.Add("Hakaret, Küfür veya Taciz İçerikli İfade");
            cmbReason.Items.Add("Platform Dışı Ödeme / Dolandırıcılık Girişimi");
            cmbReason.Items.Add("Yasaklı Ürün veya Telif İhlali");
            cmbReason.Items.Add("Sahte Yorum / Manipülasyon");
            cmbReason.Items.Add("Diğer Kural İhlali");
            cmbReason.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(_presetTargetType))
            {
                switch (_presetTargetType.ToUpperInvariant())
                {
                    case "PRODUCT": cmbTargetType.SelectedIndex = 0; break;
                    case "REVIEW": cmbTargetType.SelectedIndex = 1; break;
                    case "MESSAGE": cmbTargetType.SelectedIndex = 2; break;
                    default: cmbTargetType.SelectedIndex = 3; break;
                }
                cmbTargetType.Enabled = false;
            }
            else
            {
                cmbTargetType.SelectedIndex = 0;
            }

            if (_presetTargetId.HasValue)
            {
                txtTargetId.Text = _presetTargetId.Value.ToString();
                txtTargetId.ReadOnly = true;
            }

            if (!string.IsNullOrEmpty(_presetSummary))
            {
                lblTargetSummary.Text = "Şikayet Edilen Hedef: " + _presetSummary;
            }
        }

        private string GetTargetTypeCode()
        {
            switch (cmbTargetType.SelectedIndex)
            {
                case 0: return "PRODUCT";
                case 1: return "REVIEW";
                case 2: return "MESSAGE";
                default: return "USER";
            }
        }

        private void btnSelectEvidence_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Kanıt Dosyası / Ekran Görüntüsü Seçin";
                ofd.Filter = "Görsel veya Belge|*.png;*.jpg;*.jpeg;*.pdf;*.txt|Tüm Dosyalar|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(ofd.FileName);
                    txtEvidence.Text = $"Dosya Kanıtı: {fileName} ({ofd.FileName})";
                }
            }
        }

        private void btnSubmitReport_Click(object sender, EventArgs e)
        {
            if (CurrentUser.UserId <= 0 || CurrentUser.Role == "Guest")
            {
                MessageBox.Show("Şikayet oluşturmak için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtTargetId.Text.Trim(), out int targetId) || targetId <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir Hedef ID (İlan/Kullanıcı/Yorum/Mesaj No) girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string desc = txtDescription.Text.Trim();
            if (desc.Length < 10)
            {
                MessageBox.Show("Lütfen şikayet açıklamasını en az 10 karakter olarak detaylandırın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string targetCode = GetTargetTypeCode();
            string reason = cmbReason.SelectedItem?.ToString() ?? "Diğer Kural İhlali";
            string evidence = string.IsNullOrWhiteSpace(txtEvidence.Text) ? "Kanıt dosyası eklenmedi" : txtEvidence.Text.Trim();
            string summary = string.IsNullOrEmpty(_presetSummary) ? $"{targetCode} #{targetId}" : _presetSummary;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var trans = conn.BeginTransaction())
                {
                    int reportId;
                    using (var cmd = new NpgsqlCommand(@"
                        INSERT INTO reports (reporter_id, target_type, target_id, target_summary, reason_category, description, evidence_note, status)
                        VALUES (@rep, @ttype, @tid, @sum, @rcat, @desc, @evid, 'OPEN')
                        RETURNING report_id", conn, trans))
                    {
                        cmd.Parameters.AddWithValue("@rep", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@ttype", targetCode);
                        cmd.Parameters.AddWithValue("@tid", targetId);
                        cmd.Parameters.AddWithValue("@sum", summary);
                        cmd.Parameters.AddWithValue("@rcat", reason);
                        cmd.Parameters.AddWithValue("@desc", desc);
                        cmd.Parameters.AddWithValue("@evid", evidence);
                        reportId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    var modIds = new List<int>();
                    using (var modCmd = new NpgsqlCommand("SELECT user_id FROM users WHERE role IN ('ModerationAdmin', 'SuperAdmin') AND COALESCE(is_deleted, FALSE) = FALSE", conn, trans))
                    using (var dr = modCmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            modIds.Add(dr.GetInt32(0));
                        }
                    }

                    foreach (int mid in modIds)
                    {
                        NotificationService.Send(conn, trans, mid, "Moderasyon", "Yeni Şikayet Kaydı Açıldı",
                            $"{CurrentUser.FullName}, '{summary}' ({reason}) için #{reportId} numaralı şikayet oluşturdu.",
                            "AdminPanel", reportId);
                    }

                    trans.Commit();
                }

                MessageBox.Show("Şikayetiniz ve kanıt bilginiz Moderasyon ekibine iletildi. İnceleme sonucu bildirim olarak paylaşılacaktır.",
                    "Şikayet Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şikayet kaydedilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}