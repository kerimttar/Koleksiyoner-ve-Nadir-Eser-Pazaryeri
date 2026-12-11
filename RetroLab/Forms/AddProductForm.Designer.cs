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
            this.grpRare = new System.Windows.Forms.GroupBox();
            this.chkRare = new System.Windows.Forms.CheckBox();
            this.lblOrigin = new System.Windows.Forms.Label();
            this.txtOrigin = new System.Windows.Forms.TextBox();
            this.lblEstimated = new System.Windows.Forms.Label();
            this.nudEstimated = new System.Windows.Forms.NumericUpDown();
            this.grpAuctionSetup = new System.Windows.Forms.GroupBox();
            this.lblSaleType = new System.Windows.Forms.Label();
            this.cmbSaleType = new System.Windows.Forms.ComboBox();
            this.lblAuctionDuration = new System.Windows.Forms.Label();
            this.numAuctionHours = new System.Windows.Forms.NumericUpDown();
            this.lblReserve = new System.Windows.Forms.Label();
            this.nudReservePrice = new System.Windows.Forms.NumericUpDown();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.grpRare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEstimated)).BeginInit();
            this.grpAuctionSetup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuctionHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReservePrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();

            // lblTitle & txtTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Eser / Ürün Başlığı:";

            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTitle.Location = new System.Drawing.Point(20, 38);
            this.txtTitle.MaxLength = 150;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(430, 24);

            // lblCategory & cmbCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.Location = new System.Drawing.Point(20, 72);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Text = "Kategori:";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCategory.Items.AddRange(new object[] {
            "Saat & Aksesuar",
            "Ev & Dekorasyon",
            "Elektronik",
            "Sanat & Antika"});
            this.cmbCategory.Location = new System.Drawing.Point(20, 94);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(430, 24);

            // lblPrice & nudPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPrice.Location = new System.Drawing.Point(20, 130);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Text = "Satış / Başlangıç Fiyatı (₺):";

            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudPrice.Location = new System.Drawing.Point(20, 152);
            this.nudPrice.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(205, 24);
            this.nudPrice.ThousandsSeparator = true;

            // lblStock & nudStock
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStock.Location = new System.Drawing.Point(245, 130);
            this.lblStock.Name = "lblStock";
            this.lblStock.Text = "Stok Adedi:";

            this.nudStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudStock.Location = new System.Drawing.Point(245, 152);
            this.nudStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudStock.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudStock.Name = "nudStock";
            this.nudStock.Size = new System.Drawing.Size(205, 24);
            this.nudStock.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblDescription & txtDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.Location = new System.Drawing.Point(20, 188);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Tarihçe, Kondisyon ve Ekspertiz Açıklaması:";

            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDescription.Location = new System.Drawing.Point(20, 210);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(430, 88);

            // pbPreview & btnSelectImage
            this.pbPreview.BackColor = System.Drawing.Color.White;
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(475, 38);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(235, 210);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabStop = false;

            this.btnSelectImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnSelectImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSelectImage.ForeColor = System.Drawing.Color.White;
            this.btnSelectImage.Location = new System.Drawing.Point(475, 258);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(235, 40);
            this.btnSelectImage.Text = "Eser Görseli Seç...";
            this.btnSelectImage.UseVisualStyleBackColor = false;

            // grpRare
            this.grpRare.BackColor = System.Drawing.Color.White;
            this.grpRare.Controls.Add(this.nudEstimated);
            this.grpRare.Controls.Add(this.lblEstimated);
            this.grpRare.Controls.Add(this.txtOrigin);
            this.grpRare.Controls.Add(this.lblOrigin);
            this.grpRare.Controls.Add(this.chkRare);
            this.grpRare.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpRare.Location = new System.Drawing.Point(20, 312);
            this.grpRare.Name = "grpRare";
            this.grpRare.Size = new System.Drawing.Size(430, 185);
            this.grpRare.TabStop = false;
            this.grpRare.Text = "Nadir Eser & Sertifika Başvurusu";

            this.chkRare.AutoSize = true;
            this.chkRare.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkRare.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.chkRare.Location = new System.Drawing.Point(14, 28);
            this.chkRare.Name = "chkRare";
            this.chkRare.Text = "Nadir eser olarak onaya gönder (Küratör onayı gerekir)";
            this.chkRare.CheckedChanged += new System.EventHandler(this.chkRare_CheckedChanged);

            this.lblOrigin.AutoSize = true;
            this.lblOrigin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOrigin.Location = new System.Drawing.Point(14, 60);
            this.lblOrigin.Name = "lblOrigin";
            this.lblOrigin.Text = "Menşei (Ülke / Dönem):";

            this.txtOrigin.Enabled = false;
            this.txtOrigin.Location = new System.Drawing.Point(14, 82);
            this.txtOrigin.MaxLength = 100;
            this.txtOrigin.Name = "txtOrigin";
            this.txtOrigin.Size = new System.Drawing.Size(398, 24);

            this.lblEstimated.AutoSize = true;
            this.lblEstimated.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstimated.Location = new System.Drawing.Point(14, 116);
            this.lblEstimated.Name = "lblEstimated";
            this.lblEstimated.Text = "Tahmini Ekspertiz Değeri (₺):";

            this.nudEstimated.DecimalPlaces = 2;
            this.nudEstimated.Enabled = false;
            this.nudEstimated.Location = new System.Drawing.Point(14, 138);
            this.nudEstimated.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.nudEstimated.Name = "nudEstimated";
            this.nudEstimated.Size = new System.Drawing.Size(210, 24);
            this.nudEstimated.ThousandsSeparator = true;

            // grpAuctionSetup
            this.grpAuctionSetup.BackColor = System.Drawing.Color.White;
            this.grpAuctionSetup.Controls.Add(this.nudReservePrice);
            this.grpAuctionSetup.Controls.Add(this.lblReserve);
            this.grpAuctionSetup.Controls.Add(this.numAuctionHours);
            this.grpAuctionSetup.Controls.Add(this.lblAuctionDuration);
            this.grpAuctionSetup.Controls.Add(this.cmbSaleType);
            this.grpAuctionSetup.Controls.Add(this.lblSaleType);
            this.grpAuctionSetup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAuctionSetup.Location = new System.Drawing.Point(475, 312);
            this.grpAuctionSetup.Name = "grpAuctionSetup";
            this.grpAuctionSetup.Size = new System.Drawing.Size(235, 185);
            this.grpAuctionSetup.TabStop = false;
            this.grpAuctionSetup.Text = "Satış Türü & Müzayede";

            this.lblSaleType.AutoSize = true;
            this.lblSaleType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSaleType.Location = new System.Drawing.Point(12, 26);
            this.lblSaleType.Name = "lblSaleType";
            this.lblSaleType.Text = "Satış Yöntemi:";

            this.cmbSaleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSaleType.Items.AddRange(new object[] { "Sabit Fiyat", "Müzayede" });
            this.cmbSaleType.Location = new System.Drawing.Point(12, 46);
            this.cmbSaleType.Name = "cmbSaleType";
            this.cmbSaleType.Size = new System.Drawing.Size(208, 24);
            this.cmbSaleType.SelectedIndexChanged += new System.EventHandler(this.cmbSaleType_SelectedIndexChanged_1);

            this.lblAuctionDuration.AutoSize = true;
            this.lblAuctionDuration.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuctionDuration.Location = new System.Drawing.Point(12, 78);
            this.lblAuctionDuration.Name = "lblAuctionDuration";
            this.lblAuctionDuration.Text = "Müzayede Süresi (Saat):";

            this.numAuctionHours.Location = new System.Drawing.Point(12, 98);
            this.numAuctionHours.Maximum = new decimal(new int[] { 168, 0, 0, 0 });
            this.numAuctionHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAuctionHours.Name = "numAuctionHours";
            this.numAuctionHours.Size = new System.Drawing.Size(208, 24);
            this.numAuctionHours.Value = new decimal(new int[] { 24, 0, 0, 0 });

            this.lblReserve.AutoSize = true;
            this.lblReserve.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReserve.Location = new System.Drawing.Point(12, 128);
            this.lblReserve.Name = "lblReserve";
            this.lblReserve.Text = "Rezerv Fiyat (₺ - Opsiyonel):";

            this.nudReservePrice.DecimalPlaces = 2;
            this.nudReservePrice.Location = new System.Drawing.Point(12, 148);
            this.nudReservePrice.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.nudReservePrice.Name = "nudReservePrice";
            this.nudReservePrice.Size = new System.Drawing.Size(208, 24);
            this.nudReservePrice.ThousandsSeparator = true;

            // btnSave & btnCancel
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(435, 514);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 44);
            this.btnSave.Text = "İlanı Kaydet";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(595, 514);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(115, 44);
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = false;

            // AddProductFormcs
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(730, 574);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpAuctionSetup);
            this.Controls.Add(this.grpRare);
            this.Controls.Add(this.btnSelectImage);
            this.Controls.Add(this.pbPreview);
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
            this.Text = "RetroLab - Yeni Eser / Ürün Ekle";
            this.Load += new System.EventHandler(this.AddProductFormcs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            this.grpRare.ResumeLayout(false);
            this.grpRare.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEstimated)).EndInit();
            this.grpAuctionSetup.ResumeLayout(false);
            this.grpAuctionSetup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAuctionHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReservePrice)).EndInit();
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
        private System.Windows.Forms.GroupBox grpRare;
        private System.Windows.Forms.CheckBox chkRare;
        private System.Windows.Forms.Label lblOrigin;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.Label lblEstimated;
        private System.Windows.Forms.NumericUpDown nudEstimated;
        private System.Windows.Forms.GroupBox grpAuctionSetup;
        private System.Windows.Forms.Label lblSaleType;
        private System.Windows.Forms.ComboBox cmbSaleType;
        private System.Windows.Forms.Label lblAuctionDuration;
        private System.Windows.Forms.NumericUpDown numAuctionHours;
        private System.Windows.Forms.Label lblReserve;
        private System.Windows.Forms.NumericUpDown nudReservePrice;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}