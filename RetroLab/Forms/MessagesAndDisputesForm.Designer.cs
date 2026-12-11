namespace RetroLab.Forms
{
    partial class MessagesAndDisputesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMessages;
        private System.Windows.Forms.TabPage tabDisputes;
        private System.Windows.Forms.DataGridView dgvMessages;
        private System.Windows.Forms.TextBox txtReceiverId;
        private System.Windows.Forms.Label lblReceiver;
        private System.Windows.Forms.TextBox txtMessageBody;
        private System.Windows.Forms.Button btnSendMessage;
        private System.Windows.Forms.DataGridView dgvDisputes;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.TextBox txtDisputeOrderId;
        private System.Windows.Forms.Label lblDisputeReason;
        private System.Windows.Forms.TextBox txtDisputeReason;
        private System.Windows.Forms.Button btnOpenDispute;
        private System.Windows.Forms.Button btnSellerReplyDispute;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMessages = new System.Windows.Forms.TabPage();
            this.btnSendMessage = new System.Windows.Forms.Button();
            this.txtMessageBody = new System.Windows.Forms.TextBox();
            this.txtReceiverId = new System.Windows.Forms.TextBox();
            this.lblReceiver = new System.Windows.Forms.Label();
            this.dgvMessages = new System.Windows.Forms.DataGridView();
            this.tabDisputes = new System.Windows.Forms.TabPage();
            this.btnSellerReplyDispute = new System.Windows.Forms.Button();
            this.btnOpenDispute = new System.Windows.Forms.Button();
            this.txtDisputeReason = new System.Windows.Forms.TextBox();
            this.lblDisputeReason = new System.Windows.Forms.Label();
            this.txtDisputeOrderId = new System.Windows.Forms.TextBox();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.dgvDisputes = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabMessages.SuspendLayout();
            this.tabDisputes.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabMessages);
            this.tabControl1.Controls.Add(this.tabDisputes);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(840, 470);

            // tabMessages
            this.tabMessages.Controls.Add(this.btnSendMessage);
            this.tabMessages.Controls.Add(this.txtMessageBody);
            this.tabMessages.Controls.Add(this.txtReceiverId);
            this.tabMessages.Controls.Add(this.lblReceiver);
            this.tabMessages.Controls.Add(this.dgvMessages);
            this.tabMessages.Location = new System.Drawing.Point(4, 24);
            this.tabMessages.Name = "tabMessages";
            this.tabMessages.Size = new System.Drawing.Size(832, 442);
            this.tabMessages.Text = "Alıcı - Satıcı Mesajları";

            // dgvMessages
            this.dgvMessages.AllowUserToAddRows = false;
            this.dgvMessages.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMessages.Location = new System.Drawing.Point(15, 15);
            this.dgvMessages.ReadOnly = true;
            this.dgvMessages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMessages.Size = new System.Drawing.Size(800, 320);

            // lblReceiver, txtReceiverId, txtMessageBody, btnSendMessage
            this.lblReceiver.AutoSize = true;
            this.lblReceiver.Location = new System.Drawing.Point(15, 352);
            this.lblReceiver.Text = "Alıcı Kullanıcı ID:";
            this.txtReceiverId.Location = new System.Drawing.Point(115, 349);
            this.txtReceiverId.Size = new System.Drawing.Size(70, 23);

            this.txtMessageBody.Location = new System.Drawing.Point(195, 349);
            this.txtMessageBody.Size = new System.Drawing.Size(490, 23);

            this.btnSendMessage.Location = new System.Drawing.Point(695, 347);
            this.btnSendMessage.Size = new System.Drawing.Size(120, 27);
            this.btnSendMessage.Text = "Mesaj Gönder";

            // tabDisputes
            this.tabDisputes.Controls.Add(this.btnSellerReplyDispute);
            this.tabDisputes.Controls.Add(this.btnOpenDispute);
            this.tabDisputes.Controls.Add(this.txtDisputeReason);
            this.tabDisputes.Controls.Add(this.lblDisputeReason);
            this.tabDisputes.Controls.Add(this.txtDisputeOrderId);
            this.tabDisputes.Controls.Add(this.lblOrderNo);
            this.tabDisputes.Controls.Add(this.dgvDisputes);
            this.tabDisputes.Location = new System.Drawing.Point(4, 24);
            this.tabDisputes.Name = "tabDisputes";
            this.tabDisputes.Size = new System.Drawing.Size(832, 442);
            this.tabDisputes.Text = "İade & Anlaşmazlık Talepleri (14 Gün Penceresi)";

            // dgvDisputes
            this.dgvDisputes.AllowUserToAddRows = false;
            this.dgvDisputes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDisputes.Location = new System.Drawing.Point(15, 15);
            this.dgvDisputes.ReadOnly = true;
            this.dgvDisputes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDisputes.Size = new System.Drawing.Size(800, 290);

            // lblOrderNo, txtDisputeOrderId, lblDisputeReason, txtDisputeReason, btnOpenDispute, btnSellerReplyDispute
            this.lblOrderNo.AutoSize = true;
            this.lblOrderNo.Location = new System.Drawing.Point(15, 322);
            this.lblOrderNo.Text = "Sipariş No:";
            this.txtDisputeOrderId.Location = new System.Drawing.Point(85, 319);
            this.txtDisputeOrderId.Size = new System.Drawing.Size(70, 23);

            this.lblDisputeReason.AutoSize = true;
            this.lblDisputeReason.Location = new System.Drawing.Point(170, 322);
            this.lblDisputeReason.Text = "Talep / Savunma Açıklaması:";
            this.txtDisputeReason.Location = new System.Drawing.Point(340, 319);
            this.txtDisputeReason.Size = new System.Drawing.Size(475, 23);

            this.btnOpenDispute.Location = new System.Drawing.Point(15, 360);
            this.btnOpenDispute.Size = new System.Drawing.Size(230, 32);
            this.btnOpenDispute.Text = "Alıcı: İade / Anlaşmazlık Talebi Aç";

            this.btnSellerReplyDispute.Location = new System.Drawing.Point(260, 360);
            this.btnSellerReplyDispute.Size = new System.Drawing.Size(260, 32);
            this.btnSellerReplyDispute.Text = "Satıcı: Seçili Talebe Savunma / Yanıt Yaz";

            // MessagesAndDisputesForm
            this.ClientSize = new System.Drawing.Size(864, 494);
            this.Controls.Add(this.tabControl1);
            this.Name = "MessagesAndDisputesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Mesajlar & İade / Anlaşmazlık Merkezi";
            this.tabControl1.ResumeLayout(false);
            this.tabMessages.ResumeLayout(false);
            this.tabMessages.PerformLayout();
            this.tabDisputes.ResumeLayout(false);
            this.tabDisputes.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}