namespace RetroLab.Forms
{
    partial class ProfileAndStoreForm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabProfile = new System.Windows.Forms.TabPage();
            this.btnDeleteAccount = new System.Windows.Forms.Button();
            this.btnUpdateIban = new System.Windows.Forms.Button();
            this.txtIban = new System.Windows.Forms.TextBox();
            this.lblIbanStatus = new System.Windows.Forms.Label();
            this.lblIbanTitle = new System.Windows.Forms.Label();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.tabStoreApp = new System.Windows.Forms.TabPage();
            this.btnSubmitApplication = new System.Windows.Forms.Button();
            this.txtAppDesc = new System.Windows.Forms.TextBox();
            this.lblAppDesc = new System.Windows.Forms.Label();
            this.txtAppIban = new System.Windows.Forms.TextBox();
            this.lblAppIban = new System.Windows.Forms.Label();
            this.txtTaxNo = new System.Windows.Forms.TextBox();
            this.lblTaxNo = new System.Windows.Forms.Label();
            this.txtStoreName = new System.Windows.Forms.TextBox();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.lblAppBanner = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabProfile.SuspendLayout();
            this.tabStoreApp.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabProfile);
            this.tabControl1.Controls.Add(this.tabStoreApp);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(640, 415);

            // tabProfile
            this.tabProfile.Controls.Add(this.btnDeleteAccount);
            this.tabProfile.Controls.Add(this.btnUpdateIban);
            this.tabProfile.Controls.Add(this.txtIban);
            this.tabProfile.Controls.Add(this.lblIbanStatus);
            this.tabProfile.Controls.Add(this.lblIbanTitle);
            this.tabProfile.Controls.Add(this.lblUserInfo);
            this.tabProfile.Location = new System.Drawing.Point(4, 24);
            this.tabProfile.Name = "tabProfile";
            this.tabProfile.Size = new System.Drawing.Size(632, 387);
            this.tabProfile.Text = "Profil, IBAN & Hesap Ayarları";
            this.tabProfile.UseVisualStyleBackColor = true;

            // lblUserInfo
            this.lblUserInfo.Location = new System.Drawing.Point(20, 20);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(580, 45);
            this.lblUserInfo.Text = "Kullanıcı Bilgileri";

            // lblIbanTitle
            this.lblIbanTitle.AutoSize = true;
            this.lblIbanTitle.Location = new System.Drawing.Point(20, 85);
            this.lblIbanTitle.Name = "lblIbanTitle";
            this.lblIbanTitle.Text = "Satıcı Hak Ediş IBAN Bilgisi (Değişiklikte yeniden onay gerekir):";

            // lblIbanStatus
            this.lblIbanStatus.AutoSize = true;
            this.lblIbanStatus.Location = new System.Drawing.Point(20, 112);
            this.lblIbanStatus.Name = "lblIbanStatus";
            this.lblIbanStatus.Text = "IBAN Durumu: -";

            // txtIban
            this.txtIban.Location = new System.Drawing.Point(20, 140);
            this.txtIban.MaxLength = 32;
            this.txtIban.Name = "txtIban";
            this.txtIban.Size = new System.Drawing.Size(360, 22);

            // btnUpdateIban
            this.btnUpdateIban.Location = new System.Drawing.Point(395, 138);
            this.btnUpdateIban.Name = "btnUpdateIban";
            this.btnUpdateIban.Size = new System.Drawing.Size(180, 27);
            this.btnUpdateIban.Text = "IBAN Güncelle / Onaya Gönder";
            this.btnUpdateIban.UseVisualStyleBackColor = true;

            // btnDeleteAccount
            this.btnDeleteAccount.Location = new System.Drawing.Point(20, 315);
            this.btnDeleteAccount.Name = "btnDeleteAccount";
            this.btnDeleteAccount.Size = new System.Drawing.Size(220, 34);
            this.btnDeleteAccount.Text = "Hesabımı Kalıcı Olarak Sil";
            this.btnDeleteAccount.UseVisualStyleBackColor = true;

            // tabStoreApp
            this.tabStoreApp.Controls.Add(this.btnSubmitApplication);
            this.tabStoreApp.Controls.Add(this.txtAppDesc);
            this.tabStoreApp.Controls.Add(this.lblAppDesc);
            this.tabStoreApp.Controls.Add(this.txtAppIban);
            this.tabStoreApp.Controls.Add(this.lblAppIban);
            this.tabStoreApp.Controls.Add(this.txtTaxNo);
            this.tabStoreApp.Controls.Add(this.lblTaxNo);
            this.tabStoreApp.Controls.Add(this.txtStoreName);
            this.tabStoreApp.Controls.Add(this.lblStoreName);
            this.tabStoreApp.Controls.Add(this.lblAppBanner);
            this.tabStoreApp.Location = new System.Drawing.Point(4, 24);
            this.tabStoreApp.Name = "tabStoreApp";
            this.tabStoreApp.Size = new System.Drawing.Size(632, 387);
            this.tabStoreApp.Text = "Mağaza (Satıcı) Başvurusu";
            this.tabStoreApp.UseVisualStyleBackColor = true;

            // lblAppBanner
            this.lblAppBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAppBanner.Location = new System.Drawing.Point(20, 15);
            this.lblAppBanner.Name = "lblAppBanner";
            this.lblAppBanner.Size = new System.Drawing.Size(585, 65);
            this.lblAppBanner.Text = "Başvuru durumu kontrol ediliyor...";

            // lblStoreName & txtStoreName
            this.lblStoreName.AutoSize = true;
            this.lblStoreName.Location = new System.Drawing.Point(20, 95);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Text = "Mağaza Adı:";

            this.txtStoreName.Location = new System.Drawing.Point(175, 92);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.Size = new System.Drawing.Size(430, 22);

            // lblTaxNo & txtTaxNo
            this.lblTaxNo.AutoSize = true;
            this.lblTaxNo.Location = new System.Drawing.Point(20, 132);
            this.lblTaxNo.Name = "lblTaxNo";
            this.lblTaxNo.Text = "TC Kimlik / Vergi No:";

            this.txtTaxNo.Location = new System.Drawing.Point(175, 129);
            this.txtTaxNo.Name = "txtTaxNo";
            this.txtTaxNo.Size = new System.Drawing.Size(430, 22);

            // lblAppIban & txtAppIban
            this.lblAppIban.AutoSize = true;
            this.lblAppIban.Location = new System.Drawing.Point(20, 169);
            this.lblAppIban.Name = "lblAppIban";
            this.lblAppIban.Text = "Ödeme IBAN (TR...):";

            this.txtAppIban.Location = new System.Drawing.Point(175, 166);
            this.txtAppIban.Name = "txtAppIban";
            this.txtAppIban.Size = new System.Drawing.Size(430, 22);

            // lblAppDesc & txtAppDesc
            this.lblAppDesc.AutoSize = true;
            this.lblAppDesc.Location = new System.Drawing.Point(20, 206);
            this.lblAppDesc.Name = "lblAppDesc";
            this.lblAppDesc.Text = "Koleksiyon / Mağaza Açıklaması:";

            this.txtAppDesc.Location = new System.Drawing.Point(175, 203);
            this.txtAppDesc.Multiline = true;
            this.txtAppDesc.Name = "txtAppDesc";
            this.txtAppDesc.Size = new System.Drawing.Size(430, 85);

            // btnSubmitApplication
            this.btnSubmitApplication.Location = new System.Drawing.Point(385, 305);
            this.btnSubmitApplication.Name = "btnSubmitApplication";
            this.btnSubmitApplication.Size = new System.Drawing.Size(220, 34);
            this.btnSubmitApplication.Text = "Mağaza Başvurusunu Gönder";
            this.btnSubmitApplication.UseVisualStyleBackColor = true;

            // ProfileAndStoreForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 440);
            this.Controls.Add(this.tabControl1);
            this.Name = "ProfileAndStoreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Hesabım & Mağaza Başvurusu";
            this.tabControl1.ResumeLayout(false);
            this.tabProfile.ResumeLayout(false);
            this.tabProfile.PerformLayout();
            this.tabStoreApp.ResumeLayout(false);
            this.tabStoreApp.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabProfile;
        private System.Windows.Forms.TabPage tabStoreApp;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblIbanTitle;
        private System.Windows.Forms.Label lblIbanStatus;
        private System.Windows.Forms.TextBox txtIban;
        private System.Windows.Forms.Button btnUpdateIban;
        private System.Windows.Forms.Button btnDeleteAccount;
        private System.Windows.Forms.Label lblAppBanner;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.TextBox txtStoreName;
        private System.Windows.Forms.Label lblTaxNo;
        private System.Windows.Forms.TextBox txtTaxNo;
        private System.Windows.Forms.Label lblAppIban;
        private System.Windows.Forms.TextBox txtAppIban;
        private System.Windows.Forms.Label lblAppDesc;
        private System.Windows.Forms.TextBox txtAppDesc;
        private System.Windows.Forms.Button btnSubmitApplication;
    }
}