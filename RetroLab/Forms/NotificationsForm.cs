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
            Theme.Apply(this);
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

        private DataGridViewRow GetSelectedRow()
        {
            if (dgvNotifications == null || dgvNotifications.Rows.Count == 0) return null;
            if (dgvNotifications.SelectedRows.Count > 0) return dgvNotifications.SelectedRows[0];
            if (dgvNotifications.CurrentRow != null && dgvNotifications.CurrentRow.Index >= 0) return dgvNotifications.CurrentRow;
            return null;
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
                    row.DefaultCellStyle.BackColor = Theme.BakirAcik;
                }
            }

            if (dgvNotifications.Rows.Count > 0)
            {
                dgvNotifications.Rows[0].Selected = true;
            }

            int unread = NotificationService.GetUnreadCount(CurrentUser.UserId);
            lblTitle.Text = $"Bildirim Merkezi (Okunmamış: {unread})";
        }

        private void btnMarkRead_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow();
            if (row == null || !dgvNotifications.Columns.Contains("ID")) return;

            int nid = Convert.ToInt32(row.Cells["ID"].Value);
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