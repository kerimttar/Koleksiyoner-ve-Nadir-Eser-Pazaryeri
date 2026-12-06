namespace RetroLab.Forms
{
    partial class AdminPanelForm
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
            this.lblAdmin = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabSellers = new System.Windows.Forms.TabPage();
            this.dgvSellers = new System.Windows.Forms.DataGridView();
            this.btnApproveSeller = new System.Windows.Forms.Button();
            this.btnRejectSeller = new System.Windows.Forms.Button();
            this.tabRare = new System.Windows.Forms.TabPage();
            this.dgvRare = new System.Windows.Forms.DataGridView();
            this.lblCert = new System.Windows.Forms.Label();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.btnApproveRare = new System.Windows.Forms.Button();
            this.btnRejectRare = new System.Windows.Forms.Button();
            this.tabMain.SuspendLayout();
            this.tabSellers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellers)).BeginInit();
            this.tabRare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRare)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(12, 18);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(60, 16);
            this.lblAdmin.TabIndex = 0;
            this.lblAdmin.Text = "Yönetici";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(762, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(878, 10);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(110, 32);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabSellers);
            this.tabMain.Controls.Add(this.tabRare);
            this.tabMain.Location = new System.Drawing.Point(12, 52);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(976, 556);
            this.tabMain.TabIndex = 3;
            // 
            // tabSellers
            // 
            this.tabSellers.Controls.Add(this.dgvSellers);
            this.tabSellers.Controls.Add(this.btnApproveSeller);
            this.tabSellers.Controls.Add(this.btnRejectSeller);
            this.tabSellers.Location = new System.Drawing.Point(4, 25);
            this.tabSellers.Name = "tabSellers";
            this.tabSellers.Padding = new System.Windows.Forms.Padding(3);
            this.tabSellers.Size = new System.Drawing.Size(968, 527);
            this.tabSellers.TabIndex = 0;
            this.tabSellers.Text = "Satıcı Başvuruları";
            this.tabSellers.UseVisualStyleBackColor = true;
            // 
            // dgvSellers
            // 
            this.dgvSellers.AllowUserToAddRows = false;
            this.dgvSellers.AllowUserToDeleteRows = false;
            this.dgvSellers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSellers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSellers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSellers.Location = new System.Drawing.Point(6, 6);
            this.dgvSellers.MultiSelect = false;
            this.dgvSellers.Name = "dgvSellers";
            this.dgvSellers.ReadOnly = true;
            this.dgvSellers.RowHeadersVisible = false;
            this.dgvSellers.RowTemplate.Height = 24;
            this.dgvSellers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSellers.Size = new System.Drawing.Size(956, 462);
            this.dgvSellers.TabIndex = 0;
            // 
            // btnApproveSeller
            // 
            this.btnApproveSeller.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnApproveSeller.Location = new System.Drawing.Point(6, 478);
            this.btnApproveSeller.Name = "btnApproveSeller";
            this.btnApproveSeller.Size = new System.Drawing.Size(180, 40);
            this.btnApproveSeller.TabIndex = 1;
            this.btnApproveSeller.Text = "Başvuruyu Onayla";
            this.btnApproveSeller.UseVisualStyleBackColor = true;
            this.btnApproveSeller.Click += new System.EventHandler(this.btnApproveSeller_Click);
            // 
            // btnRejectSeller
            // 
            this.btnRejectSeller.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRejectSeller.Location = new System.Drawing.Point(196, 478);
            this.btnRejectSeller.Name = "btnRejectSeller";
            this.btnRejectSeller.Size = new System.Drawing.Size(180, 40);
            this.btnRejectSeller.TabIndex = 2;
            this.btnRejectSeller.Text = "Başvuruyu Reddet";
            this.btnRejectSeller.UseVisualStyleBackColor = true;
            this.btnRejectSeller.Click += new System.EventHandler(this.btnRejectSeller_Click);
            // 
            // tabRare
            // 
            this.tabRare.Controls.Add(this.dgvRare);
            this.tabRare.Controls.Add(this.lblCert);
            this.tabRare.Controls.Add(this.txtCertificate);
            this.tabRare.Controls.Add(this.btnApproveRare);
            this.tabRare.Controls.Add(this.btnRejectRare);
            this.tabRare.Location = new System.Drawing.Point(4, 25);
            this.tabRare.Name = "tabRare";
            this.tabRare.Padding = new System.Windows.Forms.Padding(3);
            this.tabRare.Size = new System.Drawing.Size(968, 527);
            this.tabRare.TabIndex = 1;
            this.tabRare.Text = "Nadir Eser Onayları";
            this.tabRare.UseVisualStyleBackColor = true;
            // 
            // dgvRare
            // 
            this.dgvRare.AllowUserToAddRows = false;
            this.dgvRare.AllowUserToDeleteRows = false;
            this.dgvRare.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRare.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRare.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRare.Location = new System.Drawing.Point(6, 6);
            this.dgvRare.MultiSelect = false;
            this.dgvRare.Name = "dgvRare";
            this.dgvRare.ReadOnly = true;
            this.dgvRare.RowHeadersVisible = false;
            this.dgvRare.RowTemplate.Height = 24;
            this.dgvRare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRare.Size = new System.Drawing.Size(956, 462);
            this.dgvRare.TabIndex = 0;
            // 
            // lblCert
            // 
            this.lblCert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCert.AutoSize = true;
            this.lblCert.Location = new System.Drawing.Point(6, 489);
            this.lblCert.Name = "lblCert";
            this.lblCert.Size = new System.Drawing.Size(200, 16);
            this.lblCert.TabIndex = 1;
            this.lblCert.Text = "Sertifika Kodu (boşsa otomatik):";
            // 
            // txtCertificate
            // 
            this.txtCertificate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCertificate.Location = new System.Drawing.Point(212, 486);
            this.txtCertificate.MaxLength = 50;
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(220, 22);
            this.txtCertificate.TabIndex = 2;
            // 
            // btnApproveRare
            // 
            this.btnApproveRare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnApproveRare.Location = new System.Drawing.Point(446, 478);
            this.btnApproveRare.Name = "btnApproveRare";
            this.btnApproveRare.Size = new System.Drawing.Size(250, 40);
            this.btnApproveRare.TabIndex = 3;
            this.btnApproveRare.Text = "Nadir Eser Olarak Onayla";
            this.btnApproveRare.UseVisualStyleBackColor = true;
            this.btnApproveRare.Click += new System.EventHandler(this.btnApproveRare_Click);
            // 
            // btnRejectRare
            // 
            this.btnRejectRare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRejectRare.Location = new System.Drawing.Point(706, 478);
            this.btnRejectRare.Name = "btnRejectRare";
            this.btnRejectRare.Size = new System.Drawing.Size(250, 40);
            this.btnRejectRare.TabIndex = 4;
            this.btnRejectRare.Text = "Nadir Talebini Reddet";
            this.btnRejectRare.UseVisualStyleBackColor = true;
            this.btnRejectRare.Click += new System.EventHandler(this.btnRejectRare_Click);
            // 
            // AdminPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblAdmin);
            this.Name = "AdminPanelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Yönetici Paneli";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminPanelForm_FormClosed);
            this.Load += new System.EventHandler(this.AdminPanelForm_Load);
            this.tabMain.ResumeLayout(false);
            this.tabSellers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellers)).EndInit();
            this.tabRare.ResumeLayout(false);
            this.tabRare.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRare)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSellers;
        private System.Windows.Forms.DataGridView dgvSellers;
        private System.Windows.Forms.Button btnApproveSeller;
        private System.Windows.Forms.Button btnRejectSeller;
        private System.Windows.Forms.TabPage tabRare;
        private System.Windows.Forms.DataGridView dgvRare;
        private System.Windows.Forms.Label lblCert;
        private System.Windows.Forms.TextBox txtCertificate;
        private System.Windows.Forms.Button btnApproveRare;
        private System.Windows.Forms.Button btnRejectRare;
    }
}
