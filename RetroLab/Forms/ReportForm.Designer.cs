namespace RetroLab.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTargetSummary = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbTargetType = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
            this.txtTargetId = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblEvidence = new System.Windows.Forms.Label();
            this.txtEvidence = new System.Windows.Forms.TextBox();
            this.btnSelectEvidence = new System.Windows.Forms.Button();
            this.btnSubmitReport = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Text = "Kural İhlali & Kanıtlı Şikayet Bildirimi";

            this.lblTargetSummary.AutoSize = true;
            this.lblTargetSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTargetSummary.ForeColor = System.Drawing.Color.DimGray;
            this.lblTargetSummary.Location = new System.Drawing.Point(20, 46);
            this.lblTargetSummary.Text = "Şikayet Edilen Hedef: Genel Bildirim";

            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblType.Location = new System.Drawing.Point(20, 78);
            this.lblType.Text = "Şikayet Türü:";

            this.cmbTargetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbTargetType.Location = new System.Drawing.Point(20, 100);
            this.cmbTargetType.Size = new System.Drawing.Size(270, 25);

            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblId.Location = new System.Drawing.Point(306, 78);
            this.lblId.Text = "Hedef Kayıt No (ID):";

            this.txtTargetId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTargetId.Location = new System.Drawing.Point(306, 100);
            this.txtTargetId.Size = new System.Drawing.Size(174, 25);

            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReason.Location = new System.Drawing.Point(20, 138);
            this.lblReason.Text = "Şikayet Gerekçesi:";

            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbReason.Location = new System.Drawing.Point(20, 160);
            this.cmbReason.Size = new System.Drawing.Size(460, 25);

            this.lblDesc.AutoSize = true;
            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDesc.Location = new System.Drawing.Point(20, 198);
            this.lblDesc.Text = "Detaylı Açıklama:";

            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDescription.Location = new System.Drawing.Point(20, 220);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(460, 100);

            this.lblEvidence.AutoSize = true;
            this.lblEvidence.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEvidence.Location = new System.Drawing.Point(20, 332);
            this.lblEvidence.Text = "Kanıt (Ekran Görüntüsü / Mesaj Alıntısı / Belge):";

            this.txtEvidence.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEvidence.Location = new System.Drawing.Point(20, 354);
            this.txtEvidence.Size = new System.Drawing.Size(340, 25);

            this.btnSelectEvidence.BackColor = System.Drawing.Color.FromArgb(57, 62, 70);
            this.btnSelectEvidence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectEvidence.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectEvidence.ForeColor = System.Drawing.Color.White;
            this.btnSelectEvidence.Location = new System.Drawing.Point(368, 353);
            this.btnSelectEvidence.Size = new System.Drawing.Size(112, 27);
            this.btnSelectEvidence.Text = "Dosya Seç...";
            this.btnSelectEvidence.Click += new System.EventHandler(this.btnSelectEvidence_Click);

            this.btnSubmitReport.BackColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.btnSubmitReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmitReport.ForeColor = System.Drawing.Color.White;
            this.btnSubmitReport.Location = new System.Drawing.Point(20, 396);
            this.btnSubmitReport.Size = new System.Drawing.Size(460, 42);
            this.btnSubmitReport.Text = "Şikayeti Moderasyona Gönder";
            this.btnSubmitReport.Click += new System.EventHandler(this.btnSubmitReport_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(502, 456);
            this.Controls.Add(this.btnSubmitReport);
            this.Controls.Add(this.btnSelectEvidence);
            this.Controls.Add(this.txtEvidence);
            this.Controls.Add(this.lblEvidence);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.txtTargetId);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.cmbTargetType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.lblTargetSummary);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Şikayet Bildirimi";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTargetSummary;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbTargetType;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtTargetId;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblEvidence;
        private System.Windows.Forms.TextBox txtEvidence;
        private System.Windows.Forms.Button btnSelectEvidence;
        private System.Windows.Forms.Button btnSubmitReport;
    }
}