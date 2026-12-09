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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvMyProducts = new System.Windows.Forms.DataGridView();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBackHome = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.btnAcceptOffer = new System.Windows.Forms.Button();
            this.btnRejectOffer = new System.Windows.Forms.Button();
            this.btnUpdateStock = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(12, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(81, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Satıcı Paneli";
            // 
            // dgvMyProducts
            // 
            this.dgvMyProducts.AllowUserToAddRows = false;
            this.dgvMyProducts.AllowUserToDeleteRows = false;
            this.dgvMyProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMyProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyProducts.Location = new System.Drawing.Point(12, 52);
            this.dgvMyProducts.MultiSelect = false;
            this.dgvMyProducts.Name = "dgvMyProducts";
            this.dgvMyProducts.ReadOnly = true;
            this.dgvMyProducts.RowHeadersVisible = false;
            this.dgvMyProducts.RowHeadersWidth = 51;
            this.dgvMyProducts.RowTemplate.Height = 24;
            this.dgvMyProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyProducts.Size = new System.Drawing.Size(856, 165);
            this.dgvMyProducts.TabIndex = 2;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddProduct.Location = new System.Drawing.Point(12, 450);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(160, 40);
            this.btnAddProduct.TabIndex = 3;
            this.btnAddProduct.Text = "Yeni Ürün Ekle";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.Location = new System.Drawing.Point(182, 450);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(160, 40);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Seçili Ürünü Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.Location = new System.Drawing.Point(352, 450);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 40);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnBackHome
            // 
            this.btnBackHome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBackHome.Location = new System.Drawing.Point(738, 10);
            this.btnBackHome.Name = "btnBackHome";
            this.btnBackHome.Size = new System.Drawing.Size(130, 32);
            this.btnBackHome.TabIndex = 1;
            this.btnBackHome.Text = "Vitrine Dön";
            this.btnBackHome.UseVisualStyleBackColor = true;
            this.btnBackHome.Click += new System.EventHandler(this.btnBackHome_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 261);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Gelen Pazarlık Teklifleri";
            // 
            // dgvOffers
            // 
            this.dgvOffers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOffers.Location = new System.Drawing.Point(15, 280);
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersWidth = 51;
            this.dgvOffers.RowTemplate.Height = 24;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(856, 143);
            this.dgvOffers.TabIndex = 7;
            // 
            // btnAcceptOffer
            // 
            this.btnAcceptOffer.Location = new System.Drawing.Point(478, 450);
            this.btnAcceptOffer.Name = "btnAcceptOffer";
            this.btnAcceptOffer.Size = new System.Drawing.Size(120, 40);
            this.btnAcceptOffer.TabIndex = 8;
            this.btnAcceptOffer.Text = "Teklifi Onayla";
            this.btnAcceptOffer.UseVisualStyleBackColor = true;
            this.btnAcceptOffer.Click += new System.EventHandler(this.btnAcceptOffer_Click);
            // 
            // btnRejectOffer
            // 
            this.btnRejectOffer.Location = new System.Drawing.Point(604, 450);
            this.btnRejectOffer.Name = "btnRejectOffer";
            this.btnRejectOffer.Size = new System.Drawing.Size(120, 40);
            this.btnRejectOffer.TabIndex = 9;
            this.btnRejectOffer.Text = "Teklifi Reddet";
            this.btnRejectOffer.UseVisualStyleBackColor = true;
            this.btnRejectOffer.Click += new System.EventHandler(this.btnRejectOffer_Click);
            // 
            // btnUpdateStock
            // 
            this.btnUpdateStock.Location = new System.Drawing.Point(738, 450);
            this.btnUpdateStock.Name = "btnUpdateStock";
            this.btnUpdateStock.Size = new System.Drawing.Size(120, 40);
            this.btnUpdateStock.TabIndex = 10;
            this.btnUpdateStock.Text = "Stok Güncelle";
            this.btnUpdateStock.UseVisualStyleBackColor = true;
            // 
            // SellerDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 505);
            this.Controls.Add(this.btnUpdateStock);
            this.Controls.Add(this.btnRejectOffer);
            this.Controls.Add(this.btnAcceptOffer);
            this.Controls.Add(this.dgvOffers);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAddProduct);
            this.Controls.Add(this.dgvMyProducts);
            this.Controls.Add(this.btnBackHome);
            this.Controls.Add(this.lblTitle);
            this.Name = "SellerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Satıcı Paneli";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SellerDashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.SellerDashboardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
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
    }
}
