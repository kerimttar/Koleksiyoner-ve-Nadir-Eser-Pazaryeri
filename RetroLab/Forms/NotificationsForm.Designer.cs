namespace RetroLab.Forms
{
    partial class NotificationsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnMarkRead;
        private System.Windows.Forms.Button btnMarkAllRead;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvNotifications;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnMarkRead = new System.Windows.Forms.Button();
            this.btnMarkAllRead = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvNotifications = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(16, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(210, 25);
            this.lblTitle.Text = "Bildirim Merkezi";

            // cmbCategory
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new object[] { "Tümü", "Sipariş", "Teklif", "Müzayede", "Sistem", "Moderasyon" });
            this.cmbCategory.Location = new System.Drawing.Point(18, 52);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(170, 23);

            // btnMarkRead
            this.btnMarkRead.Location = new System.Drawing.Point(205, 50);
            this.btnMarkRead.Name = "btnMarkRead";
            this.btnMarkRead.Size = new System.Drawing.Size(165, 27);
            this.btnMarkRead.Text = "Seçiliyi Okundu İşaretle";

            // btnMarkAllRead
            this.btnMarkAllRead.Location = new System.Drawing.Point(380, 50);
            this.btnMarkAllRead.Name = "btnMarkAllRead";
            this.btnMarkAllRead.Size = new System.Drawing.Size(175, 27);
            this.btnMarkAllRead.Text = "Tümünü Okundu İşaretle";

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(765, 50);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 27);
            this.btnRefresh.Text = "Yenile";

            // dgvNotifications
            this.dgvNotifications.AllowUserToAddRows = false;
            this.dgvNotifications.AllowUserToDeleteRows = false;
            this.dgvNotifications.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotifications.Location = new System.Drawing.Point(18, 88);
            this.dgvNotifications.MultiSelect = false;
            this.dgvNotifications.Name = "dgvNotifications";
            this.dgvNotifications.ReadOnly = true;
            this.dgvNotifications.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotifications.Size = new System.Drawing.Size(842, 390);

            // NotificationsForm
            this.ClientSize = new System.Drawing.Size(878, 495);
            this.Controls.Add(this.dgvNotifications);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnMarkAllRead);
            this.Controls.Add(this.btnMarkRead);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblTitle);
            this.Name = "NotificationsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RetroLab - Bildirim Merkezi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotifications)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}