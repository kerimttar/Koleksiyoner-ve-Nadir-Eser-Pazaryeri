namespace RetroLab.Forms
{
    partial class StoreProfileForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblStoreTitle = new System.Windows.Forms.Label();
            this.lblStoreMeta = new System.Windows.Forms.Label();
            this.btnFollowToggle = new System.Windows.Forms.Button();
            this.btnMessageStore = new System.Windows.Forms.Button();
            this.tabStore = new System.Windows.Forms.TabControl();
            this.tabListings = new System.Windows.Forms.TabPage();
            this.dgvListings = new System.Windows.Forms.DataGridView();
            this.tabReviews = new System.Windows.Forms.TabPage();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.tabStore.SuspendLayout();
            this.tabListings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListings)).BeginInit();
            this.tabReviews.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.btnMessageStore);
            this.pnlHeader.Controls.Add(this.btnFollowToggle);
            this.pnlHeader.Controls.Add(this.lblStoreMeta);
            this.pnlHeader.Controls.Add(this.lblStoreTitle);
            this.pnlHeader.Location = new System.Drawing.Point(16, 14);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(830, 86);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblStoreTitle
            // 
            this.lblStoreTitle.AutoSize = true;
            this.lblStoreTitle.Location = new System.Drawing.Point(16, 14);
            this.lblStoreTitle.Name = "lblStoreTitle";
            this.lblStoreTitle.Size = new System.Drawing.Size(94, 16);
            this.lblStoreTitle.TabIndex = 0;
            this.lblStoreTitle.Text = "Mağaza Profili";
            // 
            // lblStoreMeta
            // 
            this.lblStoreMeta.AutoSize = true;
            this.lblStoreMeta.Location = new System.Drawing.Point(18, 48);
            this.lblStoreMeta.Name = "lblStoreMeta";
            this.lblStoreMeta.Size = new System.Drawing.Size(149, 16);
            this.lblStoreMeta.TabIndex = 1;
            this.lblStoreMeta.Text = "★ 0.00 / 5.00 | 0 Takipçi";
            // 
            // btnFollowToggle
            // 
            this.btnFollowToggle.Location = new System.Drawing.Point(515, 22);
            this.btnFollowToggle.Name = "btnFollowToggle";
            this.btnFollowToggle.Size = new System.Drawing.Size(155, 40);
            this.btnFollowToggle.TabIndex = 2;
            this.btnFollowToggle.Text = "+ Mağazayı Takip Et";
            this.btnFollowToggle.UseVisualStyleBackColor = true;
            this.btnFollowToggle.Click += new System.EventHandler(this.btnFollowToggle_Click);
            // 
            // btnMessageStore
            // 
            this.btnMessageStore.Location = new System.Drawing.Point(678, 22);
            this.btnMessageStore.Name = "btnMessageStore";
            this.btnMessageStore.Size = new System.Drawing.Size(136, 40);
            this.btnMessageStore.TabIndex = 3;
            this.btnMessageStore.Text = "Satıcıya Sor";
            this.btnMessageStore.UseVisualStyleBackColor = true;
            this.btnMessageStore.Click += new System.EventHandler(this.btnMessageStore_Click);
            // 
            // tabStore
            // 
            this.tabStore.Controls.Add(this.tabListings);
            this.tabStore.Controls.Add(this.tabReviews);
            this.tabStore.Location = new System.Drawing.Point(16, 112);
            this.tabStore.Name = "tabStore";
            this.tabStore.SelectedIndex = 0;
            this.tabStore.Size = new System.Drawing.Size(830, 385);
            this.tabStore.TabIndex = 1;
            // 
            // tabListings
            // 
            this.tabListings.Controls.Add(this.dgvListings);
            this.tabListings.Location = new System.Drawing.Point(4, 25);
            this.tabListings.Name = "tabListings";
            this.tabListings.Padding = new System.Windows.Forms.Padding(8);
            this.tabListings.Size = new System.Drawing.Size(822, 356);
            this.tabListings.TabIndex = 0;
            this.tabListings.Text = "Yayındaki İlanlar";
            this.tabListings.UseVisualStyleBackColor = true;
            // 
            // dgvListings
            // 
            this.dgvListings.AllowUserToAddRows = false;
            this.dgvListings.AllowUserToDeleteRows = false;
            this.dgvListings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListings.Location = new System.Drawing.Point(8, 8);
            this.dgvListings.MultiSelect = false;
            this.dgvListings.Name = "dgvListings";
            this.dgvListings.ReadOnly = true;
            this.dgvListings.RowHeadersVisible = false;
            this.dgvListings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListings.Size = new System.Drawing.Size(806, 340);
            this.dgvListings.TabIndex = 0;
            this.dgvListings.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListings_CellDoubleClick);
            // 
            // tabReviews
            // 
            this.tabReviews.Controls.Add(this.dgvReviews);
            this.tabReviews.Location = new System.Drawing.Point(4, 25);
            this.tabReviews.Name = "tabReviews";
            this.tabReviews.Padding = new System.Windows.Forms.Padding(8);
            this.tabReviews.Size = new System.Drawing.Size(822, 356);
            this.tabReviews.TabIndex = 1;
            this.tabReviews.Text = "Alıcı Değerlendirmeleri";
            this.tabReviews.UseVisualStyleBackColor = true;
            // 
            // dgvReviews
            // 
            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReviews.Location = new System.Drawing.Point(8, 8);
            this.dgvReviews.MultiSelect = false;
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new System.Drawing.Size(806, 340);
            this.dgvReviews.TabIndex = 0;
            // 
            // StoreProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 512);
            this.Controls.Add(this.tabStore);
            this.Controls.Add(this.pnlHeader);
            this.Name = "StoreProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Satıcı Mağaza Profili";
            this.Load += new System.EventHandler(this.StoreProfileForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabStore.ResumeLayout(false);
            this.tabListings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListings)).EndInit();
            this.tabReviews.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblStoreTitle;
        private System.Windows.Forms.Label lblStoreMeta;
        private System.Windows.Forms.Button btnFollowToggle;
        private System.Windows.Forms.Button btnMessageStore;
        private System.Windows.Forms.TabControl tabStore;
        private System.Windows.Forms.TabPage tabListings;
        private System.Windows.Forms.DataGridView dgvListings;
        private System.Windows.Forms.TabPage tabReviews;
        private System.Windows.Forms.DataGridView dgvReviews;
    }
}