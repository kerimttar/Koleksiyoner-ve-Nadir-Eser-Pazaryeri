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
            System.Windows.Forms.DataGridViewCellStyle gridHeader = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTopBar = new System.Windows.Forms.Panel();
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
            this.chkCritOrigin = new System.Windows.Forms.CheckBox();
            this.chkCritExpert = new System.Windows.Forms.CheckBox();
            this.chkCritValue = new System.Windows.Forms.CheckBox();
            this.chkCritImages = new System.Windows.Forms.CheckBox();
            this.lblCert = new System.Windows.Forms.Label();
            this.txtCertificate = new System.Windows.Forms.TextBox();
            this.btnRevokeCertificate = new System.Windows.Forms.Button();
            this.btnApproveRare = new System.Windows.Forms.Button();
            this.btnRejectRare = new System.Windows.Forms.Button();
            this.tabAuctions = new System.Windows.Forms.TabPage();
            this.dgvAuctions = new System.Windows.Forms.DataGridView();
            this.btnCancelAuction = new System.Windows.Forms.Button();
            this.tabDisputesFourEyes = new System.Windows.Forms.TabPage();
            this.dgvAdminDisputes = new System.Windows.Forms.DataGridView();
            this.lblRefundPct = new System.Windows.Forms.Label();
            this.numBuyerRefundPct = new System.Windows.Forms.NumericUpDown();
            this.btnDecideDispute = new System.Windows.Forms.Button();
            this.btnExecuteDispute = new System.Windows.Forms.Button();
            this.tabComplaintsUsers = new System.Windows.Forms.TabPage();
            this.dgvFlaggedUsers = new System.Windows.Forms.DataGridView();
            this.btnVerifyIban = new System.Windows.Forms.Button();
            this.btnToggleSuspend = new System.Windows.Forms.Button();
            this.btnRevokeSeller = new System.Windows.Forms.Button();
            this.btnGrantReapply = new System.Windows.Forms.Button();
            this.tabAdmins = new System.Windows.Forms.TabPage();
            this.dgvAdmins = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAdminName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAdminEmail = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAdminPass = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbAdminRole = new System.Windows.Forms.ComboBox();
            this.btnAddAdmin = new System.Windows.Forms.Button();
            this.btnChangeRole = new System.Windows.Forms.Button();
            this.btnRevokeAdmin = new System.Windows.Forms.Button();
            this.tabSystemParams = new System.Windows.Forms.TabPage();
            this.dgvSystemParams = new System.Windows.Forms.DataGridView();
            this.lblParamVal = new System.Windows.Forms.Label();
            this.txtParamNewValue = new System.Windows.Forms.TextBox();
            this.btnSaveParam = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminDisputes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerRefundPct)).BeginInit();
            this.tabComplaintsUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlaggedUsers)).BeginInit();
            this.tabAdmins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmins)).BeginInit();
            this.tabSystemParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSystemParams)).BeginInit();
            this.tabAuditLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).BeginInit();
            this.SuspendLayout();

            gridHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            gridHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            gridHeader.ForeColor = System.Drawing.Color.White;

            // pnlTopBar
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(40)))), ((int)(((byte)(49)))));
            this.pnlTopBar.Controls.Add(this.btnLogout);
            this.pnlTopBar.Controls.Add(this.btnRefresh);
            this.pnlTopBar.Controls.Add(this.lblAdmin);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1160, 62);
            this.pnlTopBar.TabIndex = 0;

            // lblAdmin
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblAdmin.ForeColor = System.Drawing.Color.White;
            this.lblAdmin.Location = new System.Drawing.Point(16, 19);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(180, 21);
            this.lblAdmin.Text = "RetroLab Yönetim Merkezi";

            // btnRefresh
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(922, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1038, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(106, 38);
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // tabMain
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
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tabMain.Location = new System.Drawing.Point(14, 74);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1132, 580);

            // 1. tabSellers
            this.tabSellers.BackColor = System.Drawing.Color.White;
            this.tabSellers.Controls.Add(this.dgvSellers);
            this.tabSellers.Controls.Add(this.btnApproveSeller);
            this.tabSellers.Controls.Add(this.btnRejectSeller);
            this.tabSellers.Location = new System.Drawing.Point(4, 24);
            this.tabSellers.Name = "tabSellers";
            this.tabSellers.Size = new System.Drawing.Size(1124, 552);
            this.tabSellers.Text = "Mağaza Başvuruları";

            this.dgvSellers.AllowUserToAddRows = false;
            this.dgvSellers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSellers.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvSellers.ColumnHeadersHeight = 34;
            this.dgvSellers.EnableHeadersVisualStyles = false;
            this.dgvSellers.Location = new System.Drawing.Point(12, 12);
            this.dgvSellers.MultiSelect = false;
            this.dgvSellers.Name = "dgvSellers";
            this.dgvSellers.ReadOnly = true;
            this.dgvSellers.RowHeadersVisible = false;
            this.dgvSellers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSellers.Size = new System.Drawing.Size(1100, 475);

            this.btnApproveSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnApproveSeller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveSeller.ForeColor = System.Drawing.Color.White;
            this.btnApproveSeller.Location = new System.Drawing.Point(12, 498);
            this.btnApproveSeller.Name = "btnApproveSeller";
            this.btnApproveSeller.Size = new System.Drawing.Size(195, 42);
            this.btnApproveSeller.Text = "Başvuruyu Onayla";
            this.btnApproveSeller.UseVisualStyleBackColor = false;
            this.btnApproveSeller.Click += new System.EventHandler(this.btnApproveSeller_Click);

            this.btnRejectSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRejectSeller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectSeller.ForeColor = System.Drawing.Color.White;
            this.btnRejectSeller.Location = new System.Drawing.Point(218, 498);
            this.btnRejectSeller.Name = "btnRejectSeller";
            this.btnRejectSeller.Size = new System.Drawing.Size(215, 42);
            this.btnRejectSeller.Text = "Gerekçeli Reddet";
            this.btnRejectSeller.UseVisualStyleBackColor = false;
            this.btnRejectSeller.Click += new System.EventHandler(this.btnRejectSeller_Click);

            // 2. tabRare
            this.tabRare.BackColor = System.Drawing.Color.White;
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
            this.tabRare.Location = new System.Drawing.Point(4, 24);
            this.tabRare.Name = "tabRare";
            this.tabRare.Size = new System.Drawing.Size(1124, 552);
            this.tabRare.Text = "Nadir Eser & Revizyon";

            this.dgvRare.AllowUserToAddRows = false;
            this.dgvRare.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRare.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvRare.ColumnHeadersHeight = 34;
            this.dgvRare.EnableHeadersVisualStyles = false;
            this.dgvRare.Location = new System.Drawing.Point(12, 12);
            this.dgvRare.MultiSelect = false;
            this.dgvRare.Name = "dgvRare";
            this.dgvRare.ReadOnly = true;
            this.dgvRare.RowHeadersVisible = false;
            this.dgvRare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRare.Size = new System.Drawing.Size(1100, 385);

            this.chkCritOrigin.AutoSize = true;
            this.chkCritOrigin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCritOrigin.Location = new System.Drawing.Point(14, 410);
            this.chkCritOrigin.Name = "chkCritOrigin";
            this.chkCritOrigin.Text = "1. Menşe Doğrulaması";

            this.chkCritExpert.AutoSize = true;
            this.chkCritExpert.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCritExpert.Location = new System.Drawing.Point(14, 436);
            this.chkCritExpert.Name = "chkCritExpert";
            this.chkCritExpert.Text = "2. Ekspertiz Raporu";

            this.chkCritValue.AutoSize = true;
            this.chkCritValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCritValue.Location = new System.Drawing.Point(14, 462);
            this.chkCritValue.Name = "chkCritValue";
            this.chkCritValue.Text = "3. Değer Tespiti ve Gerekçesi";

            this.chkCritImages.AutoSize = true;
            this.chkCritImages.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCritImages.Location = new System.Drawing.Point(14, 488);
            this.chkCritImages.Name = "chkCritImages";
            this.chkCritImages.Text = "4. Durum ve Özgünlük Görseli Yeterli";

            this.lblCert.AutoSize = true;
            this.lblCert.Location = new System.Drawing.Point(565, 415);
            this.lblCert.Name = "lblCert";
            this.lblCert.Text = "Sertifika Kodu (boşsa otomatik):";

            this.txtCertificate.Location = new System.Drawing.Point(775, 412);
            this.txtCertificate.MaxLength = 50;
            this.txtCertificate.Name = "txtCertificate";
            this.txtCertificate.Size = new System.Drawing.Size(335, 23);

            this.btnRevokeCertificate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnRevokeCertificate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevokeCertificate.ForeColor = System.Drawing.Color.White;
            this.btnRevokeCertificate.Location = new System.Drawing.Point(565, 475);
            this.btnRevokeCertificate.Name = "btnRevokeCertificate";
            this.btnRevokeCertificate.Size = new System.Drawing.Size(175, 48);
            this.btnRevokeCertificate.Text = "Onaylı Sertifikayı İptal Et";
            this.btnRevokeCertificate.UseVisualStyleBackColor = false;

            this.btnApproveRare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnApproveRare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveRare.ForeColor = System.Drawing.Color.White;
            this.btnApproveRare.Location = new System.Drawing.Point(748, 475);
            this.btnApproveRare.Name = "btnApproveRare";
            this.btnApproveRare.Size = new System.Drawing.Size(178, 48);
            this.btnApproveRare.Text = "Nadir Eser Olarak Onayla";
            this.btnApproveRare.UseVisualStyleBackColor = false;
            this.btnApproveRare.Click += new System.EventHandler(this.btnApproveRare_Click);

            this.btnRejectRare.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRejectRare.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectRare.ForeColor = System.Drawing.Color.White;
            this.btnRejectRare.Location = new System.Drawing.Point(932, 475);
            this.btnRejectRare.Name = "btnRejectRare";
            this.btnRejectRare.Size = new System.Drawing.Size(178, 48);
            this.btnRejectRare.Text = "Talebi / Revizyonu Reddet";
            this.btnRejectRare.UseVisualStyleBackColor = false;
            this.btnRejectRare.Click += new System.EventHandler(this.btnRejectRare_Click);

            // 3. tabAuctions
            this.tabAuctions.BackColor = System.Drawing.Color.White;
            this.tabAuctions.Controls.Add(this.btnCancelAuction);
            this.tabAuctions.Controls.Add(this.dgvAuctions);
            this.tabAuctions.Location = new System.Drawing.Point(4, 24);
            this.tabAuctions.Name = "tabAuctions";
            this.tabAuctions.Size = new System.Drawing.Size(1124, 552);
            this.tabAuctions.Text = "Müzayede Denetimi";

            this.dgvAuctions.AllowUserToAddRows = false;
            this.dgvAuctions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuctions.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvAuctions.ColumnHeadersHeight = 34;
            this.dgvAuctions.EnableHeadersVisualStyles = false;
            this.dgvAuctions.Location = new System.Drawing.Point(12, 12);
            this.dgvAuctions.MultiSelect = false;
            this.dgvAuctions.Name = "dgvAuctions";
            this.dgvAuctions.ReadOnly = true;
            this.dgvAuctions.RowHeadersVisible = false;
            this.dgvAuctions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuctions.Size = new System.Drawing.Size(1100, 475);

            this.btnCancelAuction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCancelAuction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAuction.ForeColor = System.Drawing.Color.White;
            this.btnCancelAuction.Location = new System.Drawing.Point(892, 498);
            this.btnCancelAuction.Name = "btnCancelAuction";
            this.btnCancelAuction.Size = new System.Drawing.Size(220, 42);
            this.btnCancelAuction.Text = "Müzayedeyi İptal Et & Teminat İade";
            this.btnCancelAuction.UseVisualStyleBackColor = false;

            // 4. tabDisputesFourEyes (Anlaşmazlık & Dört Göz Kuralı - Ekran 20)
            this.tabDisputesFourEyes.BackColor = System.Drawing.Color.White;
            this.tabDisputesFourEyes.Controls.Add(this.btnExecuteDispute);
            this.tabDisputesFourEyes.Controls.Add(this.btnDecideDispute);
            this.tabDisputesFourEyes.Controls.Add(this.numBuyerRefundPct);
            this.tabDisputesFourEyes.Controls.Add(this.lblRefundPct);
            this.tabDisputesFourEyes.Controls.Add(this.dgvAdminDisputes);
            this.tabDisputesFourEyes.Location = new System.Drawing.Point(4, 24);
            this.tabDisputesFourEyes.Name = "tabDisputesFourEyes";
            this.tabDisputesFourEyes.Size = new System.Drawing.Size(1124, 552);
            this.tabDisputesFourEyes.Text = "Anlaşmazlık & Dört Göz";

            this.dgvAdminDisputes.AllowUserToAddRows = false;
            this.dgvAdminDisputes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdminDisputes.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvAdminDisputes.ColumnHeadersHeight = 34;
            this.dgvAdminDisputes.EnableHeadersVisualStyles = false;
            this.dgvAdminDisputes.Location = new System.Drawing.Point(12, 12);
            this.dgvAdminDisputes.MultiSelect = false;
            this.dgvAdminDisputes.Name = "dgvAdminDisputes";
            this.dgvAdminDisputes.ReadOnly = true;
            this.dgvAdminDisputes.RowHeadersVisible = false;
            this.dgvAdminDisputes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdminDisputes.Size = new System.Drawing.Size(1100, 470);

            this.lblRefundPct.AutoSize = true;
            this.lblRefundPct.Location = new System.Drawing.Point(14, 508);
            this.lblRefundPct.Name = "lblRefundPct";
            this.lblRefundPct.Text = "Alıcı İade Oranı (%100 Tam İade / %0 Satıcıya / %1-99 Kısmi):";

            this.numBuyerRefundPct.Location = new System.Drawing.Point(410, 505);
            this.numBuyerRefundPct.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numBuyerRefundPct.Name = "numBuyerRefundPct";
            this.numBuyerRefundPct.Size = new System.Drawing.Size(80, 23);
            this.numBuyerRefundPct.Value = new decimal(new int[] { 100, 0, 0, 0 });

            this.btnDecideDispute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnDecideDispute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecideDispute.ForeColor = System.Drawing.Color.White;
            this.btnDecideDispute.Location = new System.Drawing.Point(515, 496);
            this.btnDecideDispute.Name = "btnDecideDispute";
            this.btnDecideDispute.Size = new System.Drawing.Size(260, 42);
            this.btnDecideDispute.Text = "1. Aşama: Moderasyon Kararı Ver";
            this.btnDecideDispute.UseVisualStyleBackColor = false;

            this.btnExecuteDispute.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnExecuteDispute.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExecuteDispute.ForeColor = System.Drawing.Color.White;
            this.btnExecuteDispute.Location = new System.Drawing.Point(785, 496);
            this.btnExecuteDispute.Name = "btnExecuteDispute";
            this.btnExecuteDispute.Size = new System.Drawing.Size(327, 42);
            this.btnExecuteDispute.Text = "2. Aşama: Farklı Admin Onayıyla Uygula (Dört Göz)";
            this.btnExecuteDispute.UseVisualStyleBackColor = false;

            // 5. tabComplaintsUsers (İhlal Eşikleri, IBAN Onayı & Hesap Yönetimi - Ekran 18 & 21)
            this.tabComplaintsUsers.BackColor = System.Drawing.Color.White;
            this.tabComplaintsUsers.Controls.Add(this.btnGrantReapply);
            this.tabComplaintsUsers.Controls.Add(this.btnRevokeSeller);
            this.tabComplaintsUsers.Controls.Add(this.btnToggleSuspend);
            this.tabComplaintsUsers.Controls.Add(this.btnVerifyIban);
            this.tabComplaintsUsers.Controls.Add(this.dgvFlaggedUsers);
            this.tabComplaintsUsers.Location = new System.Drawing.Point(4, 24);
            this.tabComplaintsUsers.Name = "tabComplaintsUsers";
            this.tabComplaintsUsers.Size = new System.Drawing.Size(1124, 552);
            this.tabComplaintsUsers.Text = "İhlal, IBAN & Mağaza Yönetimi";

            this.dgvFlaggedUsers.AllowUserToAddRows = false;
            this.dgvFlaggedUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlaggedUsers.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvFlaggedUsers.ColumnHeadersHeight = 34;
            this.dgvFlaggedUsers.EnableHeadersVisualStyles = false;
            this.dgvFlaggedUsers.Location = new System.Drawing.Point(12, 12);
            this.dgvFlaggedUsers.MultiSelect = false;
            this.dgvFlaggedUsers.Name = "dgvFlaggedUsers";
            this.dgvFlaggedUsers.ReadOnly = true;
            this.dgvFlaggedUsers.RowHeadersVisible = false;
            this.dgvFlaggedUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlaggedUsers.Size = new System.Drawing.Size(1100, 470);

            this.btnVerifyIban.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnVerifyIban.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifyIban.ForeColor = System.Drawing.Color.White;
            this.btnVerifyIban.Location = new System.Drawing.Point(12, 496);
            this.btnVerifyIban.Name = "btnVerifyIban";
            this.btnVerifyIban.Size = new System.Drawing.Size(215, 42);
            this.btnVerifyIban.Text = "Satıcı IBAN Bilgisini Onayla";
            this.btnVerifyIban.UseVisualStyleBackColor = false;

            this.btnToggleSuspend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnToggleSuspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleSuspend.ForeColor = System.Drawing.Color.White;
            this.btnToggleSuspend.Location = new System.Drawing.Point(238, 496);
            this.btnToggleSuspend.Name = "btnToggleSuspend";
            this.btnToggleSuspend.Size = new System.Drawing.Size(230, 42);
            this.btnToggleSuspend.Text = "Hesabı Askıya Al / Askıyı Kaldır";
            this.btnToggleSuspend.UseVisualStyleBackColor = false;

            this.btnRevokeSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRevokeSeller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevokeSeller.ForeColor = System.Drawing.Color.White;
            this.btnRevokeSeller.Location = new System.Drawing.Point(478, 496);
            this.btnRevokeSeller.Name = "btnRevokeSeller";
            this.btnRevokeSeller.Size = new System.Drawing.Size(260, 42);
            this.btnRevokeSeller.Text = "Satıcı Yetkisini Geri Al (90 Gün Kuralı)";
            this.btnRevokeSeller.UseVisualStyleBackColor = false;

            this.btnGrantReapply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(62)))), ((int)(((byte)(70)))));
            this.btnGrantReapply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrantReapply.ForeColor = System.Drawing.Color.White;
            this.btnGrantReapply.Location = new System.Drawing.Point(748, 496);
            this.btnGrantReapply.Name = "btnGrantReapply";
            this.btnGrantReapply.Size = new System.Drawing.Size(265, 42);
            this.btnGrantReapply.Text = "Ana Admin: 90 Gün İstisnası Tanı";
            this.btnGrantReapply.UseVisualStyleBackColor = false;

            // 6. tabAdmins
            this.tabAdmins.BackColor = System.Drawing.Color.White;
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
            this.tabAdmins.Location = new System.Drawing.Point(4, 24);
            this.tabAdmins.Name = "tabAdmins";
            this.tabAdmins.Size = new System.Drawing.Size(1124, 552);
            this.tabAdmins.Text = "Admin & Rol Yönetimi";

            this.dgvAdmins.AllowUserToAddRows = false;
            this.dgvAdmins.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdmins.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvAdmins.ColumnHeadersHeight = 34;
            this.dgvAdmins.EnableHeadersVisualStyles = false;
            this.dgvAdmins.Location = new System.Drawing.Point(12, 12);
            this.dgvAdmins.MultiSelect = false;
            this.dgvAdmins.Name = "dgvAdmins";
            this.dgvAdmins.ReadOnly = true;
            this.dgvAdmins.RowHeadersVisible = false;
            this.dgvAdmins.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdmins.Size = new System.Drawing.Size(1100, 390);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 420);
            this.label1.Name = "label1";
            this.label1.Text = "Ad Soyad:";
            this.txtAdminName.Location = new System.Drawing.Point(90, 417);
            this.txtAdminName.Name = "txtAdminName";
            this.txtAdminName.Size = new System.Drawing.Size(185, 23);

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 456);
            this.label2.Name = "label2";
            this.label2.Text = "E-posta:";
            this.txtAdminEmail.Location = new System.Drawing.Point(90, 453);
            this.txtAdminEmail.Name = "txtAdminEmail";
            this.txtAdminEmail.Size = new System.Drawing.Size(185, 23);

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 492);
            this.label3.Name = "label3";
            this.label3.Text = "Şifre:";
            this.txtAdminPass.Location = new System.Drawing.Point(90, 489);
            this.txtAdminPass.Name = "txtAdminPass";
            this.txtAdminPass.PasswordChar = '*';
            this.txtAdminPass.Size = new System.Drawing.Size(185, 23);

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(310, 420);
            this.label4.Name = "label4";
            this.label4.Text = "Yetki Rolü:";
            this.cmbAdminRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdminRole.Location = new System.Drawing.Point(390, 416);
            this.cmbAdminRole.Name = "cmbAdminRole";
            this.cmbAdminRole.Size = new System.Drawing.Size(210, 23);

            this.btnAddAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnAddAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAddAdmin.Location = new System.Drawing.Point(630, 415);
            this.btnAddAdmin.Name = "btnAddAdmin";
            this.btnAddAdmin.Size = new System.Drawing.Size(150, 44);
            this.btnAddAdmin.Text = "Yeni Yetkili Ekle";
            this.btnAddAdmin.UseVisualStyleBackColor = false;

            this.btnChangeRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnChangeRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeRole.ForeColor = System.Drawing.Color.White;
            this.btnChangeRole.Location = new System.Drawing.Point(790, 415);
            this.btnChangeRole.Name = "btnChangeRole";
            this.btnChangeRole.Size = new System.Drawing.Size(160, 44);
            this.btnChangeRole.Text = "Yetkisini Güncelle";
            this.btnChangeRole.UseVisualStyleBackColor = false;

            this.btnRevokeAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRevokeAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevokeAdmin.ForeColor = System.Drawing.Color.White;
            this.btnRevokeAdmin.Location = new System.Drawing.Point(958, 415);
            this.btnRevokeAdmin.Name = "btnRevokeAdmin";
            this.btnRevokeAdmin.Size = new System.Drawing.Size(154, 44);
            this.btnRevokeAdmin.Text = "Yetki Al / Askıya Al";
            this.btnRevokeAdmin.UseVisualStyleBackColor = false;

            // 7. tabSystemParams (Sistem Ayarları - Ekran 23)
            this.tabSystemParams.BackColor = System.Drawing.Color.White;
            this.tabSystemParams.Controls.Add(this.btnSaveParam);
            this.tabSystemParams.Controls.Add(this.txtParamNewValue);
            this.tabSystemParams.Controls.Add(this.lblParamVal);
            this.tabSystemParams.Controls.Add(this.dgvSystemParams);
            this.tabSystemParams.Location = new System.Drawing.Point(4, 24);
            this.tabSystemParams.Name = "tabSystemParams";
            this.tabSystemParams.Size = new System.Drawing.Size(1124, 552);
            this.tabSystemParams.Text = "Sistem Ayarları";

            this.dgvSystemParams.AllowUserToAddRows = false;
            this.dgvSystemParams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSystemParams.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvSystemParams.ColumnHeadersHeight = 34;
            this.dgvSystemParams.EnableHeadersVisualStyles = false;
            this.dgvSystemParams.Location = new System.Drawing.Point(12, 12);
            this.dgvSystemParams.MultiSelect = false;
            this.dgvSystemParams.Name = "dgvSystemParams";
            this.dgvSystemParams.ReadOnly = true;
            this.dgvSystemParams.RowHeadersVisible = false;
            this.dgvSystemParams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSystemParams.Size = new System.Drawing.Size(1100, 470);

            this.lblParamVal.AutoSize = true;
            this.lblParamVal.Location = new System.Drawing.Point(14, 506);
            this.lblParamVal.Name = "lblParamVal";
            this.lblParamVal.Text = "Seçili Parametre Yeni Değeri:";

            this.txtParamNewValue.Location = new System.Drawing.Point(205, 503);
            this.txtParamNewValue.Name = "txtParamNewValue";
            this.txtParamNewValue.Size = new System.Drawing.Size(160, 23);

            this.btnSaveParam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnSaveParam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveParam.ForeColor = System.Drawing.Color.White;
            this.btnSaveParam.Location = new System.Drawing.Point(380, 496);
            this.btnSaveParam.Name = "btnSaveParam";
            this.btnSaveParam.Size = new System.Drawing.Size(210, 42);
            this.btnSaveParam.Text = "Parametreyi Kaydet (Loglu)";
            this.btnSaveParam.UseVisualStyleBackColor = false;

            // 8. tabAuditLogs
            this.tabAuditLogs.BackColor = System.Drawing.Color.White;
            this.tabAuditLogs.Controls.Add(this.dgvAuditLogs);
            this.tabAuditLogs.Location = new System.Drawing.Point(4, 24);
            this.tabAuditLogs.Name = "tabAuditLogs";
            this.tabAuditLogs.Size = new System.Drawing.Size(1124, 552);
            this.tabAuditLogs.Text = "Denetim Kayıtları";

            this.dgvAuditLogs.AllowUserToAddRows = false;
            this.dgvAuditLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuditLogs.ColumnHeadersDefaultCellStyle = gridHeader;
            this.dgvAuditLogs.ColumnHeadersHeight = 34;
            this.dgvAuditLogs.EnableHeadersVisualStyles = false;
            this.dgvAuditLogs.Location = new System.Drawing.Point(12, 12);
            this.dgvAuditLogs.Name = "dgvAuditLogs";
            this.dgvAuditLogs.ReadOnly = true;
            this.dgvAuditLogs.RowHeadersVisible = false;
            this.dgvAuditLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuditLogs.Size = new System.Drawing.Size(1100, 526);

            // AdminPanelForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminDisputes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerRefundPct)).EndInit();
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