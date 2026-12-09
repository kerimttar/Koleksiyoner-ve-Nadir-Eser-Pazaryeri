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
            this.btnRevokeCertificate = new System.Windows.Forms.Button();
            this.chkCritImages = new System.Windows.Forms.CheckBox();
            this.chkCritValue = new System.Windows.Forms.CheckBox();
            this.chkCritExpert = new System.Windows.Forms.CheckBox();
            this.chkCritOrigin = new System.Windows.Forms.CheckBox();
            this.dgvRare = new System.Windows.Forms.DataGridView();
            this.lblCert = new System.Windows.Forms.Label();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.btnApproveRare = new System.Windows.Forms.Button();
            this.btnRejectRare = new System.Windows.Forms.Button();
            this.tabAuctions = new System.Windows.Forms.TabPage();
            this.btnCancelAuction = new System.Windows.Forms.Button();
            this.dgvAuctions = new System.Windows.Forms.DataGridView();
            this.tabAdmins = new System.Windows.Forms.TabPage();
            this.btnRevokeAdmin = new System.Windows.Forms.Button();
            this.btnChangeRole = new System.Windows.Forms.Button();
            this.btnAddAdmin = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbAdminRole = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAdminPass = new System.Windows.Forms.TextBox();
            this.txtAdminEmail = new System.Windows.Forms.TextBox();
            this.txtAdminName = new System.Windows.Forms.TextBox();
            this.dgvAdmins = new System.Windows.Forms.DataGridView();
            this.tabAuditLogs = new System.Windows.Forms.TabPage();
            this.dgvAuditLogs = new System.Windows.Forms.DataGridView();
            this.tabMain.SuspendLayout();
            this.tabSellers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellers)).BeginInit();
            this.tabRare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRare)).BeginInit();
            this.tabAuctions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).BeginInit();
            this.tabAdmins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).BeginInit();
            this.tabAuditLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(12, 18);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(55, 16);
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
            this.tabMain.Controls.Add(this.tabAuctions);
            this.tabMain.Controls.Add(this.tabAdmins);
            this.tabMain.Controls.Add(this.tabAuditLogs);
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
            this.dgvSellers.Location = new System.Drawing.Point(3, 6);
            this.dgvSellers.MultiSelect = false;
            this.dgvSellers.Name = "dgvSellers";
            this.dgvSellers.ReadOnly = true;
            this.dgvSellers.RowHeadersVisible = false;
            this.dgvSellers.RowHeadersWidth = 51;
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
            this.tabRare.Controls.Add(this.btnRevokeCertificate);
            this.tabRare.Controls.Add(this.chkCritImages);
            this.tabRare.Controls.Add(this.chkCritValue);
            this.tabRare.Controls.Add(this.chkCritExpert);
            this.tabRare.Controls.Add(this.chkCritOrigin);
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
            // btnRevokeCertificate
            // 
            this.btnRevokeCertificate.Location = new System.Drawing.Point(458, 456);
            this.btnRevokeCertificate.Name = "btnRevokeCertificate";
            this.btnRevokeCertificate.Size = new System.Drawing.Size(162, 51);
            this.btnRevokeCertificate.TabIndex = 9;
            this.btnRevokeCertificate.Text = "Onaylı Sertifikayı İptal Et";
            this.btnRevokeCertificate.UseVisualStyleBackColor = true;
            // 
            // chkCritImages
            // 
            this.chkCritImages.AutoSize = true;
            this.chkCritImages.Location = new System.Drawing.Point(9, 456);
            this.chkCritImages.Name = "chkCritImages";
            this.chkCritImages.Size = new System.Drawing.Size(244, 20);
            this.chkCritImages.TabIndex = 8;
            this.chkCritImages.Text = "4. Durum ve Özgünlük Görseli Yeterli";
            this.chkCritImages.UseVisualStyleBackColor = true;
            // 
            // chkCritValue
            // 
            this.chkCritValue.AutoSize = true;
            this.chkCritValue.Location = new System.Drawing.Point(9, 430);
            this.chkCritValue.Name = "chkCritValue";
            this.chkCritValue.Size = new System.Drawing.Size(207, 20);
            this.chkCritValue.TabIndex = 7;
            this.chkCritValue.Text = "3. Değer Tespiti ve Gerekçesi";
            this.chkCritValue.UseVisualStyleBackColor = true;
            // 
            // chkCritExpert
            // 
            this.chkCritExpert.AutoSize = true;
            this.chkCritExpert.Location = new System.Drawing.Point(9, 404);
            this.chkCritExpert.Name = "chkCritExpert";
            this.chkCritExpert.Size = new System.Drawing.Size(145, 20);
            this.chkCritExpert.TabIndex = 6;
            this.chkCritExpert.Text = "2. Ekspertiz Raporu";
            this.chkCritExpert.UseVisualStyleBackColor = true;
            // 
            // chkCritOrigin
            // 
            this.chkCritOrigin.AutoSize = true;
            this.chkCritOrigin.Location = new System.Drawing.Point(9, 378);
            this.chkCritOrigin.Name = "chkCritOrigin";
            this.chkCritOrigin.Size = new System.Drawing.Size(163, 20);
            this.chkCritOrigin.TabIndex = 5;
            this.chkCritOrigin.Text = "1. Menşe Doğrulaması";
            this.chkCritOrigin.UseVisualStyleBackColor = true;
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
            this.dgvRare.RowHeadersWidth = 51;
            this.dgvRare.RowTemplate.Height = 24;
            this.dgvRare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRare.Size = new System.Drawing.Size(956, 366);
            this.dgvRare.TabIndex = 0;
            // 
            // lblCert
            // 
            this.lblCert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCert.AutoSize = true;
            this.lblCert.Location = new System.Drawing.Point(522, 393);
            this.lblCert.Name = "lblCert";
            this.lblCert.Size = new System.Drawing.Size(195, 16);
            this.lblCert.TabIndex = 1;
            this.lblCert.Text = "Sertifika Kodu (boşsa otomatik):";
            // 
            // txtCertificate
            // 
            this.txtCertificate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCertificate.Location = new System.Drawing.Point(736, 390);
            this.txtCertificate.MaxLength = 50;
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(220, 22);
            this.txtCertificate.TabIndex = 2;
            // 
            // btnApproveRare
            // 
            this.btnApproveRare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnApproveRare.Location = new System.Drawing.Point(626, 456);
            this.btnApproveRare.Name = "btnApproveRare";
            this.btnApproveRare.Size = new System.Drawing.Size(162, 51);
            this.btnApproveRare.TabIndex = 3;
            this.btnApproveRare.Text = "Nadir Eser Olarak Onayla";
            this.btnApproveRare.UseVisualStyleBackColor = true;
            this.btnApproveRare.Click += new System.EventHandler(this.btnApproveRare_Click);
            // 
            // btnRejectRare
            // 
            this.btnRejectRare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRejectRare.Location = new System.Drawing.Point(794, 456);
            this.btnRejectRare.Name = "btnRejectRare";
            this.btnRejectRare.Size = new System.Drawing.Size(162, 51);
            this.btnRejectRare.TabIndex = 4;
            this.btnRejectRare.Text = "Nadirlik Talebini Reddet";
            this.btnRejectRare.UseVisualStyleBackColor = true;
            this.btnRejectRare.Click += new System.EventHandler(this.btnRejectRare_Click);
            // 
            // tabAuctions
            // 
            this.tabAuctions.Controls.Add(this.btnCancelAuction);
            this.tabAuctions.Controls.Add(this.dgvAuctions);
            this.tabAuctions.Location = new System.Drawing.Point(4, 25);
            this.tabAuctions.Name = "tabAuctions";
            this.tabAuctions.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuctions.Size = new System.Drawing.Size(968, 527);
            this.tabAuctions.TabIndex = 2;
            this.tabAuctions.Text = "Müzayede Yönetimi";
            this.tabAuctions.UseVisualStyleBackColor = true;
            // 
            // btnCancelAuction
            // 
            this.btnCancelAuction.Location = new System.Drawing.Point(793, 475);
            this.btnCancelAuction.Name = "btnCancelAuction";
            this.btnCancelAuction.Size = new System.Drawing.Size(166, 46);
            this.btnCancelAuction.TabIndex = 1;
            this.btnCancelAuction.Text = "Müzayedeyi İptal Et / Kaldır";
            this.btnCancelAuction.UseVisualStyleBackColor = true;
            // 
            // dgvAuctions
            // 
            this.dgvAuctions.AllowUserToAddRows = false;
            this.dgvAuctions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuctions.Location = new System.Drawing.Point(3, 6);
            this.dgvAuctions.Name = "dgvAuctions";
            this.dgvAuctions.ReadOnly = true;
            this.dgvAuctions.RowHeadersWidth = 51;
            this.dgvAuctions.RowTemplate.Height = 24;
            this.dgvAuctions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuctions.Size = new System.Drawing.Size(956, 462);
            this.dgvAuctions.TabIndex = 0;
            // 
            // tabAdmins
            // 
            this.tabAdmins.Controls.Add(this.btnRevokeAdmin);
            this.tabAdmins.Controls.Add(this.btnChangeRole);
            this.tabAdmins.Controls.Add(this.btnAddAdmin);
            this.tabAdmins.Controls.Add(this.label4);
            this.tabAdmins.Controls.Add(this.cmbAdminRole);
            this.tabAdmins.Controls.Add(this.label3);
            this.tabAdmins.Controls.Add(this.label2);
            this.tabAdmins.Controls.Add(this.label1);
            this.tabAdmins.Controls.Add(this.txtAdminPass);
            this.tabAdmins.Controls.Add(this.txtAdminEmail);
            this.tabAdmins.Controls.Add(this.txtAdminName);
            this.tabAdmins.Controls.Add(this.dgvAdmins);
            this.tabAdmins.Location = new System.Drawing.Point(4, 25);
            this.tabAdmins.Name = "tabAdmins";
            this.tabAdmins.Padding = new System.Windows.Forms.Padding(3);
            this.tabAdmins.Size = new System.Drawing.Size(968, 527);
            this.tabAdmins.TabIndex = 3;
            this.tabAdmins.Text = "Kullanıcı & Yetkili Yönetimi";
            this.tabAdmins.UseVisualStyleBackColor = true;
            // 
            // btnRevokeAdmin
            // 
            this.btnRevokeAdmin.Location = new System.Drawing.Point(769, 466);
            this.btnRevokeAdmin.Name = "btnRevokeAdmin";
            this.btnRevokeAdmin.Size = new System.Drawing.Size(125, 58);
            this.btnRevokeAdmin.TabIndex = 11;
            this.btnRevokeAdmin.Text = "Yetki Al / Hesabı Askıya Al";
            this.btnRevokeAdmin.UseVisualStyleBackColor = true;
            // 
            // btnChangeRole
            // 
            this.btnChangeRole.Location = new System.Drawing.Point(837, 410);
            this.btnChangeRole.Name = "btnChangeRole";
            this.btnChangeRole.Size = new System.Drawing.Size(125, 50);
            this.btnChangeRole.TabIndex = 10;
            this.btnChangeRole.Text = "Seçilinin Yetkisini Güncelle";
            this.btnChangeRole.UseVisualStyleBackColor = true;
            // 
            // btnAddAdmin
            // 
            this.btnAddAdmin.Location = new System.Drawing.Point(710, 410);
            this.btnAddAdmin.Name = "btnAddAdmin";
            this.btnAddAdmin.Size = new System.Drawing.Size(114, 48);
            this.btnAddAdmin.TabIndex = 9;
            this.btnAddAdmin.Text = "Yetkili Ekle / Ata";
            this.btnAddAdmin.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(276, 413);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Yetki Alanı";
            // 
            // cmbAdminRole
            // 
            this.cmbAdminRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdminRole.FormattingEnabled = true;
            this.cmbAdminRole.Location = new System.Drawing.Point(352, 406);
            this.cmbAdminRole.Name = "cmbAdminRole";
            this.cmbAdminRole.Size = new System.Drawing.Size(161, 24);
            this.cmbAdminRole.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 493);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Şifre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 452);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "E-posta:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 414);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ad Soyad:";
            // 
            // txtAdminPass
            // 
            this.txtAdminPass.Location = new System.Drawing.Point(57, 490);
            this.txtAdminPass.Name = "txtAdminPass";
            this.txtAdminPass.PasswordChar = '*';
            this.txtAdminPass.Size = new System.Drawing.Size(159, 22);
            this.txtAdminPass.TabIndex = 3;
            // 
            // txtAdminEmail
            // 
            this.txtAdminEmail.Location = new System.Drawing.Point(72, 449);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(144, 22);
            this.txtAdminEmail.TabIndex = 2;
            // 
            // txtAdminName
            // 
            this.txtAdminName.Location = new System.Drawing.Point(82, 411);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.Size = new System.Drawing.Size(134, 22);
            this.txtAdminName.TabIndex = 1;
            // 
            // dgvAdmins
            // 
            this.dgvAdmins.AllowUserToAddRows = false;
            this.dgvAdmins.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdmins.Location = new System.Drawing.Point(3, 3);
            this.dgvAdmins.Name = "dgvAdmins";
            this.dgvAdmins.ReadOnly = true;
            this.dgvAdmins.RowHeadersWidth = 51;
            this.dgvAdmins.RowTemplate.Height = 24;
            this.dgvAdmins.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmins.Size = new System.Drawing.Size(956, 387);
            this.dgvAdmins.TabIndex = 0;
            // 
            // tabAuditLogs
            // 
            this.tabAuditLogs.Controls.Add(this.dgvAuditLogs);
            this.tabAuditLogs.Location = new System.Drawing.Point(4, 25);
            this.tabAuditLogs.Name = "tabAuditLogs";
            this.tabAuditLogs.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditLogs.Size = new System.Drawing.Size(968, 527);
            this.tabAuditLogs.TabIndex = 4;
            this.tabAuditLogs.Text = "Denetim Kayıtları";
            this.tabAuditLogs.UseVisualStyleBackColor = true;
            // 
            // dgvAuditLogs
            // 
            this.dgvAuditLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditLogs.Location = new System.Drawing.Point(6, 6);
            this.dgvAuditLogs.Name = "dgvAuditLogs";
            this.dgvAuditLogs.RowHeadersWidth = 51;
            this.dgvAuditLogs.RowTemplate.Height = 24;
            this.dgvAuditLogs.Size = new System.Drawing.Size(956, 515);
            this.dgvAuditLogs.TabIndex = 0;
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
            this.tabAuctions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).EndInit();
            this.tabAdmins.ResumeLayout(false);
            this.tabAdmins.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).EndInit();
            this.tabAuditLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).EndInit();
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
        private System.Windows.Forms.TabPage tabAuctions;
        private System.Windows.Forms.DataGridView dgvAuctions;
        private System.Windows.Forms.Button btnCancelAuction;
        private System.Windows.Forms.TabPage tabAdmins;
        private System.Windows.Forms.TextBox txtAdminEmail;
        private System.Windows.Forms.TextBox txtAdminName;
        private System.Windows.Forms.DataGridView dgvAdmins;
        private System.Windows.Forms.TextBox txtAdminPass;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRevokeAdmin;
        private System.Windows.Forms.Button btnChangeRole;
        private System.Windows.Forms.Button btnAddAdmin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbAdminRole;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkCritImages;
        private System.Windows.Forms.CheckBox chkCritValue;
        private System.Windows.Forms.CheckBox chkCritExpert;
        private System.Windows.Forms.CheckBox chkCritOrigin;
        private System.Windows.Forms.Button btnRevokeCertificate;
        private System.Windows.Forms.TabPage tabAuditLogs;
        private System.Windows.Forms.DataGridView dgvAuditLogs;
    }
}
