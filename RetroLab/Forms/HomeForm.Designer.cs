namespace RetroLab.Forms
{
    partial class HomeForm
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
            this.lblWelcome = new System.Windows.Forms.Label();
            this.chkOnlyRare = new System.Windows.Forms.CheckBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnSellerAction = new System.Windows.Forms.Button();
            this.btnCart = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.btnViewDetail = new System.Windows.Forms.Button();
            this.btnMyActivity = new System.Windows.Forms.Button();
            this.chkOnlyAuctions = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(12, 9);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(78, 16);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Hoşgeldin...";
            // 
            // chkOnlyRare
            // 
            this.chkOnlyRare.AutoSize = true;
            this.chkOnlyRare.Location = new System.Drawing.Point(15, 73);
            this.chkOnlyRare.Name = "chkOnlyRare";
            this.chkOnlyRare.Size = new System.Drawing.Size(205, 20);
            this.chkOnlyRare.TabIndex = 1;
            this.chkOnlyRare.Text = "Sadece Nadir Eserleri Göster";
            this.chkOnlyRare.UseVisualStyleBackColor = true;
            this.chkOnlyRare.CheckedChanged += new System.EventHandler(this.chkOnlyRare_CheckedChanged_1);
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Tümü",
            "Saat & Aksesuar",
            "Ev & Dekorasyon",
            "Elektronik",
            "Sanat & Antika"});
            this.cmbCategory.Location = new System.Drawing.Point(486, 69);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(121, 24);
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged_1);
            // 
            // btnSellerAction
            // 
            this.btnSellerAction.Location = new System.Drawing.Point(863, 9);
            this.btnSellerAction.Name = "btnSellerAction";
            this.btnSellerAction.Size = new System.Drawing.Size(159, 51);
            this.btnSellerAction.TabIndex = 3;
            this.btnSellerAction.Text = "Mağaza Aç (Satıcı Ol)";
            this.btnSellerAction.UseVisualStyleBackColor = true;
            this.btnSellerAction.Click += new System.EventHandler(this.btnSellerAction_Click_1);
            // 
            // btnCart
            // 
            this.btnCart.Location = new System.Drawing.Point(765, 9);
            this.btnCart.Name = "btnCart";
            this.btnCart.Size = new System.Drawing.Size(92, 51);
            this.btnCart.TabIndex = 4;
            this.btnCart.Text = "Sepetim";
            this.btnCart.UseVisualStyleBackColor = true;
            this.btnCart.Click += new System.EventHandler(this.btnCart_Click_1);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(1028, 9);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(92, 51);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(6, 111);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1113, 513);
            this.dgvProducts.TabIndex = 6;
            // 
            // btnViewDetail
            // 
            this.btnViewDetail.Location = new System.Drawing.Point(978, 630);
            this.btnViewDetail.Name = "btnViewDetail";
            this.btnViewDetail.Size = new System.Drawing.Size(142, 61);
            this.btnViewDetail.TabIndex = 7;
            this.btnViewDetail.Text = "Seçili Ürünü İncele / Satın Al";
            this.btnViewDetail.UseVisualStyleBackColor = true;
            this.btnViewDetail.Click += new System.EventHandler(this.btnViewDetail_Click_1);
            // 
            // btnMyActivity
            // 
            this.btnMyActivity.Location = new System.Drawing.Point(647, 12);
            this.btnMyActivity.Name = "btnMyActivity";
            this.btnMyActivity.Size = new System.Drawing.Size(112, 48);
            this.btnMyActivity.TabIndex = 8;
            this.btnMyActivity.Text = "Siparişlerim ve Tekliflerim";
            this.btnMyActivity.UseVisualStyleBackColor = true;
            this.btnMyActivity.Click += new System.EventHandler(this.btnMyActivity_Click);
            // 
            // chkOnlyAuctions
            // 
            this.chkOnlyAuctions.AutoSize = true;
            this.chkOnlyAuctions.Location = new System.Drawing.Point(258, 73);
            this.chkOnlyAuctions.Name = "chkOnlyAuctions";
            this.chkOnlyAuctions.Size = new System.Drawing.Size(158, 20);
            this.chkOnlyAuctions.TabIndex = 9;
            this.chkOnlyAuctions.Text = "Sadece Müzayedeler";
            this.chkOnlyAuctions.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(333, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(274, 22);
            this.txtSearch.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(296, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Ara:";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(496, 630);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(128, 61);
            this.btnRefresh.TabIndex = 12;
            this.btnRefresh.Text = "Vitrini Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 703);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.chkOnlyAuctions);
            this.Controls.Add(this.btnMyActivity);
            this.Controls.Add(this.btnViewDetail);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnCart);
            this.Controls.Add(this.btnSellerAction);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.chkOnlyRare);
            this.Controls.Add(this.lblWelcome);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomeForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HomeForm_FormClosed);
            this.Load += new System.EventHandler(this.HomeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.CheckBox chkOnlyRare;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnSellerAction;
        private System.Windows.Forms.Button btnCart;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Button btnViewDetail;
        private System.Windows.Forms.Button btnMyActivity;
        private System.Windows.Forms.CheckBox chkOnlyAuctions;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRefresh;
    }
}