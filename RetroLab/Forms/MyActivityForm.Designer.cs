namespace RetroLab.Forms
{
    partial class MyActivityForm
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
            System.Windows.Forms.DataGridViewCellStyle gridHeader = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvBids = new System.Windows.Forms.DataGridView();
            this.btnConfirmDelivery = new System.Windows.Forms.Button();
            this.btnOpenDispute = new System.Windows.Forms.Button();
            this.btnRateSeller = new System.Windows.Forms.Button();
            this.btnGoToProduct = new System.Windows.Forms.Button();
            this.pnlTopBar.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBids)).BeginInit();
            this.SuspendLayout();

            gridHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            gridHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            gridHeader.ForeColor = System.Drawing.Color.White;

            // pnlTopBar
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.lblTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(980, 60);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Hesabım - Siparişlerim, Tekliflerim ve Müzayedelerim";

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(855, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(108, 38);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(16, 74);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(948, 370);

            // tabPage1
            this.tabPage1.Controls.Add(this.dgvOrders);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(940, 341);
            this.tabPage1.Text = "Geçmiş Siparişlerim";

            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvOrders.ColumnHeadersHeight = 34;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(940, 341);

            // tabPage2
            this.tabPage2.Controls.Add(this.dgvOffers);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(940, 341);
            this.tabPage2.Text = "Pazarlık Tekliflerim";

            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffers.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvOffers.ColumnHeadersHeight = 34;
            this.dgvOffers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOffers.EnableHeadersVisualStyles = false;
            this.dgvOffers.Location = new System.Drawing.Point(0, 0);
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersVisible = false;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(940, 341);

            // tabPage3
            this.tabPage3.Controls.Add(this.dgvBids);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(940, 341);
            this.tabPage3.Text = "Müzayede Tekliflerim";

            this.dgvBids.AllowUserToAddRows = false;
            this.dgvBids.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBids.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvBids.ColumnHeadersHeight = 34;
            this.dgvBids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBids.EnableHeadersVisualStyles = false;
            this.dgvBids.Location = new System.Drawing.Point(0, 0);
            this.dgvBids.Name = "dgvBids";
            this.dgvBids.ReadOnly = true;
            this.dgvBids.RowHeadersVisible = false;
            this.dgvBids.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBids.Size = new System.Drawing.Size(940, 341);

            // btnConfirmDelivery
            this.btnConfirmDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnConfirmDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmDelivery.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConfirmDelivery.ForeColor = System.Drawing.Color.White;
            this.btnConfirmDelivery.Location = new System.Drawing.Point(16, 456);
            this.btnConfirmDelivery.Name = "btnConfirmDelivery";
            this.btnConfirmDelivery.Size = new System.Drawing.Size(175, 42);
            this.btnConfirmDelivery.Text = "Siparişi Teslim Aldım";
            this.btnConfirmDelivery.UseVisualStyleBackColor = false;

            // btnOpenDispute
            this.btnOpenDispute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnOpenDispute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenDispute.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOpenDispute.ForeColor = System.Drawing.Color.White;
            this.btnOpenDispute.Location = new System.Drawing.Point(202, 456);
            this.btnOpenDispute.Name = "btnOpenDispute";
            this.btnOpenDispute.Size = new System.Drawing.Size(195, 42);
            this.btnOpenDispute.Text = "İade / Anlaşmazlık Aç";
            this.btnOpenDispute.UseVisualStyleBackColor = false;

            // btnRateSeller
            this.btnRateSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnRateSeller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRateSeller.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRateSeller.ForeColor = System.Drawing.Color.White;
            this.btnRateSeller.Location = new System.Drawing.Point(408, 456);
            this.btnRateSeller.Name = "btnRateSeller";
            this.btnRateSeller.Size = new System.Drawing.Size(185, 42);
            this.btnRateSeller.Text = "Satıcıyı Puanla / Yorumla";
            this.btnRateSeller.UseVisualStyleBackColor = false;

            // btnGoToProduct
            this.btnGoToProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(158)))), ((int)(((byte)(46)))));
            this.btnGoToProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGoToProduct.ForeColor = System.Drawing.Color.Black;
            this.btnGoToProduct.Location = new System.Drawing.Point(784, 456);
            this.btnGoToProduct.Name = "btnGoToProduct";
            this.btnGoToProduct.Size = new System.Drawing.Size(180, 42);
            this.btnGoToProduct.Text = "Seçili Ürüne Git";
            this.btnGoToProduct.UseVisualStyleBackColor = false;
            this.btnGoToProduct.Click += new System.EventHandler(this.btnGoToProduct_Click);

            // MyActivityForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(980, 514);
            this.Controls.Add(this.btnGoToProduct);
            this.Controls.Add(this.btnRateSeller);
            this.Controls.Add(this.btnOpenDispute);
            this.Controls.Add(this.btnConfirmDelivery);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "MyActivityForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Siparişlerim & Tekliflerim";
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBids)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridView dgvOffers;
        private System.Windows.Forms.DataGridView dgvBids;
        private System.Windows.Forms.Button btnConfirmDelivery;
        private System.Windows.Forms.Button btnOpenDispute;
        private System.Windows.Forms.Button btnRateSeller;
        private System.Windows.Forms.Button btnGoToProduct;
    }
}