namespace RetroLab.Forms
{
    partial class FavoritesAndFollowsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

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

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(16, 14);
            this.lblHeader.Text = "Favorilerim & Takip Listem (Ürün, Satıcı, Müzayede)";

            this.tabFavMain.Controls.Add(this.tabFavProducts);
            this.tabFavMain.Controls.Add(this.tabFollowedSellers);
            this.tabFavMain.Controls.Add(this.tabWatchedAuctions);
            this.tabFavMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabFavMain.Location = new System.Drawing.Point(16, 50);
            this.tabFavMain.Size = new System.Drawing.Size(830, 390);

            this.tabFavProducts.Controls.Add(this.dgvFavProducts);
            this.tabFavProducts.Text = "Favori Ürünler";
            SetupGrid(this.dgvFavProducts);
            this.dgvFavProducts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) btnOpenSelected_Click(s, e); };

            this.tabFollowedSellers.Controls.Add(this.dgvFollowedSellers);
            this.tabFollowedSellers.Text = "Takip Edilen Satıcılar";
            SetupGrid(this.dgvFollowedSellers);
            this.dgvFollowedSellers.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) btnOpenSelected_Click(s, e); };

            this.tabWatchedAuctions.Controls.Add(this.dgvWatchedAuctions);
            this.tabWatchedAuctions.Text = "Takip Edilen Müzayedeler";
            SetupGrid(this.dgvWatchedAuctions);
            this.dgvWatchedAuctions.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) btnOpenSelected_Click(s, e); };

            this.btnOpenSelected.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.btnOpenSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenSelected.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOpenSelected.ForeColor = System.Drawing.Color.White;
            this.btnOpenSelected.Location = new System.Drawing.Point(16, 452);
            this.btnOpenSelected.Size = new System.Drawing.Size(210, 38);
            this.btnOpenSelected.Text = "Seçili Kaydı Görüntüle";
            this.btnOpenSelected.Click += new System.EventHandler(this.btnOpenSelected_Click);

            this.btnRemoveSelected.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnRemoveSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveSelected.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRemoveSelected.ForeColor = System.Drawing.Color.White;
            this.btnRemoveSelected.Location = new System.Drawing.Point(238, 452);
            this.btnRemoveSelected.Size = new System.Drawing.Size(210, 38);
            this.btnRemoveSelected.Text = "Favoriden / Takipten Çıkar";
            this.btnRemoveSelected.Click += new System.EventHandler(this.btnRemoveSelected_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(57, 62, 70);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(716, 452);
            this.btnRefresh.Size = new System.Drawing.Size(130, 38);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(862, 506);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnRemoveSelected);
            this.Controls.Add(this.btnOpenSelected);
            this.Controls.Add(this.tabFavMain);
            this.Controls.Add(this.lblHeader);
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

        private static void SetupGrid(System.Windows.Forms.DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = System.Drawing.Color.White;
            dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        }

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