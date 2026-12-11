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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblSeller = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblRareStatus = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.btnAskSeller = new System.Windows.Forms.Button();
            this.btnViewCertificate = new System.Windows.Forms.Button();
            this.grpDirectBuy = new System.Windows.Forms.GroupBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.grpOffer = new System.Windows.Forms.GroupBox();
            this.txtOfferPrice = new System.Windows.Forms.TextBox();
            this.btnSendOffer = new System.Windows.Forms.Button();
            this.grpAuction = new System.Windows.Forms.GroupBox();
            this.lblAuctionInfo = new System.Windows.Forms.Label();
            this.lblRemainingTime = new System.Windows.Forms.Label();
            this.txtBidAmount = new System.Windows.Forms.TextBox();
            this.btnPlaceBid = new System.Windows.Forms.Button();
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
            this.pbProductImage.BackColor = System.Drawing.Color.White;
            this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbProductImage.Location = new System.Drawing.Point(18, 18);
            this.pbProductImage.Name = "pbProductImage";
            this.pbProductImage.Size = new System.Drawing.Size(270, 270);
            this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbProductImage.TabIndex = 0;
            this.pbProductImage.TabStop = false;
            // 
            // pnlInfoCard
            // 
            this.pnlInfoCard.BackColor = System.Drawing.Color.White;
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
            this.pnlInfoCard.Size = new System.Drawing.Size(540, 270);
            this.pnlInfoCard.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.lblTitle.Location = new System.Drawing.Point(14, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(113, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Ürün Başlığı";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCategory.ForeColor = System.Drawing.Color.DimGray;
            this.lblCategory.Location = new System.Drawing.Point(16, 44);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(57, 17);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Kategori";
            // 
            // lblSeller
            // 
            this.lblSeller.AutoSize = true;
            this.lblSeller.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSeller.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.lblSeller.Location = new System.Drawing.Point(16, 68);
            this.lblSeller.Name = "lblSeller";
            this.lblSeller.Size = new System.Drawing.Size(44, 17);
            this.lblSeller.TabIndex = 2;
            this.lblSeller.Text = "Satıcı";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblPrice.Location = new System.Drawing.Point(16, 94);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(46, 21);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Fiyat";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStock.Location = new System.Drawing.Point(16, 123);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(34, 17);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stok";
            // 
            // lblRareStatus
            // 
            this.lblRareStatus.AutoSize = true;
            this.lblRareStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRareStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.lblRareStatus.Location = new System.Drawing.Point(16, 148);
            this.lblRareStatus.Name = "lblRareStatus";
            this.lblRareStatus.Size = new System.Drawing.Size(110, 17);
            this.lblRareStatus.TabIndex = 5;
            this.lblRareStatus.Text = "Sertifika Durumu";
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDescription.Location = new System.Drawing.Point(275, 44);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(248, 160);
            this.txtDescription.TabIndex = 6;
            // 
            // btnFavorite
            // 
            this.btnFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFavorite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnFavorite.Location = new System.Drawing.Point(16, 215);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(145, 38);
            this.btnFavorite.TabIndex = 7;
            this.btnFavorite.Text = "Favorilere Ekle";
            this.btnFavorite.UseVisualStyleBackColor = false;
            // 
            // btnAskSeller
            // 
            this.btnAskSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnAskSeller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAskSeller.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAskSeller.ForeColor = System.Drawing.Color.White;
            this.btnAskSeller.Location = new System.Drawing.Point(168, 215);
            this.btnAskSeller.Name = "btnAskSeller";
            this.btnAskSeller.Size = new System.Drawing.Size(185, 38);
            this.btnAskSeller.TabIndex = 8;
            this.btnAskSeller.Text = "Satıcıya Sor / Mağaza Profili";
            this.btnAskSeller.UseVisualStyleBackColor = false;
            // 
            // btnViewCertificate
            // 
            this.btnViewCertificate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnViewCertificate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewCertificate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewCertificate.ForeColor = System.Drawing.Color.White;
            this.btnViewCertificate.Location = new System.Drawing.Point(360, 215);
            this.btnViewCertificate.Name = "btnViewCertificate";
            this.btnViewCertificate.Size = new System.Drawing.Size(163, 38);
            this.btnViewCertificate.TabIndex = 9;
            this.btnViewCertificate.Text = "Sertifikayı Görüntüle";
            this.btnViewCertificate.UseVisualStyleBackColor = false;
            // 
            // grpDirectBuy
            // 
            this.grpDirectBuy.BackColor = System.Drawing.Color.White;
            this.grpDirectBuy.Controls.Add(this.btnAddToCart);
            this.grpDirectBuy.Controls.Add(this.nudQuantity);
            this.grpDirectBuy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDirectBuy.Location = new System.Drawing.Point(18, 302);
            this.grpDirectBuy.Name = "grpDirectBuy";
            this.grpDirectBuy.Size = new System.Drawing.Size(270, 165);
            this.grpDirectBuy.TabIndex = 2;
            this.grpDirectBuy.TabStop = false;
            this.grpDirectBuy.Text = "Hemen Satın Al";
            // 
            // nudQuantity
            // 
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nudQuantity.Location = new System.Drawing.Point(16, 36);
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(236, 26);
            this.nudQuantity.TabIndex = 0;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(16, 78);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(236, 65);
            this.btnAddToCart.TabIndex = 1;
            this.btnAddToCart.Text = "Sepete Ekle";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // grpOffer
            // 
            this.grpOffer.BackColor = System.Drawing.Color.White;
            this.grpOffer.Controls.Add(this.btnSendOffer);
            this.grpOffer.Controls.Add(this.txtOfferPrice);
            this.grpOffer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpOffer.Location = new System.Drawing.Point(304, 302);
            this.grpOffer.Name = "grpOffer";
            this.grpOffer.Size = new System.Drawing.Size(255, 165);
            this.grpOffer.TabIndex = 3;
            this.grpOffer.TabStop = false;
            this.grpOffer.Text = "Pazarlık Teklifi Ver (Max 3 Tur)";
            // 
            // txtOfferPrice
            // 
            this.txtOfferPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtOfferPrice.Location = new System.Drawing.Point(16, 36);
            this.txtOfferPrice.Name = "txtOfferPrice";
            this.txtOfferPrice.Size = new System.Drawing.Size(222, 26);
            this.txtOfferPrice.TabIndex = 0;
            // 
            // btnSendOffer
            // 
            this.btnSendOffer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(158)))), ((int)(((byte)(46)))));
            this.btnSendOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSendOffer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSendOffer.ForeColor = System.Drawing.Color.Black;
            this.btnSendOffer.Location = new System.Drawing.Point(16, 78);
            this.btnSendOffer.Name = "btnSendOffer";
            this.btnSendOffer.Size = new System.Drawing.Size(222, 65);
            this.btnSendOffer.TabIndex = 1;
            this.btnSendOffer.Text = "Teklif Ver";
            this.btnSendOffer.UseVisualStyleBackColor = false;
            this.btnSendOffer.Click += new System.EventHandler(this.btnSendOffer_Click);
            // 
            // grpAuction
            // 
            this.grpAuction.BackColor = System.Drawing.Color.White;
            this.grpAuction.Controls.Add(this.btnPlaceBid);
            this.grpAuction.Controls.Add(this.txtBidAmount);
            this.grpAuction.Controls.Add(this.lblRemainingTime);
            this.grpAuction.Controls.Add(this.lblAuctionInfo);
            this.grpAuction.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAuction.Location = new System.Drawing.Point(575, 302);
            this.grpAuction.Name = "grpAuction";
            this.grpAuction.Size = new System.Drawing.Size(269, 165);
            this.grpAuction.TabIndex = 4;
            this.grpAuction.TabStop = false;
            this.grpAuction.Text = "Canlı Müzayede";
            // 
            // lblAuctionInfo
            // 
            this.lblAuctionInfo.AutoSize = true;
            this.lblAuctionInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAuctionInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblAuctionInfo.Location = new System.Drawing.Point(14, 28);
            this.lblAuctionInfo.Name = "lblAuctionInfo";
            this.lblAuctionInfo.Size = new System.Drawing.Size(123, 17);
            this.lblAuctionInfo.TabIndex = 0;
            this.lblAuctionInfo.Text = "Güncel Teklif: 0 TL";
            // 
            // lblRemainingTime
            // 
            this.lblRemainingTime.AutoSize = true;
            this.lblRemainingTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRemainingTime.Location = new System.Drawing.Point(14, 54);
            this.lblRemainingTime.Name = "lblRemainingTime";
            this.lblRemainingTime.Size = new System.Drawing.Size(134, 15);
            this.lblRemainingTime.TabIndex = 1;
            this.lblRemainingTime.Text = "Kalan Süre: 00:00:00";
            // 
            // txtBidAmount
            // 
            this.txtBidAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBidAmount.Location = new System.Drawing.Point(14, 82);
            this.txtBidAmount.Name = "txtBidAmount";
            this.txtBidAmount.Size = new System.Drawing.Size(238, 25);
            this.txtBidAmount.TabIndex = 2;
            // 
            // btnPlaceBid
            // 
            this.btnPlaceBid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnPlaceBid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceBid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlaceBid.ForeColor = System.Drawing.Color.White;
            this.btnPlaceBid.Location = new System.Drawing.Point(14, 114);
            this.btnPlaceBid.Name = "btnPlaceBid";
            this.btnPlaceBid.Size = new System.Drawing.Size(238, 38);
            this.btnPlaceBid.TabIndex = 3;
            this.btnPlaceBid.Text = "Pey / Oto-Teklif Ver";
            this.btnPlaceBid.UseVisualStyleBackColor = false;
            this.btnPlaceBid.Click += new System.EventHandler(this.btnPlaceBid_Click);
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
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(862, 485);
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