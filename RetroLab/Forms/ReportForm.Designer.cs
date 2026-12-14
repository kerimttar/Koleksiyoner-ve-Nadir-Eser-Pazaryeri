namespace RetroLab.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(221, 16);
            this.lblTitle.TabIndex = 13;
            this.lblTitle.Text = "Kural İhlali ve Kanıtlı Şikayet Bildirimi";
            // 
            // lblTargetSummary
            // 
            this.lblTargetSummary.AutoSize = true;
            this.lblTargetSummary.Location = new System.Drawing.Point(20, 46);
            this.lblTargetSummary.Name = "lblTargetSummary";
            this.lblTargetSummary.Size = new System.Drawing.Size(222, 16);
            this.lblTargetSummary.TabIndex = 12;
            this.lblTargetSummary.Text = "Şikayet Edilen Hedef: Genel Bildirim";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(20, 78);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(85, 16);
            this.lblType.TabIndex = 11;
            this.lblType.Text = "Şikayet Türü:";
            // 
            // cmbTargetType
            // 
            this.cmbTargetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetType.FormattingEnabled = true;
            this.cmbTargetType.Location = new System.Drawing.Point(20, 100);
            this.cmbTargetType.Name = "cmbTargetType";
            this.cmbTargetType.Size = new System.Drawing.Size(270, 24);
            this.cmbTargetType.TabIndex = 10;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(306, 78);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(124, 16);
            this.lblId.TabIndex = 9;
            this.lblId.Text = "Hedef Kayıt No (ID):";
            // 
            // txtTargetId
            // 
            this.txtTargetId.Location = new System.Drawing.Point(306, 100);
            this.txtTargetId.Name = "txtTargetId";
            this.txtTargetId.Size = new System.Drawing.Size(174, 22);
            this.txtTargetId.TabIndex = 8;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(20, 138);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(120, 16);
            this.lblReason.TabIndex = 7;
            this.lblReason.Text = "Şikayet Gerekçesi:";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.FormattingEnabled = true;
            this.cmbReason.Location = new System.Drawing.Point(20, 160);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(460, 24);
            this.cmbReason.TabIndex = 6;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(20, 198);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(111, 16);
            this.lblDesc.TabIndex = 5;
            this.lblDesc.Text = "Detaylı Açıklama:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(20, 220);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(460, 100);
            this.txtDescription.TabIndex = 4;
            // 
            // lblEvidence
            // 
            this.lblEvidence.AutoSize = true;
            this.lblEvidence.Location = new System.Drawing.Point(20, 332);
            this.lblEvidence.Name = "lblEvidence";
            this.lblEvidence.Size = new System.Drawing.Size(282, 16);
            this.lblEvidence.TabIndex = 3;
            this.lblEvidence.Text = "Kanıt (Ekran Görüntüsü / Mesaj Alıntısı / Belge):";
            // 
            // txtEvidence
            // 
            this.txtEvidence.Location = new System.Drawing.Point(20, 354);
            this.txtEvidence.Name = "txtEvidence";
            this.txtEvidence.Size = new System.Drawing.Size(340, 22);
            this.txtEvidence.TabIndex = 2;
            // 
            // btnSelectEvidence
            // 
            this.btnSelectEvidence.Location = new System.Drawing.Point(368, 353);
            this.btnSelectEvidence.Name = "btnSelectEvidence";
            this.btnSelectEvidence.Size = new System.Drawing.Size(112, 27);
            this.btnSelectEvidence.TabIndex = 1;
            this.btnSelectEvidence.Text = "Dosya Seç...";
            this.btnSelectEvidence.UseVisualStyleBackColor = true;
            this.btnSelectEvidence.Click += new System.EventHandler(this.btnSelectEvidence_Click);
            // 
            // btnSubmitReport
            // 
            this.btnSubmitReport.Location = new System.Drawing.Point(20, 396);
            this.btnSubmitReport.Name = "btnSubmitReport";
            this.btnSubmitReport.Size = new System.Drawing.Size(460, 42);
            this.btnSubmitReport.TabIndex = 0;
            this.btnSubmitReport.Text = "Şikayeti Moderasyona Gönder";
            this.btnSubmitReport.UseVisualStyleBackColor = true;
            this.btnSubmitReport.Click += new System.EventHandler(this.btnSubmitReport_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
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
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Şikayet Bildirimi";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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