namespace RetroLab.Forms
{
    partial class SellerFinanceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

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

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(16, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(500, 25);
            this.lblHeader.Text = "Satıcı Kazanç, Komisyon & İade Mahsubu Detayı (Ekran 17)";

            this.lblRatesInfo.AutoSize = true;
            this.lblRatesInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRatesInfo.ForeColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.lblRatesInfo.Location = new System.Drawing.Point(18, 44);
            this.lblRatesInfo.Name = "lblRatesInfo";
            this.lblRatesInfo.Size = new System.Drawing.Size(200, 15);
            this.lblRatesInfo.Text = "Komisyon oranları yükleniyor...";

            this.lblBalanceSummary.AutoSize = true;
            this.lblBalanceSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBalanceSummary.Location = new System.Drawing.Point(18, 68);
            this.lblBalanceSummary.Name = "lblBalanceSummary";
            this.lblBalanceSummary.Size = new System.Drawing.Size(180, 17);
            this.lblBalanceSummary.Text = "Bakiye hesaplanıyor...";

            this.lblFreezeWarning.AutoSize = true;
            this.lblFreezeWarning.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFreezeWarning.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.lblFreezeWarning.Location = new System.Drawing.Point(18, 92);
            this.lblFreezeWarning.Name = "lblFreezeWarning";
            this.lblFreezeWarning.Size = new System.Drawing.Size(100, 15);
            this.lblFreezeWarning.Visible = false;

            this.tabFinance.Controls.Add(this.tabOrders);
            this.tabFinance.Controls.Add(this.tabClawbacks);
            this.tabFinance.Controls.Add(this.tabPayouts);
            this.tabFinance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabFinance.Location = new System.Drawing.Point(16, 118);
            this.tabFinance.Name = "tabFinance";
            this.tabFinance.SelectedIndex = 0;
            this.tabFinance.Size = new System.Drawing.Size(960, 385);

            // tabOrders & dgvOrderEarnings
            this.tabOrders.Controls.Add(this.dgvOrderEarnings);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Text = "Sipariş & Komisyon Dökümü";

            this.dgvOrderEarnings.AllowUserToAddRows = false;
            this.dgvOrderEarnings.AllowUserToDeleteRows = false;
            this.dgvOrderEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderEarnings.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderEarnings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderEarnings.MultiSelect = false;
            this.dgvOrderEarnings.Name = "dgvOrderEarnings";
            this.dgvOrderEarnings.ReadOnly = true;
            this.dgvOrderEarnings.RowHeadersVisible = false;
            this.dgvOrderEarnings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // tabClawbacks & dgvClawbacks
            this.tabClawbacks.Controls.Add(this.dgvClawbacks);
            this.tabClawbacks.Name = "tabClawbacks";
            this.tabClawbacks.Text = "İade Mahsupları (Clawback)";

            this.dgvClawbacks.AllowUserToAddRows = false;
            this.dgvClawbacks.AllowUserToDeleteRows = false;
            this.dgvClawbacks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClawbacks.BackgroundColor = System.Drawing.Color.White;
            this.dgvClawbacks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClawbacks.MultiSelect = false;
            this.dgvClawbacks.Name = "dgvClawbacks";
            this.dgvClawbacks.ReadOnly = true;
            this.dgvClawbacks.RowHeadersVisible = false;
            this.dgvClawbacks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // tabPayouts & dgvPayouts
            this.tabPayouts.Controls.Add(this.dgvPayouts);
            this.tabPayouts.Name = "tabPayouts";
            this.tabPayouts.Text = "IBAN Ödeme & Dondurma Kayıtları";

            this.dgvPayouts.AllowUserToAddRows = false;
            this.dgvPayouts.AllowUserToDeleteRows = false;
            this.dgvPayouts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayouts.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayouts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayouts.MultiSelect = false;
            this.dgvPayouts.Name = "dgvPayouts";
            this.dgvPayouts.ReadOnly = true;
            this.dgvPayouts.RowHeadersVisible = false;
            this.dgvPayouts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.btnRequestPayout.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnRequestPayout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestPayout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRequestPayout.ForeColor = System.Drawing.Color.White;
            this.btnRequestPayout.Location = new System.Drawing.Point(16, 514);
            this.btnRequestPayout.Name = "btnRequestPayout";
            this.btnRequestPayout.Size = new System.Drawing.Size(240, 40);
            this.btnRequestPayout.Text = "IBAN'a Ödeme Talep Et";
            this.btnRequestPayout.Click += new System.EventHandler(this.btnRequestPayout_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(57, 62, 70);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(846, 514);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 40);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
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