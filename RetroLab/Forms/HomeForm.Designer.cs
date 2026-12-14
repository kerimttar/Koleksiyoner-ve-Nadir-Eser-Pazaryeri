namespace RetroLab.Forms
{
    partial class HomeForm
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
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSellerAction = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnCart = new System.Windows.Forms.Button();
            this.btnMyActivity = new System.Windows.Forms.Button();
            this.btnMessages = new System.Windows.Forms.Button();
            this.btnNotifications = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.chkOnlyFavorites = new System.Windows.Forms.CheckBox();
            this.chkOnlyAuctions = new System.Windows.Forms.CheckBox();
            this.chkOnlyRare = new System.Windows.Forms.CheckBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnViewDetail = new System.Windows.Forms.Button();
            this.pnlTopBar.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.btnLogout);
            this.pnlTopBar.Controls.Add(this.btnSellerAction);
            this.pnlTopBar.Controls.Add(this.btnProfile);
            this.pnlTopBar.Controls.Add(this.btnCart);
            this.pnlTopBar.Controls.Add(this.btnMyActivity);
            this.pnlTopBar.Controls.Add(this.btnMessages);
            this.pnlTopBar.Controls.Add(this.btnNotifications);
            this.pnlTopBar.Controls.Add(this.lblWelcome);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1403, 66);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(1305, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(86, 40);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnSellerAction
            // 
            this.btnSellerAction.Location = new System.Drawing.Point(1167, 12);
            this.btnSellerAction.Name = "btnSellerAction";
            this.btnSellerAction.Size = new System.Drawing.Size(130, 40);
            this.btnSellerAction.TabIndex = 6;
            this.btnSellerAction.Text = "Mağaza Paneli";
            this.btnSellerAction.UseVisualStyleBackColor = true;
            this.btnSellerAction.Click += new System.EventHandler(this.btnSellerAction_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.Location = new System.Drawing.Point(1008, 13);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(153, 40);
            this.btnProfile.TabIndex = 5;
            this.btnProfile.Text = "Hesabım / Başvuru";
            this.btnProfile.UseVisualStyleBackColor = true;
            // 
            // btnCart
            // 
            this.btnCart.Location = new System.Drawing.Point(910, 13);
            this.btnCart.Name = "btnCart";
            this.btnCart.Size = new System.Drawing.Size(92, 40);
            this.btnCart.TabIndex = 4;
            this.btnCart.Text = "Sepetim";
            this.btnCart.UseVisualStyleBackColor = true;
            this.btnCart.Click += new System.EventHandler(this.btnCart_Click);
            // 
            // btnMyActivity
            // 
            this.btnMyActivity.Location = new System.Drawing.Point(679, 12);
            this.btnMyActivity.Name = "btnMyActivity";
            this.btnMyActivity.Size = new System.Drawing.Size(225, 40);
            this.btnMyActivity.TabIndex = 3;
            this.btnMyActivity.Text = "Siparişlerim ve Tekliflerim";
            this.btnMyActivity.UseVisualStyleBackColor = true;
            this.btnMyActivity.Click += new System.EventHandler(this.btnMyActivity_Click);
            // 
            // btnMessages
            // 
            this.btnMessages.Location = new System.Drawing.Point(520, 13);
            this.btnMessages.Name = "btnMessages";
            this.btnMessages.Size = new System.Drawing.Size(153, 40);
            this.btnMessages.TabIndex = 2;
            this.btnMessages.Text = "Mesajlar ve İade";
            this.btnMessages.UseVisualStyleBackColor = true;
            // 
            // btnNotifications
            // 
            this.btnNotifications.Location = new System.Drawing.Point(399, 13);
            this.btnNotifications.Name = "btnNotifications";
            this.btnNotifications.Size = new System.Drawing.Size(115, 40);
            this.btnNotifications.TabIndex = 1;
            this.btnNotifications.Text = "Bildirimler (0)";
            this.btnNotifications.UseVisualStyleBackColor = true;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(16, 21);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(134, 16);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "RetroLab | Hoşgeldin";
            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilterBar.Controls.Add(this.chkOnlyFavorites);
            this.pnlFilterBar.Controls.Add(this.chkOnlyAuctions);
            this.pnlFilterBar.Controls.Add(this.chkOnlyRare);
            this.pnlFilterBar.Controls.Add(this.cmbCategory);
            this.pnlFilterBar.Controls.Add(this.txtSearch);
            this.pnlFilterBar.Controls.Add(this.label1);
            this.pnlFilterBar.Location = new System.Drawing.Point(16, 78);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Size = new System.Drawing.Size(1375, 48);
            this.pnlFilterBar.TabIndex = 1;
            // 
            // chkOnlyFavorites
            // 
            this.chkOnlyFavorites.AutoSize = true;
            this.chkOnlyFavorites.Location = new System.Drawing.Point(1205, 13);
            this.chkOnlyFavorites.Name = "chkOnlyFavorites";
            this.chkOnlyFavorites.Size = new System.Drawing.Size(147, 20);
            this.chkOnlyFavorites.TabIndex = 5;
            this.chkOnlyFavorites.Text = "Sadece Favorilerim";
            this.chkOnlyFavorites.UseVisualStyleBackColor = true;
            // 
            // chkOnlyAuctions
            // 
            this.chkOnlyAuctions.AutoSize = true;
            this.chkOnlyAuctions.Location = new System.Drawing.Point(921, 13);
            this.chkOnlyAuctions.Name = "chkOnlyAuctions";
            this.chkOnlyAuctions.Size = new System.Drawing.Size(176, 20);
            this.chkOnlyAuctions.TabIndex = 4;
            this.chkOnlyAuctions.Text = "Sadece Canlı Müzayede";
            this.chkOnlyAuctions.UseVisualStyleBackColor = true;
            // 
            // chkOnlyRare
            // 
            this.chkOnlyRare.AutoSize = true;
            this.chkOnlyRare.Location = new System.Drawing.Point(626, 11);
            this.chkOnlyRare.Name = "chkOnlyRare";
            this.chkOnlyRare.Size = new System.Drawing.Size(201, 20);
            this.chkOnlyRare.TabIndex = 3;
            this.chkOnlyRare.Text = "Sadece Sertifikalı Nadir Eser";
            this.chkOnlyRare.UseVisualStyleBackColor = true;
            this.chkOnlyRare.CheckedChanged += new System.EventHandler(this.chkOnlyRare_CheckedChanged);
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Tümü",
            "Saat & Aksesuar",
            "Ev & Dekorasyon",
            "Elektronik",
            "Sanat & Antika"});
            this.cmbCategory.Location = new System.Drawing.Point(392, 11);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(175, 24);
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(75, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(270, 22);
            this.txtSearch.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vitrin Ara:";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeight = 36;
            this.dgvProducts.Location = new System.Drawing.Point(16, 136);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1375, 500);
            this.dgvProducts.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(16, 648);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(165, 44);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Vitrini Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnViewDetail
            // 
            this.btnViewDetail.Location = new System.Drawing.Point(1151, 648);
            this.btnViewDetail.Name = "btnViewDetail";
            this.btnViewDetail.Size = new System.Drawing.Size(240, 44);
            this.btnViewDetail.TabIndex = 4;
            this.btnViewDetail.Text = "Seçili Ürünü İncele / Teklif Ver";
            this.btnViewDetail.UseVisualStyleBackColor = true;
            this.btnViewDetail.Click += new System.EventHandler(this.btnViewDetail_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1403, 706);
            this.Controls.Add(this.btnViewDetail);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.pnlFilterBar);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Antika & Nadir Koleksiyon Vitrini";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HomeForm_FormClosed);
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnMessages;
        private System.Windows.Forms.Button btnMyActivity;
        private System.Windows.Forms.Button btnCart;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnSellerAction;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.CheckBox chkOnlyRare;
        private System.Windows.Forms.CheckBox chkOnlyAuctions;
        private System.Windows.Forms.CheckBox chkOnlyFavorites;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnViewDetail;
    }
}