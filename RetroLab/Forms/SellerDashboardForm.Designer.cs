namespace RetroLab.Forms
{
    partial class SellerDashboardForm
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnBackHome = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnEarningsReport = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvMyProducts = new System.Windows.Forms.DataGridView();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            this.btnAcceptReserve = new System.Windows.Forms.Button();
            this.btnRejectReserve = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.btnAcceptOffer = new System.Windows.Forms.Button();
            this.btnRejectOffer = new System.Windows.Forms.Button();
            this.pnlTopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.btnBackHome);
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.btnEarningsReport);
            this.pnlTopBar.Controls.Add(this.lblTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1240, 62);
            this.pnlTopBar.TabIndex = 10;
            // 
            // btnBackHome
            // 
            this.btnBackHome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBackHome.Location = new System.Drawing.Point(1116, 13);
            this.btnBackHome.Name = "btnBackHome";
            this.btnBackHome.Size = new System.Drawing.Size(108, 36);
            this.btnBackHome.TabIndex = 0;
            this.btnBackHome.Text = "Vitrine Dön";
            this.btnBackHome.UseVisualStyleBackColor = true;
            this.btnBackHome.Click += new System.EventHandler(this.btnBackHome_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(1008, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 36);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnEarningsReport
            // 
            this.btnEarningsReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEarningsReport.Location = new System.Drawing.Point(813, 13);
            this.btnEarningsReport.Name = "btnEarningsReport";
            this.btnEarningsReport.Size = new System.Drawing.Size(187, 36);
            this.btnEarningsReport.TabIndex = 2;
            this.btnEarningsReport.Text = "Kazanç ve Komisyon Özeti";
            this.btnEarningsReport.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(16, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(81, 16);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Satıcı Paneli";
            // 
            // dgvMyProducts
            // 
            this.dgvMyProducts.AllowUserToAddRows = false;
            this.dgvMyProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyProducts.ColumnHeadersHeight = 34;
            this.dgvMyProducts.Location = new System.Drawing.Point(16, 74);
            this.dgvMyProducts.MultiSelect = false;
            this.dgvMyProducts.Name = "dgvMyProducts";
            this.dgvMyProducts.ReadOnly = true;
            this.dgvMyProducts.RowHeadersVisible = false;
            this.dgvMyProducts.RowHeadersWidth = 51;
            this.dgvMyProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyProducts.Size = new System.Drawing.Size(1208, 225);
            this.dgvMyProducts.TabIndex = 9;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Location = new System.Drawing.Point(16, 308);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(155, 36);
            this.btnAddProduct.TabIndex = 8;
            this.btnAddProduct.Text = "+ Yeni Ürün Ekle";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(180, 308);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(155, 36);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Seçili Ürünü Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.Location = new System.Drawing.Point(344, 308);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(175, 36);
            this.btnUpdateStock.TabIndex = 6;
            this.btnUpdateStock.Text = "Stok / Kargo Güncelle";
            this.btnUpdateStock.UseVisualStyleBackColor = true;
            // 
            // btnAcceptReserve
            // 
            this.btnAcceptReserve.Location = new System.Drawing.Point(805, 308);
            this.btnAcceptReserve.Name = "btnAcceptReserve";
            this.btnAcceptReserve.Size = new System.Drawing.Size(195, 36);
            this.btnAcceptReserve.TabIndex = 5;
            this.btnAcceptReserve.Text = "Rezerv Altı Teklifi Kabul Et";
            this.btnAcceptReserve.UseVisualStyleBackColor = true;
            // 
            // btnRejectReserve
            // 
            this.btnRejectReserve.Location = new System.Drawing.Point(1028, 308);
            this.btnRejectReserve.Name = "btnRejectReserve";
            this.btnRejectReserve.Size = new System.Drawing.Size(196, 36);
            this.btnRejectReserve.TabIndex = 4;
            this.btnRejectReserve.Text = "Rezerv Altı Teklifi Reddet";
            this.btnRejectReserve.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 360);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Gelen Pazarlık Teklifleri (En Fazla 3 Tur ve 24 Saat Rezerv)";
            // 
            // dgvOffers
            // 
            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffers.ColumnHeadersHeight = 34;
            this.dgvOffers.Location = new System.Drawing.Point(16, 385);
            this.dgvOffers.MultiSelect = false;
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersVisible = false;
            this.dgvOffers.RowHeadersWidth = 51;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(1208, 210);
            this.dgvOffers.TabIndex = 2;
            // 
            // btnAcceptOffer
            // 
            this.btnAcceptOffer.Location = new System.Drawing.Point(16, 601);
            this.btnAcceptOffer.Name = "btnAcceptOffer";
            this.btnAcceptOffer.Size = new System.Drawing.Size(218, 40);
            this.btnAcceptOffer.TabIndex = 1;
            this.btnAcceptOffer.Text = "Teklifi Onayla (Rezerve Et)";
            this.btnAcceptOffer.UseVisualStyleBackColor = true;
            this.btnAcceptOffer.Click += new System.EventHandler(this.btnAcceptOffer_Click);
            // 
            // btnRejectOffer
            // 
            this.btnRejectOffer.Location = new System.Drawing.Point(266, 601);
            this.btnRejectOffer.Name = "btnRejectOffer";
            this.btnRejectOffer.Size = new System.Drawing.Size(220, 40);
            this.btnRejectOffer.TabIndex = 0;
            this.btnRejectOffer.Text = "Karşı Teklif Gönder / Reddet";
            this.btnRejectOffer.UseVisualStyleBackColor = true;
            this.btnRejectOffer.Click += new System.EventHandler(this.btnRejectOffer_Click);
            // 
            // SellerDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 653);
            this.Controls.Add(this.btnRejectOffer);
            this.Controls.Add(this.btnAcceptOffer);
            this.Controls.Add(this.dgvOffers);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRejectReserve);
            this.Controls.Add(this.btnAcceptReserve);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAddProduct);
            this.Controls.Add(this.dgvMyProducts);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "SellerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Satıcı Yönetim Paneli";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SellerDashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.SellerDashboardForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnEarningsReport;
        private System.Windows.Forms.DataGridView dgvMyProducts;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBackHome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvOffers;
        private System.Windows.Forms.Button btnAcceptOffer;
        private System.Windows.Forms.Button btnRejectOffer;
        private System.Windows.Forms.Button btnUpdateStock;
        private System.Windows.Forms.Button btnAcceptReserve;
        private System.Windows.Forms.Button btnRejectReserve;
    }
}