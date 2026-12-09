namespace RetroLab.Forms
{
    partial class ProductDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblSeller = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblRareStatus = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lblAuctionInfo = new System.Windows.Forms.Label();
            this.lblRemainingTime = new System.Windows.Forms.Label();
            this.txtBidAmount = new System.Windows.Forms.TextBox();
            this.btnPlaceBid = new System.Windows.Forms.Button();
            this.timerAuction = new System.Windows.Forms.Timer(this.components);
            this.txtOfferPrice = new System.Windows.Forms.TextBox();
            this.btnSendOffer = new System.Windows.Forms.Button();
            this.grpOffer = new System.Windows.Forms.GroupBox();
            this.grpAuction = new System.Windows.Forms.GroupBox();
            this.pbProductImage = new System.Windows.Forms.PictureBox();
            this.btnViewCertificate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpOffer.SuspendLayout();
            this.grpAuction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(12, 31);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(79, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Ürün Başlığı";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 64);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(57, 16);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Kategori";
            // 
            // lblSeller
            // 
            this.lblSeller.AutoSize = true;
            this.lblSeller.Location = new System.Drawing.Point(12, 93);
            this.lblSeller.Name = "lblSeller";
            this.lblSeller.Size = new System.Drawing.Size(40, 16);
            this.lblSeller.TabIndex = 2;
            this.lblSeller.Text = "Satıcı";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(12, 125);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 16);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Fiyat";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(12, 158);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(34, 16);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stok";
            // 
            // lblRareStatus
            // 
            this.lblRareStatus.AutoSize = true;
            this.lblRareStatus.Location = new System.Drawing.Point(12, 187);
            this.lblRareStatus.Name = "lblRareStatus";
            this.lblRareStatus.Size = new System.Drawing.Size(104, 16);
            this.lblRareStatus.TabIndex = 5;
            this.lblRareStatus.Text = "Sertifika Durumu";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(465, 12);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.Size = new System.Drawing.Size(153, 200);
            this.txtDescription.TabIndex = 6;
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(500, 218);
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(120, 22);
            this.nudQuantity.TabIndex = 7;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Location = new System.Drawing.Point(500, 252);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(120, 90);
            this.btnAddToCart.TabIndex = 8;
            this.btnAddToCart.Text = "Sepete Ekle";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // lblAuctionInfo
            // 
            this.lblAuctionInfo.AutoSize = true;
            this.lblAuctionInfo.Location = new System.Drawing.Point(6, 31);
            this.lblAuctionInfo.Name = "lblAuctionInfo";
            this.lblAuctionInfo.Size = new System.Drawing.Size(117, 16);
            this.lblAuctionInfo.TabIndex = 9;
            this.lblAuctionInfo.Text = "Güncel Teklif: 0 TL";
            // 
            // lblRemainingTime
            // 
            this.lblRemainingTime.AutoSize = true;
            this.lblRemainingTime.Location = new System.Drawing.Point(6, 69);
            this.lblRemainingTime.Name = "lblRemainingTime";
            this.lblRemainingTime.Size = new System.Drawing.Size(126, 16);
            this.lblRemainingTime.TabIndex = 10;
            this.lblRemainingTime.Text = "Kalan Süre: 00:00:00";
            // 
            // txtBidAmount
            // 
            this.txtBidAmount.Location = new System.Drawing.Point(9, 104);
            this.txtBidAmount.Name = "txtBidAmount";
            this.txtBidAmount.Size = new System.Drawing.Size(100, 22);
            this.txtBidAmount.TabIndex = 11;
            // 
            // btnPlaceBid
            // 
            this.btnPlaceBid.Location = new System.Drawing.Point(9, 132);
            this.btnPlaceBid.Name = "btnPlaceBid";
            this.btnPlaceBid.Size = new System.Drawing.Size(75, 23);
            this.btnPlaceBid.TabIndex = 12;
            this.btnPlaceBid.Text = "Pey Ver";
            this.btnPlaceBid.UseVisualStyleBackColor = true;
            this.btnPlaceBid.Click += new System.EventHandler(this.btnPlaceBid_Click);
            // 
            // timerAuction
            // 
            this.timerAuction.Interval = 1000;
            this.timerAuction.Tick += new System.EventHandler(this.timerAuction_Tick);
            // 
            // txtOfferPrice
            // 
            this.txtOfferPrice.Location = new System.Drawing.Point(15, 44);
            this.txtOfferPrice.Name = "txtOfferPrice";
            this.txtOfferPrice.Size = new System.Drawing.Size(100, 22);
            this.txtOfferPrice.TabIndex = 13;
            // 
            // btnSendOffer
            // 
            this.btnSendOffer.Location = new System.Drawing.Point(15, 104);
            this.btnSendOffer.Name = "btnSendOffer";
            this.btnSendOffer.Size = new System.Drawing.Size(110, 23);
            this.btnSendOffer.TabIndex = 14;
            this.btnSendOffer.Text = "Teklif Ver";
            this.btnSendOffer.UseVisualStyleBackColor = true;
            this.btnSendOffer.Click += new System.EventHandler(this.btnSendOffer_Click);
            // 
            // grpOffer
            // 
            this.grpOffer.Controls.Add(this.txtOfferPrice);
            this.grpOffer.Controls.Add(this.btnSendOffer);
            this.grpOffer.Location = new System.Drawing.Point(6, 244);
            this.grpOffer.Name = "grpOffer";
            this.grpOffer.Size = new System.Drawing.Size(142, 177);
            this.grpOffer.TabIndex = 15;
            this.grpOffer.TabStop = false;
            this.grpOffer.Text = "Pazarlık Teklifi Ver";
            // 
            // grpAuction
            // 
            this.grpAuction.Controls.Add(this.lblAuctionInfo);
            this.grpAuction.Controls.Add(this.lblRemainingTime);
            this.grpAuction.Controls.Add(this.btnPlaceBid);
            this.grpAuction.Controls.Add(this.txtBidAmount);
            this.grpAuction.Location = new System.Drawing.Point(154, 244);
            this.grpAuction.Name = "grpAuction";
            this.grpAuction.Size = new System.Drawing.Size(165, 177);
            this.grpAuction.TabIndex = 16;
            this.grpAuction.TabStop = false;
            this.grpAuction.Text = "Canlı Müzayede";
            // 
            // pbProductImage
            // 
            this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbProductImage.Location = new System.Drawing.Point(268, 12);
            this.pbProductImage.Name = "pbProductImage";
            this.pbProductImage.Size = new System.Drawing.Size(158, 200);
            this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbProductImage.TabIndex = 17;
            this.pbProductImage.TabStop = false;
            // 
            // btnViewCertificate
            // 
            this.btnViewCertificate.Location = new System.Drawing.Point(500, 376);
            this.btnViewCertificate.Name = "btnViewCertificate";
            this.btnViewCertificate.Size = new System.Drawing.Size(125, 40);
            this.btnViewCertificate.TabIndex = 18;
            this.btnViewCertificate.Text = "Sertifikayı Görüntüle";
            this.btnViewCertificate.UseVisualStyleBackColor = true;
            // 
            // ProductDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 433);
            this.Controls.Add(this.btnViewCertificate);
            this.Controls.Add(this.pbProductImage);
            this.Controls.Add(this.grpAuction);
            this.Controls.Add(this.grpOffer);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.nudQuantity);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblRareStatus);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblSeller);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblTitle);
            this.Name = "ProductDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProductDetailForm";
            this.Load += new System.EventHandler(this.ProductDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpOffer.ResumeLayout(false);
            this.grpOffer.PerformLayout();
            this.grpAuction.ResumeLayout(false);
            this.grpAuction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProductImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblSeller;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblRareStatus;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblAuctionInfo;
        private System.Windows.Forms.Label lblRemainingTime;
        private System.Windows.Forms.TextBox txtBidAmount;
        private System.Windows.Forms.Button btnPlaceBid;
        private System.Windows.Forms.Timer timerAuction;
        private System.Windows.Forms.TextBox txtOfferPrice;
        private System.Windows.Forms.Button btnSendOffer;
        private System.Windows.Forms.GroupBox grpOffer;
        private System.Windows.Forms.GroupBox grpAuction;
        private System.Windows.Forms.PictureBox pbProductImage;
        private System.Windows.Forms.Button btnViewCertificate;
    }
}