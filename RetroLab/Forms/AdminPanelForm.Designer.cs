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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblAdmin = new System.Windows.Forms.Label();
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
            this.tabDisputesFourEyes = new System.Windows.Forms.TabPage();
            this.btnExecuteDispute = new System.Windows.Forms.Button();
            this.btnDecideDispute = new System.Windows.Forms.Button();
            this.numBuyerRefundPct = new System.Windows.Forms.NumericUpDown();
            this.lblRefundPct = new System.Windows.Forms.Label();
            this.dgvAdminDisputes = new System.Windows.Forms.DataGridView();
            this.tabComplaintsUsers = new System.Windows.Forms.TabPage();
            this.btnGrantReapply = new System.Windows.Forms.Button();
            this.btnRevokeSeller = new System.Windows.Forms.Button();
            this.btnToggleSuspend = new System.Windows.Forms.Button();
            this.btnVerifyIban = new System.Windows.Forms.Button();
            this.dgvFlaggedUsers = new System.Windows.Forms.DataGridView();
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
            this.tabSystemParams = new System.Windows.Forms.TabPage();
            this.btnSaveParam = new System.Windows.Forms.Button();
            this.txtParamNewValue = new System.Windows.Forms.TextBox();
            this.lblParamVal = new System.Windows.Forms.Label();
            this.dgvSystemParams = new System.Windows.Forms.DataGridView();
            this.tabAuditLogs = new System.Windows.Forms.TabPage();
            this.dgvAuditLogs = new System.Windows.Forms.DataGridView();
            this.pnlTopBar.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabSellers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellers)).BeginInit();
            this.tabRare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRare)).BeginInit();
            this.tabAuctions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).BeginInit();
            this.tabDisputesFourEyes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerRefundPct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminDisputes)).BeginInit();
            this.tabComplaintsUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlaggedUsers)).BeginInit();
            this.tabAdmins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).BeginInit();
            this.tabSystemParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemParams)).BeginInit();
            this.tabAuditLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.btnLogout);
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.lblAdmin);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1160, 62);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Location = new System.Drawing.Point(1038, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(106, 38);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(922, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(16, 19);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(165, 16);
            this.lblAdmin.TabIndex = 2;
            this.lblAdmin.Text = "RetroLab Yönetim Merkezi";
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.Controls.Add(this.tabSellers);
            this.tabMain.Controls.Add(this.tabRare);
            this.tabMain.Controls.Add(this.tabAuctions);
            this.tabMain.Controls.Add(this.tabDisputesFourEyes);
            this.tabMain.Controls.Add(this.tabComplaintsUsers);
            this.tabMain.Controls.Add(this.tabAdmins);
            this.tabMain.Controls.Add(this.tabSystemParams);
            this.tabMain.Controls.Add(this.tabAuditLogs);
            this.tabMain.Location = new System.Drawing.Point(14, 74);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1132, 580);
            this.tabMain.TabIndex = 0;
            // 
            // tabSellers
            // 
            this.tabSellers.Controls.Add(this.dgvSellers);
            this.tabSellers.Controls.Add(this.btnApproveSeller);
            this.tabSellers.Controls.Add(this.btnRejectSeller);
            this.tabSellers.Location = new System.Drawing.Point(4, 25);
            this.tabSellers.Name = "tabSellers";
            this.tabSellers.Size = new System.Drawing.Size(1124, 551);
            this.tabSellers.TabIndex = 0;
            this.tabSellers.Text = "Mağaza Başvuruları";
            this.tabSellers.UseVisualStyleBackColor = true;
            // 
            // dgvSellers
            // 
            this.dgvSellers.AllowUserToAddRows = false;
            this.dgvSellers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSellers.ColumnHeadersHeight = 34;
            this.dgvSellers.Location = new System.Drawing.Point(12, 12);
            this.dgvSellers.MultiSelect = false;
            this.dgvSellers.Name = "dgvSellers";
            this.dgvSellers.ReadOnly = true;
            this.dgvSellers.RowHeadersVisible = false;
            this.dgvSellers.RowHeadersWidth = 51;
            this.dgvSellers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSellers.Size = new System.Drawing.Size(1100, 475);
            this.dgvSellers.TabIndex = 0;
            // 
            // btnApproveSeller
            // 
            this.btnApproveSeller.Location = new System.Drawing.Point(12, 498);
            this.btnApproveSeller.Name = "btnApproveSeller";
            this.btnApproveSeller.Size = new System.Drawing.Size(195, 42);
            this.btnApproveSeller.TabIndex = 1;
            this.btnApproveSeller.Text = "Başvuruyu Onayla";
            this.btnApproveSeller.UseVisualStyleBackColor = true;
            this.btnApproveSeller.Click += new System.EventHandler(this.btnApproveSeller_Click);
            // 
            // btnRejectSeller
            // 
            this.btnRejectSeller.Location = new System.Drawing.Point(218, 498);
            this.btnRejectSeller.Name = "btnRejectSeller";
            this.btnRejectSeller.Size = new System.Drawing.Size(215, 42);
            this.btnRejectSeller.TabIndex = 2;
            this.btnRejectSeller.Text = "Gerekçeli Reddet";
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
            this.tabRare.Size = new System.Drawing.Size(1124, 551);
            this.tabRare.TabIndex = 1;
            this.tabRare.Text = "Nadir Eser & Revizyon";
            this.tabRare.UseVisualStyleBackColor = true;
            // 
            // btnRevokeCertificate
            // 
            this.btnRevokeCertificate.Location = new System.Drawing.Point(565, 475);
            this.btnRevokeCertificate.Name = "btnRevokeCertificate";
            this.btnRevokeCertificate.Size = new System.Drawing.Size(175, 48);
            this.btnRevokeCertificate.TabIndex = 0;
            this.btnRevokeCertificate.Text = "Onaylı Sertifikayı İptal Et";
            this.btnRevokeCertificate.UseVisualStyleBackColor = true;
            // 
            // chkCritImages
            // 
            this.chkCritImages.AutoSize = true;
            this.chkCritImages.Location = new System.Drawing.Point(14, 488);
            this.chkCritImages.Name = "chkCritImages";
            this.chkCritImages.Size = new System.Drawing.Size(244, 20);
            this.chkCritImages.TabIndex = 1;
            this.chkCritImages.Text = "4. Durum ve Özgünlük Görseli Yeterli";
            this.chkCritImages.UseVisualStyleBackColor = true;
            // 
            // chkCritValue
            // 
            this.chkCritValue.AutoSize = true;
            this.chkCritValue.Location = new System.Drawing.Point(14, 462);
            this.chkCritValue.Name = "chkCritValue";
            this.chkCritValue.Size = new System.Drawing.Size(207, 20);
            this.chkCritValue.TabIndex = 2;
            this.chkCritValue.Text = "3. Değer Tespiti ve Gerekçesi";
            this.chkCritValue.UseVisualStyleBackColor = true;
            // 
            // chkCritExpert
            // 
            this.chkCritExpert.AutoSize = true;
            this.chkCritExpert.Location = new System.Drawing.Point(14, 436);
            this.chkCritExpert.Name = "chkCritExpert";
            this.chkCritExpert.Size = new System.Drawing.Size(145, 20);
            this.chkCritExpert.TabIndex = 3;
            this.chkCritExpert.Text = "2. Ekspertiz Raporu";
            this.chkCritExpert.UseVisualStyleBackColor = true;
            // 
            // chkCritOrigin
            // 
            this.chkCritOrigin.AutoSize = true;
            this.chkCritOrigin.Location = new System.Drawing.Point(14, 410);
            this.chkCritOrigin.Name = "chkCritOrigin";
            this.chkCritOrigin.Size = new System.Drawing.Size(163, 20);
            this.chkCritOrigin.TabIndex = 4;
            this.chkCritOrigin.Text = "1. Menşe Doğrulaması";
            this.chkCritOrigin.UseVisualStyleBackColor = true;
            // 
            // dgvRare
            // 
            this.dgvRare.AllowUserToAddRows = false;
            this.dgvRare.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRare.ColumnHeadersHeight = 34;
            this.dgvRare.Location = new System.Drawing.Point(12, 12);
            this.dgvRare.MultiSelect = false;
            this.dgvRare.Name = "dgvRare";
            this.dgvRare.ReadOnly = true;
            this.dgvRare.RowHeadersVisible = false;
            this.dgvRare.RowHeadersWidth = 51;
            this.dgvRare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRare.Size = new System.Drawing.Size(1100, 385);
            this.dgvRare.TabIndex = 5;
            // 
            // lblCert
            // 
            this.lblCert.AutoSize = true;
            this.lblCert.Location = new System.Drawing.Point(565, 415);
            this.lblCert.Name = "lblCert";
            this.lblCert.Size = new System.Drawing.Size(195, 16);
            this.lblCert.TabIndex = 6;
            this.lblCert.Text = "Sertifika Kodu (boşsa otomatik):";
            // 
            // txtCertificate
            // 
            this.txtCertificate.Location = new System.Drawing.Point(775, 412);
            this.txtCertificate.MaxLength = 50;
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(335, 22);
            this.txtCertificate.TabIndex = 7;
            // 
            // btnApproveRare
            // 
            this.btnApproveRare.Location = new System.Drawing.Point(748, 475);
            this.btnApproveRare.Name = "btnApproveRare";
            this.btnApproveRare.Size = new System.Drawing.Size(178, 48);
            this.btnApproveRare.TabIndex = 8;
            this.btnApproveRare.Text = "Nadir Eser Olarak Onayla";
            this.btnApproveRare.UseVisualStyleBackColor = true;
            this.btnApproveRare.Click += new System.EventHandler(this.btnApproveRare_Click);
            // 
            // btnRejectRare
            // 
            this.btnRejectRare.Location = new System.Drawing.Point(932, 475);
            this.btnRejectRare.Name = "btnRejectRare";
            this.btnRejectRare.Size = new System.Drawing.Size(178, 48);
            this.btnRejectRare.TabIndex = 9;
            this.btnRejectRare.Text = "Talebi / Revizyonu Reddet";
            this.btnRejectRare.UseVisualStyleBackColor = true;
            this.btnRejectRare.Click += new System.EventHandler(this.btnRejectRare_Click);
            // 
            // tabAuctions
            // 
            this.tabAuctions.Controls.Add(this.btnCancelAuction);
            this.tabAuctions.Controls.Add(this.dgvAuctions);
            this.tabAuctions.Location = new System.Drawing.Point(4, 25);
            this.tabAuctions.Name = "tabAuctions";
            this.tabAuctions.Size = new System.Drawing.Size(1124, 551);
            this.tabAuctions.TabIndex = 2;
            this.tabAuctions.Text = "Müzayede Denetimi";
            this.tabAuctions.UseVisualStyleBackColor = true;
            // 
            // btnCancelAuction
            // 
            this.btnCancelAuction.Location = new System.Drawing.Point(854, 498);
            this.btnCancelAuction.Name = "btnCancelAuction";
            this.btnCancelAuction.Size = new System.Drawing.Size(258, 42);
            this.btnCancelAuction.TabIndex = 0;
            this.btnCancelAuction.Text = "Müzayedeyi İptal Et ve Teminat İade";
            this.btnCancelAuction.UseVisualStyleBackColor = true;
            // 
            // dgvAuctions
            // 
            this.dgvAuctions.AllowUserToAddRows = false;
            this.dgvAuctions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuctions.ColumnHeadersHeight = 34;
            this.dgvAuctions.Location = new System.Drawing.Point(12, 12);
            this.dgvAuctions.MultiSelect = false;
            this.dgvAuctions.Name = "dgvAuctions";
            this.dgvAuctions.ReadOnly = true;
            this.dgvAuctions.RowHeadersVisible = false;
            this.dgvAuctions.RowHeadersWidth = 51;
            this.dgvAuctions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuctions.Size = new System.Drawing.Size(1100, 475);
            this.dgvAuctions.TabIndex = 1;
            // 
            // tabDisputesFourEyes
            // 
            this.tabDisputesFourEyes.Controls.Add(this.btnExecuteDispute);
            this.tabDisputesFourEyes.Controls.Add(this.btnDecideDispute);
            this.tabDisputesFourEyes.Controls.Add(this.numBuyerRefundPct);
            this.tabDisputesFourEyes.Controls.Add(this.lblRefundPct);
            this.tabDisputesFourEyes.Controls.Add(this.dgvAdminDisputes);
            this.tabDisputesFourEyes.Location = new System.Drawing.Point(4, 25);
            this.tabDisputesFourEyes.Name = "tabDisputesFourEyes";
            this.tabDisputesFourEyes.Size = new System.Drawing.Size(1124, 551);
            this.tabDisputesFourEyes.TabIndex = 3;
            this.tabDisputesFourEyes.Text = "Anlaşmazlık & Dört Göz";
            this.tabDisputesFourEyes.UseVisualStyleBackColor = true;
            // 
            // btnExecuteDispute
            // 
            this.btnExecuteDispute.Location = new System.Drawing.Point(785, 496);
            this.btnExecuteDispute.Name = "btnExecuteDispute";
            this.btnExecuteDispute.Size = new System.Drawing.Size(327, 42);
            this.btnExecuteDispute.TabIndex = 0;
            this.btnExecuteDispute.Text = "2. Aşama: Farklı Admin Onayıyla Uygula (Dört Göz)";
            this.btnExecuteDispute.UseVisualStyleBackColor = true;
            // 
            // btnDecideDispute
            // 
            this.btnDecideDispute.Location = new System.Drawing.Point(515, 496);
            this.btnDecideDispute.Name = "btnDecideDispute";
            this.btnDecideDispute.Size = new System.Drawing.Size(260, 42);
            this.btnDecideDispute.TabIndex = 1;
            this.btnDecideDispute.Text = "1. Aşama: Moderasyon Kararı Ver";
            this.btnDecideDispute.UseVisualStyleBackColor = true;
            // 
            // numBuyerRefundPct
            // 
            this.numBuyerRefundPct.Location = new System.Drawing.Point(410, 505);
            this.numBuyerRefundPct.Name = "numBuyerRefundPct";
            this.numBuyerRefundPct.Size = new System.Drawing.Size(80, 22);
            this.numBuyerRefundPct.TabIndex = 2;
            this.numBuyerRefundPct.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblRefundPct
            // 
            this.lblRefundPct.AutoSize = true;
            this.lblRefundPct.Location = new System.Drawing.Point(14, 508);
            this.lblRefundPct.Name = "lblRefundPct";
            this.lblRefundPct.Size = new System.Drawing.Size(367, 16);
            this.lblRefundPct.TabIndex = 3;
            this.lblRefundPct.Text = "Alıcı İade Oranı (%100 Tam İade / %0 Satıcıya / %1-99 Kısmi):";
            // 
            // dgvAdminDisputes
            // 
            this.dgvAdminDisputes.AllowUserToAddRows = false;
            this.dgvAdminDisputes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminDisputes.ColumnHeadersHeight = 34;
            this.dgvAdminDisputes.Location = new System.Drawing.Point(12, 12);
            this.dgvAdminDisputes.MultiSelect = false;
            this.dgvAdminDisputes.Name = "dgvAdminDisputes";
            this.dgvAdminDisputes.ReadOnly = true;
            this.dgvAdminDisputes.RowHeadersVisible = false;
            this.dgvAdminDisputes.RowHeadersWidth = 51;
            this.dgvAdminDisputes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminDisputes.Size = new System.Drawing.Size(1100, 470);
            this.dgvAdminDisputes.TabIndex = 4;
            // 
            // tabComplaintsUsers
            // 
            this.tabComplaintsUsers.Controls.Add(this.btnGrantReapply);
            this.tabComplaintsUsers.Controls.Add(this.btnRevokeSeller);
            this.tabComplaintsUsers.Controls.Add(this.btnToggleSuspend);
            this.tabComplaintsUsers.Controls.Add(this.btnVerifyIban);
            this.tabComplaintsUsers.Controls.Add(this.dgvFlaggedUsers);
            this.tabComplaintsUsers.Location = new System.Drawing.Point(4, 25);
            this.tabComplaintsUsers.Name = "tabComplaintsUsers";
            this.tabComplaintsUsers.Size = new System.Drawing.Size(1124, 551);
            this.tabComplaintsUsers.TabIndex = 4;
            this.tabComplaintsUsers.Text = "İhlal, IBAN & Mağaza Yönetimi";
            this.tabComplaintsUsers.UseVisualStyleBackColor = true;
            // 
            // btnGrantReapply
            // 
            this.btnGrantReapply.Location = new System.Drawing.Point(748, 496);
            this.btnGrantReapply.Name = "btnGrantReapply";
            this.btnGrantReapply.Size = new System.Drawing.Size(265, 42);
            this.btnGrantReapply.TabIndex = 0;
            this.btnGrantReapply.Text = "Ana Admin: 90 Gün İstisnası Tanı";
            this.btnGrantReapply.UseVisualStyleBackColor = true;
            // 
            // btnRevokeSeller
            // 
            this.btnRevokeSeller.Location = new System.Drawing.Point(478, 496);
            this.btnRevokeSeller.Name = "btnRevokeSeller";
            this.btnRevokeSeller.Size = new System.Drawing.Size(260, 42);
            this.btnRevokeSeller.TabIndex = 1;
            this.btnRevokeSeller.Text = "Satıcı Yetkisini Geri Al (90 Gün Kuralı)";
            this.btnRevokeSeller.UseVisualStyleBackColor = true;
            // 
            // btnToggleSuspend
            // 
            this.btnToggleSuspend.Location = new System.Drawing.Point(238, 496);
            this.btnToggleSuspend.Name = "btnToggleSuspend";
            this.btnToggleSuspend.Size = new System.Drawing.Size(230, 42);
            this.btnToggleSuspend.TabIndex = 2;
            this.btnToggleSuspend.Text = "Hesabı Askıya Al / Askıyı Kaldır";
            this.btnToggleSuspend.UseVisualStyleBackColor = true;
            // 
            // btnVerifyIban
            // 
            this.btnVerifyIban.Location = new System.Drawing.Point(12, 496);
            this.btnVerifyIban.Name = "btnVerifyIban";
            this.btnVerifyIban.Size = new System.Drawing.Size(215, 42);
            this.btnVerifyIban.TabIndex = 3;
            this.btnVerifyIban.Text = "Satıcı IBAN Bilgisini Onayla";
            this.btnVerifyIban.UseVisualStyleBackColor = true;
            // 
            // dgvFlaggedUsers
            // 
            this.dgvFlaggedUsers.AllowUserToAddRows = false;
            this.dgvFlaggedUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlaggedUsers.ColumnHeadersHeight = 34;
            this.dgvFlaggedUsers.Location = new System.Drawing.Point(12, 12);
            this.dgvFlaggedUsers.MultiSelect = false;
            this.dgvFlaggedUsers.Name = "dgvFlaggedUsers";
            this.dgvFlaggedUsers.ReadOnly = true;
            this.dgvFlaggedUsers.RowHeadersVisible = false;
            this.dgvFlaggedUsers.RowHeadersWidth = 51;
            this.dgvFlaggedUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlaggedUsers.Size = new System.Drawing.Size(1100, 470);
            this.dgvFlaggedUsers.TabIndex = 4;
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
            this.tabAdmins.Size = new System.Drawing.Size(1124, 551);
            this.tabAdmins.TabIndex = 5;
            this.tabAdmins.Text = "Admin & Rol Yönetimi";
            this.tabAdmins.UseVisualStyleBackColor = true;
            // 
            // btnRevokeAdmin
            // 
            this.btnRevokeAdmin.Location = new System.Drawing.Point(958, 415);
            this.btnRevokeAdmin.Name = "btnRevokeAdmin";
            this.btnRevokeAdmin.Size = new System.Drawing.Size(154, 44);
            this.btnRevokeAdmin.TabIndex = 0;
            this.btnRevokeAdmin.Text = "Yetki Al / Askıya Al";
            this.btnRevokeAdmin.UseVisualStyleBackColor = true;
            // 
            // btnChangeRole
            // 
            this.btnChangeRole.Location = new System.Drawing.Point(790, 415);
            this.btnChangeRole.Name = "btnChangeRole";
            this.btnChangeRole.Size = new System.Drawing.Size(160, 44);
            this.btnChangeRole.TabIndex = 1;
            this.btnChangeRole.Text = "Yetkisini Güncelle";
            this.btnChangeRole.UseVisualStyleBackColor = true;
            // 
            // btnAddAdmin
            // 
            this.btnAddAdmin.Location = new System.Drawing.Point(630, 415);
            this.btnAddAdmin.Name = "btnAddAdmin";
            this.btnAddAdmin.Size = new System.Drawing.Size(150, 44);
            this.btnAddAdmin.TabIndex = 2;
            this.btnAddAdmin.Text = "Yeni Yetkili Ekle";
            this.btnAddAdmin.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(310, 420);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Yetki Rolü:";
            // 
            // cmbAdminRole
            // 
            this.cmbAdminRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdminRole.Location = new System.Drawing.Point(390, 416);
            this.cmbAdminRole.Name = "cmbAdminRole";
            this.cmbAdminRole.Size = new System.Drawing.Size(210, 24);
            this.cmbAdminRole.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 492);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Şifre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 456);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "E-posta:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 420);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Ad Soyad:";
            // 
            // txtAdminPass
            // 
            this.txtAdminPass.Location = new System.Drawing.Point(90, 489);
            this.txtAdminPass.Name = "txtAdminPass";
            this.txtAdminPass.PasswordChar = '*';
            this.txtAdminPass.Size = new System.Drawing.Size(185, 22);
            this.txtAdminPass.TabIndex = 8;
            // 
            // txtAdminEmail
            // 
            this.txtAdminEmail.Location = new System.Drawing.Point(90, 453);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(185, 22);
            this.txtAdminEmail.TabIndex = 9;
            // 
            // txtAdminName
            // 
            this.txtAdminName.Location = new System.Drawing.Point(90, 417);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.Size = new System.Drawing.Size(185, 22);
            this.txtAdminName.TabIndex = 10;
            // 
            // dgvAdmins
            // 
            this.dgvAdmins.AllowUserToAddRows = false;
            this.dgvAdmins.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdmins.ColumnHeadersHeight = 34;
            this.dgvAdmins.Location = new System.Drawing.Point(12, 12);
            this.dgvAdmins.MultiSelect = false;
            this.dgvAdmins.Name = "dgvAdmins";
            this.dgvAdmins.ReadOnly = true;
            this.dgvAdmins.RowHeadersVisible = false;
            this.dgvAdmins.RowHeadersWidth = 51;
            this.dgvAdmins.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmins.Size = new System.Drawing.Size(1100, 390);
            this.dgvAdmins.TabIndex = 11;
            // 
            // tabSystemParams
            // 
            this.tabSystemParams.Controls.Add(this.btnSaveParam);
            this.tabSystemParams.Controls.Add(this.txtParamNewValue);
            this.tabSystemParams.Controls.Add(this.lblParamVal);
            this.tabSystemParams.Controls.Add(this.dgvSystemParams);
            this.tabSystemParams.Location = new System.Drawing.Point(4, 25);
            this.tabSystemParams.Name = "tabSystemParams";
            this.tabSystemParams.Size = new System.Drawing.Size(1124, 551);
            this.tabSystemParams.TabIndex = 6;
            this.tabSystemParams.Text = "Sistem Ayarları";
            this.tabSystemParams.UseVisualStyleBackColor = true;
            // 
            // btnSaveParam
            // 
            this.btnSaveParam.Location = new System.Drawing.Point(380, 496);
            this.btnSaveParam.Name = "btnSaveParam";
            this.btnSaveParam.Size = new System.Drawing.Size(210, 42);
            this.btnSaveParam.TabIndex = 0;
            this.btnSaveParam.Text = "Parametreyi Kaydet (Loglu)";
            this.btnSaveParam.UseVisualStyleBackColor = true;
            // 
            // txtParamNewValue
            // 
            this.txtParamNewValue.Location = new System.Drawing.Point(205, 503);
            this.txtParamNewValue.Name = "txtParamNewValue";
            this.txtParamNewValue.Size = new System.Drawing.Size(160, 22);
            this.txtParamNewValue.TabIndex = 1;
            // 
            // lblParamVal
            // 
            this.lblParamVal.AutoSize = true;
            this.lblParamVal.Location = new System.Drawing.Point(14, 506);
            this.lblParamVal.Name = "lblParamVal";
            this.lblParamVal.Size = new System.Drawing.Size(183, 16);
            this.lblParamVal.TabIndex = 2;
            this.lblParamVal.Text = "Seçili Parametre Yeni Değeri:";
            // 
            // dgvSystemParams
            // 
            this.dgvSystemParams.AllowUserToAddRows = false;
            this.dgvSystemParams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSystemParams.ColumnHeadersHeight = 34;
            this.dgvSystemParams.Location = new System.Drawing.Point(12, 12);
            this.dgvSystemParams.MultiSelect = false;
            this.dgvSystemParams.Name = "dgvSystemParams";
            this.dgvSystemParams.ReadOnly = true;
            this.dgvSystemParams.RowHeadersVisible = false;
            this.dgvSystemParams.RowHeadersWidth = 51;
            this.dgvSystemParams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSystemParams.Size = new System.Drawing.Size(1100, 470);
            this.dgvSystemParams.TabIndex = 3;
            // 
            // tabAuditLogs
            // 
            this.tabAuditLogs.Controls.Add(this.dgvAuditLogs);
            this.tabAuditLogs.Location = new System.Drawing.Point(4, 25);
            this.tabAuditLogs.Name = "tabAuditLogs";
            this.tabAuditLogs.Size = new System.Drawing.Size(1124, 551);
            this.tabAuditLogs.TabIndex = 7;
            this.tabAuditLogs.Text = "Denetim Kayıtları";
            this.tabAuditLogs.UseVisualStyleBackColor = true;
            // 
            // dgvAuditLogs
            // 
            this.dgvAuditLogs.AllowUserToAddRows = false;
            this.dgvAuditLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuditLogs.ColumnHeadersHeight = 34;
            this.dgvAuditLogs.Location = new System.Drawing.Point(12, 12);
            this.dgvAuditLogs.Name = "dgvAuditLogs";
            this.dgvAuditLogs.ReadOnly = true;
            this.dgvAuditLogs.RowHeadersVisible = false;
            this.dgvAuditLogs.RowHeadersWidth = 51;
            this.dgvAuditLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuditLogs.Size = new System.Drawing.Size(1100, 526);
            this.dgvAuditLogs.TabIndex = 0;
            // 
            // AdminPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 668);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlTopBar);
            this.Name = "AdminPanelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RetroLab - Yönetici & Moderasyon Paneli";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AdminPanelForm_FormClosed);
            this.Load += new System.EventHandler(this.AdminPanelForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabSellers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSellers)).EndInit();
            this.tabRare.ResumeLayout(false);
            this.tabRare.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRare)).EndInit();
            this.tabAuctions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuctions)).EndInit();
            this.tabDisputesFourEyes.ResumeLayout(false);
            this.tabDisputesFourEyes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerRefundPct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminDisputes)).EndInit();
            this.tabComplaintsUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlaggedUsers)).EndInit();
            this.tabAdmins.ResumeLayout(false);
            this.tabAdmins.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).EndInit();
            this.tabSystemParams.ResumeLayout(false);
            this.tabSystemParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemParams)).EndInit();
            this.tabAuditLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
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
        private System.Windows.Forms.TabPage tabDisputesFourEyes;
        private System.Windows.Forms.DataGridView dgvAdminDisputes;
        private System.Windows.Forms.Label lblRefundPct;
        private System.Windows.Forms.NumericUpDown numBuyerRefundPct;
        private System.Windows.Forms.Button btnDecideDispute;
        private System.Windows.Forms.Button btnExecuteDispute;
        private System.Windows.Forms.TabPage tabComplaintsUsers;
        private System.Windows.Forms.DataGridView dgvFlaggedUsers;
        private System.Windows.Forms.Button btnVerifyIban;
        private System.Windows.Forms.Button btnToggleSuspend;
        private System.Windows.Forms.Button btnRevokeSeller;
        private System.Windows.Forms.Button btnGrantReapply;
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
        private System.Windows.Forms.TabPage tabSystemParams;
        private System.Windows.Forms.DataGridView dgvSystemParams;
        private System.Windows.Forms.Label lblParamVal;
        private System.Windows.Forms.TextBox txtParamNewValue;
        private System.Windows.Forms.Button btnSaveParam;
        private System.Windows.Forms.TabPage tabAuditLogs;
        private System.Windows.Forms.DataGridView dgvAuditLogs;
    }
}