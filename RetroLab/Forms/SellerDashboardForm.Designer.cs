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
            System.Windows.Forms.DataGridViewCellStyle gridHeader = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnEarningsReport = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBackHome = new System.Windows.Forms.Button();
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

            gridHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            gridHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            gridHeader.ForeColor = System.Drawing.Color.White;

            // pnlTopBar
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.pnlTopBar.Controls.Add(this.btnBackHome);
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.btnEarningsReport);
            this.pnlTopBar.Controls.Add(this.lblTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1080, 62);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Satıcı Paneli";

            // btnEarningsReport
            this.btnEarningsReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEarningsReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(158)))), ((int)(((byte)(46)))));
            this.btnEarningsReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEarningsReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEarningsReport.ForeColor = System.Drawing.Color.Black;
            this.btnEarningsReport.Location = new System.Drawing.Point(675, 13);
            this.btnEarningsReport.Name = "btnEarningsReport";
            this.btnEarningsReport.Size = new System.Drawing.Size(165, 36);
            this.btnEarningsReport.Text = "Kazanç & Komisyon Özeti";
            this.btnEarningsReport.UseVisualStyleBackColor = false;

            // btnRefresh
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(848, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 36);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnBackHome
            this.btnBackHome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBackHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnBackHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackHome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBackHome.ForeColor = System.Drawing.Color.White;
            this.btnBackHome.Location = new System.Drawing.Point(956, 13);
            this.btnBackHome.Name = "btnBackHome";
            this.btnBackHome.Size = new System.Drawing.Size(108, 36);
            this.btnBackHome.Text = "Vitrine Dön";
            this.btnBackHome.UseVisualStyleBackColor = false;
            this.btnBackHome.Click += new System.EventHandler(this.btnBackHome_Click);

            // dgvMyProducts
            this.dgvMyProducts.AllowUserToAddRows = false;
            this.dgvMyProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyProducts.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvMyProducts.ColumnHeadersHeight = 34;
            this.dgvMyProducts.EnableHeadersVisualStyles = false;
            this.dgvMyProducts.Location = new System.Drawing.Point(16, 74);
            this.dgvMyProducts.MultiSelect = false;
            this.dgvMyProducts.Name = "dgvMyProducts";
            this.dgvMyProducts.ReadOnly = true;
            this.dgvMyProducts.RowHeadersVisible = false;
            this.dgvMyProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyProducts.Size = new System.Drawing.Size(1048, 225);

            // btnAddProduct
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(16, 308);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(155, 36);
            this.btnAddProduct.Text = "+ Yeni Ürün Ekle";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(180, 308);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(155, 36);
            this.btnDelete.Text = "Seçili Ürünü Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnUpdateStock
            this.btnUpdateStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnUpdateStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStock.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStock.Location = new System.Drawing.Point(344, 308);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(175, 36);
            this.btnUpdateStock.Text = "Stok / Kargo Güncelle";
            this.btnUpdateStock.UseVisualStyleBackColor = false;

            // btnAcceptReserve
            this.btnAcceptReserve.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnAcceptReserve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptReserve.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAcceptReserve.ForeColor = System.Drawing.Color.White;
            this.btnAcceptReserve.Location = new System.Drawing.Point(665, 308);
            this.btnAcceptReserve.Name = "btnAcceptReserve";
            this.btnAcceptReserve.Size = new System.Drawing.Size(195, 36);
            this.btnAcceptReserve.Text = "Rezerv Altı Teklifi Kabul Et";
            this.btnAcceptReserve.UseVisualStyleBackColor = false;

            // btnRejectReserve
            this.btnRejectReserve.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnRejectReserve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectReserve.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRejectReserve.ForeColor = System.Drawing.Color.White;
            this.btnRejectReserve.Location = new System.Drawing.Point(868, 308);
            this.btnRejectReserve.Name = "btnRejectReserve";
            this.btnRejectReserve.Size = new System.Drawing.Size(196, 36);
            this.btnRejectReserve.Text = "Rezerv Altı Teklifi Reddet";
            this.btnRejectReserve.UseVisualStyleBackColor = false;

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(16, 360);
            this.label1.Name = "label1";
            this.label1.Text = "Gelen Pazarlık Teklifleri (En Fazla 3 Tur & 24 Sa Rezerv)";

            // dgvOffers
            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffers.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvOffers.ColumnHeadersHeight = 34;
            this.dgvOffers.EnableHeadersVisualStyles = false;
            this.dgvOffers.Location = new System.Drawing.Point(16, 385);
            this.dgvOffers.MultiSelect = false;
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersVisible = false;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(1048, 175);

            // btnAcceptOffer
            this.btnAcceptOffer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnAcceptOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAcceptOffer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAcceptOffer.ForeColor = System.Drawing.Color.White;
            this.btnAcceptOffer.Location = new System.Drawing.Point(16, 568);
            this.btnAcceptOffer.Name = "btnAcceptOffer";
            this.btnAcceptOffer.Size = new System.Drawing.Size(175, 40);
            this.btnAcceptOffer.Text = "Teklifi Onayla (Rezerve Et)";
            this.btnAcceptOffer.UseVisualStyleBackColor = false;
            this.btnAcceptOffer.Click += new System.EventHandler(this.btnAcceptOffer_Click);

            // btnRejectOffer
            this.btnRejectOffer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(158)))), ((int)(((byte)(46)))));
            this.btnRejectOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectOffer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRejectOffer.ForeColor = System.Drawing.Color.Black;
            this.btnRejectOffer.Location = new System.Drawing.Point(202, 568);
            this.btnRejectOffer.Name = "btnRejectOffer";
            this.btnRejectOffer.Size = new System.Drawing.Size(210, 40);
            this.btnRejectOffer.Text = "Karşı Teklif Gönder / Reddet";
            this.btnRejectOffer.UseVisualStyleBackColor = false;
            this.btnRejectOffer.Click += new System.EventHandler(this.btnRejectOffer_Click);

            // SellerDashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1080, 622);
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