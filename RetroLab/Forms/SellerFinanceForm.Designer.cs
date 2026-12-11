namespace RetroLab.Forms
{
    partial class SellerFinanceForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblRatesInfo = new System.Windows.Forms.Label();
            this.lblBalanceSummary = new System.Windows.Forms.Label();
            this.lblFreezeWarning = new System.Windows.Forms.Label();
            this.tabFinance = new System.Windows.Forms.TabControl();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.dgvOrderEarnings = new System.Windows.Forms.DataGridView();
            this.tabClawbacks = new System.Windows.Forms.TabPage();
            this.dgvClawbacks = new System.Windows.Forms.DataGridView();
            this.tabPayouts = new System.Windows.Forms.TabPage();
            this.dgvPayouts = new System.Windows.Forms.DataGridView();
            this.btnRequestPayout = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabFinance.SuspendLayout();
            this.tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderEarnings)).BeginInit();
            this.tabClawbacks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClawbacks)).BeginInit();
            this.tabPayouts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayouts)).BeginInit();
            this.SuspendLayout();

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(16, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Text = "Satıcı Kazanç, Komisyon & İade Mahsubu Detayı (Ekran 17)";

            // lblRatesInfo
            this.lblRatesInfo.AutoSize = true;
            this.lblRatesInfo.Location = new System.Drawing.Point(18, 44);
            this.lblRatesInfo.Name = "lblRatesInfo";
            this.lblRatesInfo.Text = "Komisyon oranları yükleniyor...";

            // lblBalanceSummary
            this.lblBalanceSummary.AutoSize = true;
            this.lblBalanceSummary.Location = new System.Drawing.Point(18, 68);
            this.lblBalanceSummary.Name = "lblBalanceSummary";
            this.lblBalanceSummary.Text = "Bakiye hesaplanıyor...";

            // lblFreezeWarning
            this.lblFreezeWarning.AutoSize = true;
            this.lblFreezeWarning.Location = new System.Drawing.Point(18, 92);
            this.lblFreezeWarning.Name = "lblFreezeWarning";
            this.lblFreezeWarning.Visible = false;

            // tabFinance
            this.tabFinance.Controls.Add(this.tabOrders);
            this.tabFinance.Controls.Add(this.tabClawbacks);
            this.tabFinance.Controls.Add(this.tabPayouts);
            this.tabFinance.Location = new System.Drawing.Point(16, 118);
            this.tabFinance.Name = "tabFinance";
            this.tabFinance.SelectedIndex = 0;
            this.tabFinance.Size = new System.Drawing.Size(960, 385);

            // tabOrders & dgvOrderEarnings
            this.tabOrders.Controls.Add(this.dgvOrderEarnings);
            this.tabOrders.Location = new System.Drawing.Point(4, 24);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Size = new System.Drawing.Size(952, 357);
            this.tabOrders.Text = "Sipariş & Komisyon Dökümü";
            this.tabOrders.UseVisualStyleBackColor = true;

            this.dgvOrderEarnings.AllowUserToAddRows = false;
            this.dgvOrderEarnings.AllowUserToDeleteRows = false;
            this.dgvOrderEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderEarnings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderEarnings.Location = new System.Drawing.Point(0, 0);
            this.dgvOrderEarnings.MultiSelect = false;
            this.dgvOrderEarnings.Name = "dgvOrderEarnings";
            this.dgvOrderEarnings.ReadOnly = true;
            this.dgvOrderEarnings.RowHeadersVisible = false;
            this.dgvOrderEarnings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderEarnings.Size = new System.Drawing.Size(952, 357);

            // tabClawbacks & dgvClawbacks
            this.tabClawbacks.Controls.Add(this.dgvClawbacks);
            this.tabClawbacks.Location = new System.Drawing.Point(4, 24);
            this.tabClawbacks.Name = "tabClawbacks";
            this.tabClawbacks.Size = new System.Drawing.Size(952, 357);
            this.tabClawbacks.Text = "İade Mahsupları (Clawback)";
            this.tabClawbacks.UseVisualStyleBackColor = true;

            this.dgvClawbacks.AllowUserToAddRows = false;
            this.dgvClawbacks.AllowUserToDeleteRows = false;
            this.dgvClawbacks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClawbacks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClawbacks.Location = new System.Drawing.Point(0, 0);
            this.dgvClawbacks.MultiSelect = false;
            this.dgvClawbacks.Name = "dgvClawbacks";
            this.dgvClawbacks.ReadOnly = true;
            this.dgvClawbacks.RowHeadersVisible = false;
            this.dgvClawbacks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClawbacks.Size = new System.Drawing.Size(952, 357);

            // tabPayouts & dgvPayouts
            this.tabPayouts.Controls.Add(this.dgvPayouts);
            this.tabPayouts.Location = new System.Drawing.Point(4, 24);
            this.tabPayouts.Name = "tabPayouts";
            this.tabPayouts.Size = new System.Drawing.Size(952, 357);
            this.tabPayouts.Text = "IBAN Ödeme & Dondurma Kayıtları";
            this.tabPayouts.UseVisualStyleBackColor = true;

            this.dgvPayouts.AllowUserToAddRows = false;
            this.dgvPayouts.AllowUserToDeleteRows = false;
            this.dgvPayouts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayouts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayouts.Location = new System.Drawing.Point(0, 0);
            this.dgvPayouts.MultiSelect = false;
            this.dgvPayouts.Name = "dgvPayouts";
            this.dgvPayouts.ReadOnly = true;
            this.dgvPayouts.RowHeadersVisible = false;
            this.dgvPayouts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayouts.Size = new System.Drawing.Size(952, 357);

            // btnRequestPayout
            this.btnRequestPayout.Location = new System.Drawing.Point(16, 514);
            this.btnRequestPayout.Name = "btnRequestPayout";
            this.btnRequestPayout.Size = new System.Drawing.Size(240, 40);
            this.btnRequestPayout.Text = "IBAN'a Ödeme Talep Et";
            this.btnRequestPayout.UseVisualStyleBackColor = true;
            this.btnRequestPayout.Click += new System.EventHandler(this.btnRequestPayout_Click);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(846, 514);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 40);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // SellerFinanceForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 568);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnRequestPayout);
            this.Controls.Add(this.tabFinance);
            this.Controls.Add(this.lblFreezeWarning);
            this.Controls.Add(this.lblBalanceSummary);
            this.Controls.Add(this.lblRatesInfo);
            this.Controls.Add(this.lblHeader);
            this.Name = "SellerFinanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Satıcı Kazanç, Komisyon & İade Mahsubu";
            this.Load += new System.EventHandler(this.SellerFinanceForm_Load);

            this.tabFinance.ResumeLayout(false);
            this.tabOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderEarnings)).EndInit();
            this.tabClawbacks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClawbacks)).EndInit();
            this.tabPayouts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayouts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblRatesInfo;
        private System.Windows.Forms.Label lblBalanceSummary;
        private System.Windows.Forms.Label lblFreezeWarning;
        private System.Windows.Forms.TabControl tabFinance;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.DataGridView dgvOrderEarnings;
        private System.Windows.Forms.TabPage tabClawbacks;
        private System.Windows.Forms.DataGridView dgvClawbacks;
        private System.Windows.Forms.TabPage tabPayouts;
        private System.Windows.Forms.DataGridView dgvPayouts;
        private System.Windows.Forms.Button btnRequestPayout;
        private System.Windows.Forms.Button btnRefresh;
    }
}