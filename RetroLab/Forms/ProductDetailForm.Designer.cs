namespace RetroLab.Forms
{
    partial class ProductDetailForm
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
            this.components = new System.ComponentModel.Container();
            this.pbProductImage = new System.Windows.Forms.PictureBox();
            this.pnlInfoCard = new System.Windows.Forms.Panel();
            this.btnViewCertificate = new System.Windows.Forms.Button();
            this.btnAskSeller = new System.Windows.Forms.Button();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblRareStatus = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeller = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpDirectBuy = new System.Windows.Forms.GroupBox();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.grpOffer = new System.Windows.Forms.GroupBox();
            this.btnSendOffer = new System.Windows.Forms.Button();
            this.txtOfferPrice = new System.Windows.Forms.TextBox();
            this.grpAuction = new System.Windows.Forms.GroupBox();
            this.btnPlaceBid = new System.Windows.Forms.Button();
            this.txtBidAmount = new System.Windows.Forms.TextBox();
            this.lblRemainingTime = new System.Windows.Forms.Label();
            this.lblAuctionInfo = new System.Windows.Forms.Label();
            this.timerAuction = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbProductImage)).BeginInit();
            this.pnlInfoCard.SuspendLayout();
            this.grpDirectBuy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            this.grpOffer.SuspendLayout();
            this.grpAuction.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbProductImage
            // 
            this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbProductImage.Location = new System.Drawing.Point(18, 18);
            this.pbProductImage.Name = "pbProductImage";
            this.pbProductImage.Size = new System.Drawing.Size(270, 300);
            this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbProductImage.TabIndex = 0;
            this.pbProductImage.TabStop = false;
            // 
            // pnlInfoCard
            // 
            this.pnlInfoCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInfoCard.Controls.Add(this.btnViewCertificate);
            this.pnlInfoCard.Controls.Add(this.btnAskSeller);
            this.pnlInfoCard.Controls.Add(this.btnFavorite);
            this.pnlInfoCard.Controls.Add(this.txtDescription);
            this.pnlInfoCard.Controls.Add(this.lblRareStatus);
            this.pnlInfoCard.Controls.Add(this.lblStock);
            this.pnlInfoCard.Controls.Add(this.lblPrice);
            this.pnlInfoCard.Controls.Add(this.lblSeller);
            this.pnlInfoCard.Controls.Add(this.lblCategory);
            this.pnlInfoCard.Controls.Add(this.lblTitle);
            this.pnlInfoCard.Location = new System.Drawing.Point(304, 18);
            this.pnlInfoCard.Name = "pnlInfoCard";
            this.pnlInfoCard.Size = new System.Drawing.Size(635, 300);
            this.pnlInfoCard.TabIndex = 1;
            // 
            // btnViewCertificate
            // 
            this.btnViewCertificate.Location = new System.Drawing.Point(455, 248);
            this.btnViewCertificate.Name = "btnViewCertificate";
            this.btnViewCertificate.Size = new System.Drawing.Size(163, 38);
            this.btnViewCertificate.TabIndex = 9;
            this.btnViewCertificate.Text = "Sertifikayı Görüntüle";
            this.btnViewCertificate.UseVisualStyleBackColor = true;
            // 
            // btnAskSeller
            // 
            this.btnAskSeller.Location = new System.Drawing.Point(168, 248);
            this.btnAskSeller.Name = "btnAskSeller";
            this.btnAskSeller.Size = new System.Drawing.Size(281, 38);
            this.btnAskSeller.TabIndex = 8;
            this.btnAskSeller.Text = "Satıcıya Sor / Mağaza Profili";
            this.btnAskSeller.UseVisualStyleBackColor = true;
            // 
            // btnFavorite
            // 
            this.btnFavorite.Location = new System.Drawing.Point(16, 248);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(145, 38);
            this.btnFavorite.TabIndex = 7;
            this.btnFavorite.Text = "Favorilere Ekle";
            this.btnFavorite.UseVisualStyleBackColor = true;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(382, 8);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(248, 228);
            this.txtDescription.TabIndex = 6;
            // 
            // lblRareStatus
            // 
            this.lblRareStatus.AutoSize = false;
            this.lblRareStatus.Location = new System.Drawing.Point(16, 196);
            this.lblRareStatus.Name = "lblRareStatus";
            this.lblRareStatus.Size = new System.Drawing.Size(360, 40);
            this.lblRareStatus.TabIndex = 5;
            this.lblRareStatus.Text = "Sertifika Durumu";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = false;
            this.lblStock.Location = new System.Drawing.Point(16, 170);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(360, 22);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stok";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = false;
            this.lblPrice.Location = new System.Drawing.Point(16, 126);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(360, 40);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Fiyat";
            // 
            // lblSeller
            // 
            this.lblSeller.AutoSize = false;
            this.lblSeller.Location = new System.Drawing.Point(16, 82);
            this.lblSeller.Name = "lblSeller";
            this.lblSeller.Size = new System.Drawing.Size(360, 40);
            this.lblSeller.TabIndex = 2;
            this.lblSeller.Text = "Satıcı";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = false;
            this.lblCategory.Location = new System.Drawing.Point(16, 56);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(360, 22);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Kategori";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 44);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Ürün Başlığı";
            // 
            // grpDirectBuy
            // 
            this.grpDirectBuy.Controls.Add(this.btnAddToCart);
            this.grpDirectBuy.Controls.Add(this.nudQuantity);
            this.grpDirectBuy.Location = new System.Drawing.Point(18, 332);
            this.grpDirectBuy.Name = "grpDirectBuy";
            this.grpDirectBuy.Size = new System.Drawing.Size(270, 205);
            this.grpDirectBuy.TabIndex = 2;
            this.grpDirectBuy.TabStop = false;
            this.grpDirectBuy.Text = "Hemen Satın Al";
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Location = new System.Drawing.Point(16, 78);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(236, 65);
            this.btnAddToCart.TabIndex = 1;
            this.btnAddToCart.Text = "Sepete Ekle";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(16, 36);
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(236, 22);
            this.nudQuantity.TabIndex = 0;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpOffer
            // 
            this.grpOffer.Controls.Add(this.btnSendOffer);
            this.grpOffer.Controls.Add(this.txtOfferPrice);
            this.grpOffer.Location = new System.Drawing.Point(304, 332);
            this.grpOffer.Name = "grpOffer";
            this.grpOffer.Size = new System.Drawing.Size(255, 205);
            this.grpOffer.TabIndex = 3;
            this.grpOffer.TabStop = false;
            this.grpOffer.Text = "Pazarlık Teklifi Ver (Max 3 Tur)";
            // 
            // btnSendOffer
            // 
            this.btnSendOffer.Location = new System.Drawing.Point(16, 78);
            this.btnSendOffer.Name = "btnSendOffer";
            this.btnSendOffer.Size = new System.Drawing.Size(222, 65);
            this.btnSendOffer.TabIndex = 1;
            this.btnSendOffer.Text = "Teklif Ver";
            this.btnSendOffer.UseVisualStyleBackColor = true;
            this.btnSendOffer.Click += new System.EventHandler(this.btnSendOffer_Click);
            // 
            // txtOfferPrice
            // 
            this.txtOfferPrice.Location = new System.Drawing.Point(16, 36);
            this.txtOfferPrice.Name = "txtOfferPrice";
            this.txtOfferPrice.Size = new System.Drawing.Size(222, 22);
            this.txtOfferPrice.TabIndex = 0;
            // 
            // grpAuction
            // 
            this.grpAuction.Controls.Add(this.btnPlaceBid);
            this.grpAuction.Controls.Add(this.txtBidAmount);
            this.grpAuction.Controls.Add(this.lblRemainingTime);
            this.grpAuction.Controls.Add(this.lblAuctionInfo);
            this.grpAuction.Location = new System.Drawing.Point(575, 332);
            this.grpAuction.Name = "grpAuction";
            this.grpAuction.Size = new System.Drawing.Size(364, 205);
            this.grpAuction.TabIndex = 4;
            this.grpAuction.TabStop = false;
            this.grpAuction.Text = "Canlı Müzayede";
            // 
            // btnPlaceBid
            // 
            this.btnPlaceBid.Location = new System.Drawing.Point(14, 146);
            this.btnPlaceBid.Name = "btnPlaceBid";
            this.btnPlaceBid.Size = new System.Drawing.Size(336, 44);
            this.btnPlaceBid.TabIndex = 3;
            this.btnPlaceBid.Text = "Pey / Oto-Teklif Ver";
            this.btnPlaceBid.UseVisualStyleBackColor = true;
            this.btnPlaceBid.Click += new System.EventHandler(this.btnPlaceBid_Click);
            // 
            // txtBidAmount
            // 
            this.txtBidAmount.Location = new System.Drawing.Point(14, 116);
            this.txtBidAmount.Name = "txtBidAmount";
            this.txtBidAmount.Size = new System.Drawing.Size(336, 22);
            this.txtBidAmount.TabIndex = 2;
            // 
            // lblRemainingTime
            // 
            this.lblRemainingTime.AutoSize = false;
            this.lblRemainingTime.Location = new System.Drawing.Point(14, 68);
            this.lblRemainingTime.Name = "lblRemainingTime";
            this.lblRemainingTime.Size = new System.Drawing.Size(336, 40);
            this.lblRemainingTime.TabIndex = 1;
            this.lblRemainingTime.Text = "Kalan Süre: 00:00:00";
            // 
            // lblAuctionInfo
            // 
            this.lblAuctionInfo.AutoSize = false;
            this.lblAuctionInfo.Location = new System.Drawing.Point(14, 24);
            this.lblAuctionInfo.Name = "lblAuctionInfo";
            this.lblAuctionInfo.Size = new System.Drawing.Size(336, 40);
            this.lblAuctionInfo.TabIndex = 0;
            this.lblAuctionInfo.Text = "Güncel Teklif: 0 TL";
            // 
            // timerAuction
            // 
            this.timerAuction.Interval = 1000;
            this.timerAuction.Tick += new System.EventHandler(this.timerAuction_Tick);
            // 
            // ProductDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(951, 555);
            this.Controls.Add(this.grpAuction);
            this.Controls.Add(this.grpOffer);
            this.Controls.Add(this.grpDirectBuy);
            this.Controls.Add(this.pnlInfoCard);
            this.Controls.Add(this.pbProductImage);
            this.Name = "ProductDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Eser Detayı, Müzayede & Teklif";
            this.Load += new System.EventHandler(this.ProductDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbProductImage)).EndInit();
            this.pnlInfoCard.ResumeLayout(false);
            this.pnlInfoCard.PerformLayout();
            this.grpDirectBuy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            this.grpOffer.ResumeLayout(false);
            this.grpOffer.PerformLayout();
            this.grpAuction.ResumeLayout(false);
            this.grpAuction.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbProductImage;
        private System.Windows.Forms.Panel pnlInfoCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblSeller;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblRareStatus;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnFavorite;
        private System.Windows.Forms.Button btnAskSeller;
        private System.Windows.Forms.Button btnViewCertificate;
        private System.Windows.Forms.GroupBox grpDirectBuy;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.GroupBox grpOffer;
        private System.Windows.Forms.TextBox txtOfferPrice;
        private System.Windows.Forms.Button btnSendOffer;
        private System.Windows.Forms.GroupBox grpAuction;
        private System.Windows.Forms.Label lblAuctionInfo;
        private System.Windows.Forms.Label lblRemainingTime;
        private System.Windows.Forms.TextBox txtBidAmount;
        private System.Windows.Forms.Button btnPlaceBid;
        private System.Windows.Forms.Timer timerAuction;
    }
}