namespace RetroLab.Forms
{
    partial class AddProductFormcs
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
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.chkRare = new System.Windows.Forms.CheckBox();
            this.lblOrigin = new System.Windows.Forms.Label();
            this.txtOrigin = new System.Windows.Forms.TextBox();
            this.lblEstimated = new System.Windows.Forms.Label();
            this.nudEstimated = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbSaleType = new System.Windows.Forms.ComboBox();
            this.numAuctionHours = new System.Windows.Forms.NumericUpDown();
            this.lblAuctionDuration = new System.Windows.Forms.Label();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.btnSelectImage = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEstimated)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAuctionHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(58, 16);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Ürün Adı";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(20, 40);
            this.txtTitle.MaxLength = 150;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(400, 22);
            this.txtTitle.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(20, 72);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(57, 16);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Kategori";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Saat & Aksesuar",
            "Ev & Dekorasyon",
            "Elektronik",
            "Sanat & Antika"});
            this.cmbCategory.Location = new System.Drawing.Point(20, 94);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(400, 24);
            this.cmbCategory.TabIndex = 3;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(20, 128);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(54, 16);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Fiyat (₺)";
            // 
            // nudPrice
            // 
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Location = new System.Drawing.Point(20, 156);
            this.nudPrice.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(190, 22);
            this.nudPrice.TabIndex = 5;
            this.nudPrice.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(230, 128);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(73, 16);
            this.lblStock.TabIndex = 6;
            this.lblStock.Text = "Stok Adedi";
            // 
            // nudStock
            // 
            this.nudStock.Location = new System.Drawing.Point(230, 150);
            this.nudStock.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudStock.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(190, 22);
            this.nudStock.TabIndex = 7;
            this.nudStock.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 215);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(63, 16);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Açıklama";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(20, 234);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(400, 80);
            this.txtDescription.TabIndex = 9;
            // 
            // chkRare
            // 
            this.chkRare.AutoSize = true;
            this.chkRare.Location = new System.Drawing.Point(20, 347);
            this.chkRare.Name = "chkRare";
            this.chkRare.Size = new System.Drawing.Size(353, 20);
            this.chkRare.TabIndex = 10;
            this.chkRare.Text = "Nadir eser olarak onaya gönder (kürator onayı gerekir)";
            this.chkRare.UseVisualStyleBackColor = true;
            this.chkRare.CheckedChanged += new System.EventHandler(this.chkRare_CheckedChanged);
            // 
            // lblOrigin
            // 
            this.lblOrigin.AutoSize = true;
            this.lblOrigin.Location = new System.Drawing.Point(20, 406);
            this.lblOrigin.Name = "lblOrigin";
            this.lblOrigin.Size = new System.Drawing.Size(90, 16);
            this.lblOrigin.TabIndex = 11;
            this.lblOrigin.Text = "Menşei (Ülke)";
            // 
            // txtOrigin
            // 
            this.txtOrigin.Enabled = false;
            this.txtOrigin.Location = new System.Drawing.Point(20, 425);
            this.txtOrigin.MaxLength = 100;
            this.txtOrigin.Name = "txtOrigin";
            this.txtOrigin.Size = new System.Drawing.Size(400, 22);
            this.txtOrigin.TabIndex = 12;
            // 
            // lblEstimated
            // 
            this.lblEstimated.AutoSize = true;
            this.lblEstimated.Location = new System.Drawing.Point(20, 467);
            this.lblEstimated.Name = "lblEstimated";
            this.lblEstimated.Size = new System.Drawing.Size(114, 16);
            this.lblEstimated.TabIndex = 13;
            this.lblEstimated.Text = "Tahmini Değer (₺)";
            // 
            // nudEstimated
            // 
            this.nudEstimated.DecimalPlaces = 2;
            this.nudEstimated.Enabled = false;
            this.nudEstimated.Location = new System.Drawing.Point(23, 498);
            this.nudEstimated.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nudEstimated.Name = "nudEstimated";
            this.nudEstimated.Size = new System.Drawing.Size(190, 22);
            this.nudEstimated.TabIndex = 14;
            this.nudEstimated.ThousandsSeparator = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(429, 574);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(570, 574);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // cmbSaleType
            // 
            this.cmbSaleType.FormattingEnabled = true;
            this.cmbSaleType.Items.AddRange(new object[] {
            "Sabit Fiyat",
            "Müzayede"});
            this.cmbSaleType.Location = new System.Drawing.Point(20, 553);
            this.cmbSaleType.Name = "cmbSaleType";
            this.cmbSaleType.Size = new System.Drawing.Size(122, 24);
            this.cmbSaleType.TabIndex = 17;
            this.cmbSaleType.SelectedIndexChanged += new System.EventHandler(this.cmbSaleType_SelectedIndexChanged_1);
            // 
            // numAuctionHours
            // 
            this.numAuctionHours.Location = new System.Drawing.Point(438, 498);
            this.numAuctionHours.Maximum = new decimal(new int[] {
            168,
            0,
            0,
            0});
            this.numAuctionHours.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAuctionHours.Name = "numAuctionHours";
            this.numAuctionHours.Size = new System.Drawing.Size(147, 22);
            this.numAuctionHours.TabIndex = 18;
            this.numAuctionHours.Value = new decimal(new int[] {
            24,
            0,
            0,
            0});
            // 
            // lblAuctionDuration
            // 
            this.lblAuctionDuration.AutoSize = true;
            this.lblAuctionDuration.Location = new System.Drawing.Point(435, 467);
            this.lblAuctionDuration.Name = "lblAuctionDuration";
            this.lblAuctionDuration.Size = new System.Drawing.Size(150, 16);
            this.lblAuctionDuration.TabIndex = 19;
            this.lblAuctionDuration.Text = "Müzayede Süresi (Saat)";
            // 
            // pbPreview
            // 
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(463, 38);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(206, 140);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabIndex = 20;
            this.pbPreview.TabStop = false;
            // 
            // btnSelectImage
            // 
            this.btnSelectImage.Location = new System.Drawing.Point(557, 195);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(112, 36);
            this.btnSelectImage.TabIndex = 21;
            this.btnSelectImage.Text = "Görsel Seç...";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            // 
            // AddProductFormcs
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(692, 626);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.pbPreview);
            this.Controls.Add(this.lblAuctionDuration);
            this.Controls.Add(this.numAuctionHours);
            this.Controls.Add(this.cmbSaleType);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.nudEstimated);
            this.Controls.Add(this.lblEstimated);
            this.Controls.Add(this.txtOrigin);
            this.Controls.Add(this.lblOrigin);
            this.Controls.Add(this.chkRare);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.nudStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.nudPrice);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddProductFormcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Yeni Ürün Ekle";
            this.Load += new System.EventHandler(this.AddProductFormcs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEstimated)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAuctionHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.CheckBox chkRare;
        private System.Windows.Forms.Label lblOrigin;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.Label lblEstimated;
        private System.Windows.Forms.NumericUpDown nudEstimated;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cmbSaleType;
        private System.Windows.Forms.NumericUpDown numAuctionHours;
        private System.Windows.Forms.Label lblAuctionDuration;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Button btnSelectImage;
    }
}
