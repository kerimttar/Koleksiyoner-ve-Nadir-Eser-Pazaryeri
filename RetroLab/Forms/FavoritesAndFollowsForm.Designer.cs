namespace RetroLab.Forms
{
    partial class FavoritesAndFollowsForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.tabFavMain = new System.Windows.Forms.TabControl();
            this.tabFavProducts = new System.Windows.Forms.TabPage();
            this.dgvFavProducts = new System.Windows.Forms.DataGridView();
            this.tabFollowedSellers = new System.Windows.Forms.TabPage();
            this.dgvFollowedSellers = new System.Windows.Forms.DataGridView();
            this.tabWatchedAuctions = new System.Windows.Forms.TabPage();
            this.dgvWatchedAuctions = new System.Windows.Forms.DataGridView();
            this.btnOpenSelected = new System.Windows.Forms.Button();
            this.btnRemoveSelected = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabFavMain.SuspendLayout();
            this.tabFavProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavProducts)).BeginInit();
            this.tabFollowedSellers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFollowedSellers)).BeginInit();
            this.tabWatchedAuctions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWatchedAuctions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(16, 14);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(319, 16);
            this.lblHeader.TabIndex = 4;
            this.lblHeader.Text = "Favorilerim ve Takip Listem (Ürün, Satıcı, Müzayede)";
            // 
            // tabFavMain
            // 
            this.tabFavMain.Controls.Add(this.tabFavProducts);
            this.tabFavMain.Controls.Add(this.tabFollowedSellers);
            this.tabFavMain.Controls.Add(this.tabWatchedAuctions);
            this.tabFavMain.Location = new System.Drawing.Point(16, 50);
            this.tabFavMain.Name = "tabFavMain";
            this.tabFavMain.SelectedIndex = 0;
            this.tabFavMain.Size = new System.Drawing.Size(830, 390);
            this.tabFavMain.TabIndex = 3;
            // 
            // tabFavProducts
            // 
            this.tabFavProducts.Controls.Add(this.dgvFavProducts);
            this.tabFavProducts.Location = new System.Drawing.Point(4, 25);
            this.tabFavProducts.Name = "tabFavProducts";
            this.tabFavProducts.Size = new System.Drawing.Size(822, 361);
            this.tabFavProducts.TabIndex = 0;
            this.tabFavProducts.Text = "Favori Ürünler";
            this.tabFavProducts.UseVisualStyleBackColor = true;
            // 
            // dgvFavProducts
            // 
            this.dgvFavProducts.AllowUserToAddRows = false;
            this.dgvFavProducts.AllowUserToDeleteRows = false;
            this.dgvFavProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavProducts.ColumnHeadersHeight = 29;
            this.dgvFavProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFavProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvFavProducts.MultiSelect = false;
            this.dgvFavProducts.Name = "dgvFavProducts";
            this.dgvFavProducts.ReadOnly = true;
            this.dgvFavProducts.RowHeadersVisible = false;
            this.dgvFavProducts.RowHeadersWidth = 51;
            this.dgvFavProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavProducts.Size = new System.Drawing.Size(822, 361);
            this.dgvFavProducts.TabIndex = 0;
            // 
            // tabFollowedSellers
            // 
            this.tabFollowedSellers.Controls.Add(this.dgvFollowedSellers);
            this.tabFollowedSellers.Location = new System.Drawing.Point(4, 25);
            this.tabFollowedSellers.Name = "tabFollowedSellers";
            this.tabFollowedSellers.Size = new System.Drawing.Size(822, 361);
            this.tabFollowedSellers.TabIndex = 1;
            this.tabFollowedSellers.Text = "Takip Edilen Satıcılar";
            this.tabFollowedSellers.UseVisualStyleBackColor = true;
            // 
            // dgvFollowedSellers
            // 
            this.dgvFollowedSellers.AllowUserToAddRows = false;
            this.dgvFollowedSellers.AllowUserToDeleteRows = false;
            this.dgvFollowedSellers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFollowedSellers.ColumnHeadersHeight = 29;
            this.dgvFollowedSellers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFollowedSellers.Location = new System.Drawing.Point(0, 0);
            this.dgvFollowedSellers.MultiSelect = false;
            this.dgvFollowedSellers.Name = "dgvFollowedSellers";
            this.dgvFollowedSellers.ReadOnly = true;
            this.dgvFollowedSellers.RowHeadersVisible = false;
            this.dgvFollowedSellers.RowHeadersWidth = 51;
            this.dgvFollowedSellers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFollowedSellers.Size = new System.Drawing.Size(822, 361);
            this.dgvFollowedSellers.TabIndex = 0;
            // 
            // tabWatchedAuctions
            // 
            this.tabWatchedAuctions.Controls.Add(this.dgvWatchedAuctions);
            this.tabWatchedAuctions.Location = new System.Drawing.Point(4, 25);
            this.tabWatchedAuctions.Name = "tabWatchedAuctions";
            this.tabWatchedAuctions.Size = new System.Drawing.Size(822, 361);
            this.tabWatchedAuctions.TabIndex = 2;
            this.tabWatchedAuctions.Text = "Takip Edilen Müzayedeler";
            this.tabWatchedAuctions.UseVisualStyleBackColor = true;
            // 
            // dgvWatchedAuctions
            // 
            this.dgvWatchedAuctions.AllowUserToAddRows = false;
            this.dgvWatchedAuctions.AllowUserToDeleteRows = false;
            this.dgvWatchedAuctions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWatchedAuctions.ColumnHeadersHeight = 29;
            this.dgvWatchedAuctions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWatchedAuctions.Location = new System.Drawing.Point(0, 0);
            this.dgvWatchedAuctions.MultiSelect = false;
            this.dgvWatchedAuctions.Name = "dgvWatchedAuctions";
            this.dgvWatchedAuctions.ReadOnly = true;
            this.dgvWatchedAuctions.RowHeadersVisible = false;
            this.dgvWatchedAuctions.RowHeadersWidth = 51;
            this.dgvWatchedAuctions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWatchedAuctions.Size = new System.Drawing.Size(822, 361);
            this.dgvWatchedAuctions.TabIndex = 0;
            // 
            // btnOpenSelected
            // 
            this.btnOpenSelected.Location = new System.Drawing.Point(16, 452);
            this.btnOpenSelected.Name = "btnOpenSelected";
            this.btnOpenSelected.Size = new System.Drawing.Size(210, 38);
            this.btnOpenSelected.TabIndex = 2;
            this.btnOpenSelected.Text = "Seçili Kaydı Görüntüle";
            this.btnOpenSelected.UseVisualStyleBackColor = true;
            this.btnOpenSelected.Click += new System.EventHandler(this.btnOpenSelected_Click);
            // 
            // btnRemoveSelected
            // 
            this.btnRemoveSelected.Location = new System.Drawing.Point(238, 452);
            this.btnRemoveSelected.Name = "btnRemoveSelected";
            this.btnRemoveSelected.Size = new System.Drawing.Size(210, 38);
            this.btnRemoveSelected.TabIndex = 1;
            this.btnRemoveSelected.Text = "Favoriden / Takipten Çıkar";
            this.btnRemoveSelected.UseVisualStyleBackColor = true;
            this.btnRemoveSelected.Click += new System.EventHandler(this.btnRemoveSelected_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(716, 452);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 38);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // FavoritesAndFollowsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 506);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnRemoveSelected);
            this.Controls.Add(this.btnOpenSelected);
            this.Controls.Add(this.tabFavMain);
            this.Controls.Add(this.lblHeader);
            this.Name = "FavoritesAndFollowsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Favoriler & Takip Listesi";
            this.Load += new System.EventHandler(this.FavoritesAndFollowsForm_Load);
            this.tabFavMain.ResumeLayout(false);
            this.tabFavProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavProducts)).EndInit();
            this.tabFollowedSellers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFollowedSellers)).EndInit();
            this.tabWatchedAuctions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWatchedAuctions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TabControl tabFavMain;
        private System.Windows.Forms.TabPage tabFavProducts;
        private System.Windows.Forms.DataGridView dgvFavProducts;
        private System.Windows.Forms.TabPage tabFollowedSellers;
        private System.Windows.Forms.DataGridView dgvFollowedSellers;
        private System.Windows.Forms.TabPage tabWatchedAuctions;
        private System.Windows.Forms.DataGridView dgvWatchedAuctions;
        private System.Windows.Forms.Button btnOpenSelected;
        private System.Windows.Forms.Button btnRemoveSelected;
        private System.Windows.Forms.Button btnRefresh;
    }
}