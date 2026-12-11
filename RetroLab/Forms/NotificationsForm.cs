using RetroLab.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace RetroLab.Forms
{
    public partial class NotificationsForm : Form
    {
        public NotificationsForm()
        {
            InitializeComponent();
            this.Load += NotificationsForm_Load;
            cmbCategory.SelectedIndexChanged += (s, e) => LoadNotifications();
            btnRefresh.Click += (s, e) => LoadNotifications();
            btnMarkRead.Click += btnMarkRead_Click;
            btnMarkAllRead.Click += btnMarkAllRead_Click;
            dgvNotifications.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) btnMarkRead_Click(s, e); };
        }

        private void NotificationsForm_Load(object sender, EventArgs e)
        {
            cmbCategory.SelectedIndex = 0;
            LoadNotifications();
        }

        private void LoadNotifications()
        {
            string cat = cmbCategory.SelectedItem?.ToString() ?? "Tümü";
            dgvNotifications.DataSource = NotificationService.GetUserNotifications(CurrentUser.UserId, cat);

            if (dgvNotifications.Columns.Contains("ID")) dgvNotifications.Columns["ID"].Visible = false;
            if (dgvNotifications.Columns.Contains("Ekran")) dgvNotifications.Columns["Ekran"].Visible = false;
            if (dgvNotifications.Columns.Contains("Kayıt No")) dgvNotifications.Columns["Kayıt No"].Visible = false;

            foreach (DataGridViewRow row in dgvNotifications.Rows)
            {
                if (Convert.ToString(row.Cells["Durum"].Value) == "YENİ")
                {
                    row.DefaultCellStyle.Font = new Font(dgvNotifications.Font, FontStyle.Bold);
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 230);
                }
            }

            int unread = NotificationService.GetUnreadCount(CurrentUser.UserId);
            lblTitle.Text = $"Bildirim Merkezi (Okunmamış: {unread})";
        }

        private void btnMarkRead_Click(object sender, EventArgs e)
        {
            if (dgvNotifications.SelectedRows.Count == 0) return;
            int nid = Convert.ToInt32(dgvNotifications.SelectedRows[0].Cells["ID"].Value);
            NotificationService.MarkAsRead(nid, CurrentUser.UserId);
            LoadNotifications();
        }

        private void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            NotificationService.MarkAllAsRead(CurrentUser.UserId);
            LoadNotifications();
        }
    }
}