namespace RetroLab.Forms
{
    partial class CartForm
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
            this.lblCartHeader = new System.Windows.Forms.Label();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.txtShippingAddress = new System.Windows.Forms.TextBox();
            this.lblShippingAddress = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblEscrowInfo = new System.Windows.Forms.Label();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.pnlTopBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.lblCartHeader);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(820, 56);
            this.pnlTopBar.TabIndex = 2;
            // 
            // lblCartHeader
            // 
            this.lblCartHeader.AutoSize = true;
            this.lblCartHeader.Location = new System.Drawing.Point(18, 17);
            this.lblCartHeader.Name = "lblCartHeader";
            this.lblCartHeader.Size = new System.Drawing.Size(335, 16);
            this.lblCartHeader.TabIndex = 0;
            this.lblCartHeader.Text = "RetroLab - Alışveriş Sepeti ve Güvenli Ödeme (Escrow)";
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.ColumnHeadersHeight = 34;
            this.dgvCart.Location = new System.Drawing.Point(18, 70);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(784, 230);
            this.dgvCart.TabIndex = 1;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSummary.Controls.Add(this.txtShippingAddress);
            this.pnlSummary.Controls.Add(this.lblShippingAddress);
            this.pnlSummary.Controls.Add(this.btnCheckout);
            this.pnlSummary.Controls.Add(this.lblTotal);
            this.pnlSummary.Controls.Add(this.lblEscrowInfo);
            this.pnlSummary.Controls.Add(this.btnClearCart);
            this.pnlSummary.Controls.Add(this.btnRemoveItem);
            this.pnlSummary.Location = new System.Drawing.Point(18, 314);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(784, 195);
            this.pnlSummary.TabIndex = 0;
            // 
            // lblShippingAddress
            // 
            this.lblShippingAddress.AutoSize = true;
            this.lblShippingAddress.Location = new System.Drawing.Point(14, 12);
            this.lblShippingAddress.Name = "lblShippingAddress";
            this.lblShippingAddress.Size = new System.Drawing.Size(124, 16);
            this.lblShippingAddress.TabIndex = 5;
            this.lblShippingAddress.Text = "Teslimat Adresi (*):";
            // 
            // txtShippingAddress
            // 
            this.txtShippingAddress.Location = new System.Drawing.Point(14, 32);
            this.txtShippingAddress.Multiline = true;
            this.txtShippingAddress.Name = "txtShippingAddress";
            this.txtShippingAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtShippingAddress.Size = new System.Drawing.Size(485, 56);
            this.txtShippingAddress.TabIndex = 6;
            // 
            // btnCheckout
            // 
            this.btnCheckout.Location = new System.Drawing.Point(535, 130);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(232, 48);
            this.btnCheckout.TabIndex = 0;
            this.btnCheckout.Text = "Güvenli Ödeme ile Tamamla";
            this.btnCheckout.UseVisualStyleBackColor = true;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(535, 32);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(128, 16);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "Toplam Tutar: 0,00 ₺";
            // 
            // lblEscrowInfo
            // 
            this.lblEscrowInfo.Location = new System.Drawing.Point(14, 96);
            this.lblEscrowInfo.Name = "lblEscrowInfo";
            this.lblEscrowInfo.Size = new System.Drawing.Size(485, 34);
            this.lblEscrowInfo.TabIndex = 2;
            this.lblEscrowInfo.Text = "Ödemeniz teslimat onaylanana kadar RetroLab Güvenli Havuz (Escrow) hesabında koru" +
    "nur.";
            // 
            // btnClearCart
            // 
            this.btnClearCart.Location = new System.Drawing.Point(180, 140);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(145, 38);
            this.btnClearCart.TabIndex = 3;
            this.btnClearCart.Text = "Sepeti Temizle";
            this.btnClearCart.UseVisualStyleBackColor = true;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Location = new System.Drawing.Point(14, 140);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(155, 38);
            this.btnRemoveItem.TabIndex = 4;
            this.btnRemoveItem.Text = "Seçili Ürünü Çıkar";
            this.btnRemoveItem.UseVisualStyleBackColor = true;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // CartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 526);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.dgvCart);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "CartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Alışveriş Sepeti";
            this.Load += new System.EventHandler(this.CartForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblCartHeader;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblShippingAddress;
        private System.Windows.Forms.TextBox txtShippingAddress;
        private System.Windows.Forms.Label lblEscrowInfo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Button btnClearCart;
        private System.Windows.Forms.Button btnCheckout;
    }
}