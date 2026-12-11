using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class AddProductFormcs : Form
    {
        private string _selectedSourceImagePath = null;
        private Label _lblAuctionStart;
        private DateTimePicker _dtpAuctionStart;

        public AddProductFormcs()
        {
            InitializeComponent();
            InitializeAuctionScheduleControls();

            btnSelectImage.Click += btnSelectImage_Click;
            var tip = new ToolTip();
            tip.SetToolTip(nudReservePrice, "Müzayede sonunda bu tutara ulaşılmazsa ürün otomatik satılmaz; karar satıcıya bırakılır (0 = Rezervsiz).");
            tip.SetToolTip(nudEstimated, "Nadir eser başvurularında ekspertiz için tahmini piyasa değeri.");
            tip.SetToolTip(_dtpAuctionStart, "Ekspertiz onaylı açık artırmalar için ileri tarihli müzayede başlangıç zamanını takvime alabilirsiniz.");
        }

        private void InitializeAuctionScheduleControls()
        {
            _lblAuctionStart = new Label
            {
                Text = "Müzayede Başlangıç Takvimi:",
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 40, 60),
                Location = new Point(nudReservePrice.Left, nudReservePrice.Bottom + 8),
                Visible = false
            };

            _dtpAuctionStart = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Now,
                MinDate = DateTime.Now.AddMinutes(-5),
                Width = 175,
                Location = new Point(nudReservePrice.Left, _lblAuctionStart.Bottom + 18),
                Visible = false
            };

            Control parent = nudReservePrice.Parent ?? this;
            parent.Controls.Add(_lblAuctionStart);
            parent.Controls.Add(_dtpAuctionStart);
        }

        private void AddProductFormcs_Load(object sender, EventArgs e)
        {
            if (cmbSaleType.Items.Count > 0)
                cmbSaleType.SelectedIndex = 0; // Varsayılan: Sabit Fiyat
            UpdateFieldStates();
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Ürün Görseli Seç";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.webp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedSourceImagePath = ofd.FileName;
                    try
                    {
                        byte[] bytes = File.ReadAllBytes(_selectedSourceImagePath);
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            pbPreview.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Görsel yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string SaveImageToAppFolder()
        {
            if (string.IsNullOrEmpty(_selectedSourceImagePath) || !File.Exists(_selectedSourceImagePath))
                return null;

            string imagesDir = Path.Combine(Application.StartupPath, "ProductImages");
            if (!Directory.Exists(imagesDir))
                Directory.CreateDirectory(imagesDir);

            string ext = Path.GetExtension(_selectedSourceImagePath);
            string uniqueFileName = $"prod_{DateTime.Now:yyyyMMddHHmmssfff}_{Guid.NewGuid().ToString("N").Substring(0, 6)}{ext}";
            string destFullPath = Path.Combine(imagesDir, uniqueFileName);

            File.Copy(_selectedSourceImagePath, destFullPath, true);

            return Path.Combine("ProductImages", uniqueFileName);
        }

        private void UpdateFieldStates()
        {
            bool isAuction = cmbSaleType.SelectedItem != null && cmbSaleType.SelectedItem.ToString() == "Müzayede";

            numAuctionHours.Enabled = isAuction;
            numAuctionHours.Visible = isAuction;
            nudReservePrice.Visible = isAuction;
            nudReservePrice.Enabled = isAuction;

            if (_lblAuctionStart != null && _dtpAuctionStart != null)
            {
                _lblAuctionStart.Visible = isAuction;
                _dtpAuctionStart.Visible = isAuction;
                _dtpAuctionStart.Enabled = isAuction;

                if (isAuction && chkRare.Checked && _dtpAuctionStart.Value <= DateTime.Now.AddMinutes(5))
                {
                    // Ekspertiz onaylı açık artırmalarda varsayılan olarak 24 saat sonrasını takvime öner
                    _dtpAuctionStart.Value = DateTime.Now.AddHours(24);
                }
            }

            if (isAuction)
            {
                nudStock.Value = 1;
                nudStock.Enabled = false;
            }
            else
            {
                nudStock.Enabled = true;
                nudReservePrice.Value = 0;
            }

            txtOrigin.Enabled = chkRare.Checked;
            nudEstimated.Enabled = chkRare.Checked;
        }

        private void cmbSaleType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFieldStates();
        }

        private void cmbSaleType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            UpdateFieldStates();
        }

        private void chkRare_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFieldStates();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();

            if (title.Length == 0)
            {
                MessageBox.Show("Ürün adı boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir kategori seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nudPrice.Value <= 0)
            {
                MessageBox.Show("Fiyat/Başlangıç bedeli 0'dan büyük olmalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chkRare.Checked && txtOrigin.Text.Trim().Length == 0)
            {
                MessageBox.Show("Nadir eser başvurusu için menşei (ülke) girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isAuction = cmbSaleType.SelectedItem != null && cmbSaleType.SelectedItem.ToString() == "Müzayede";
            decimal? reservePrice = null;

            if (isAuction && nudReservePrice.Value > 0)
            {
                if (nudReservePrice.Value < nudPrice.Value)
                {
                    MessageBox.Show("Gizli rezerv fiyat, müzayede başlangıç fiyatından düşük olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                reservePrice = nudReservePrice.Value;
            }

            DateTime auctionStart = DateTime.Now;
            if (isAuction && _dtpAuctionStart != null && _dtpAuctionStart.Value > DateTime.Now.AddMinutes(1))
            {
                auctionStart = _dtpAuctionStart.Value;
            }

            if (isAuction && !chkRare.Checked && auctionStart > DateTime.Now.AddMinutes(1))
            {
                var confirmSchedule = MessageBox.Show(
                    "İleri tarihli müzayede takvimi öncelikle ekspertiz onaylı (Nadir Eser) açık artırmalar içindir.\nYine de bu müzayedeyi ileri tarihli olarak başlatmak istiyor musunuz?",
                    "Müzayede Takvimi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmSchedule != DialogResult.Yes) return;
            }

            string saleType = isAuction ? "auction" : "direct";
            decimal currentBid = isAuction ? nudPrice.Value : 0;
            DateTime? auctionEnd = isAuction ? auctionStart.AddHours((int)numAuctionHours.Value) : (DateTime?)null;
            object startTimeObj = isAuction ? (object)auctionStart : DBNull.Value;
            object endTimeObj = auctionEnd.HasValue ? (object)auctionEnd.Value : DBNull.Value;

            try
            {
                string savedRelativeImagePath = SaveImageToAppFolder();

                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        INSERT INTO products
                            (seller_id, title, description, category, price, stock,
                             is_rare_request, rare_approved, origin_country, estimated_value,
                             sale_type, current_bid, auction_start_time, auction_end_time, initial_end_time, reserve_price, image_path)
                        VALUES
                            (@sid, @title, @desc, @cat, @price, @stock,
                             @rare, FALSE, @origin, @est,
                             @saleType, @currentBid, @startTime, @endTime, @initEndTime, @reservePrice, @imgPath)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        string desc = txtDescription.Text.Trim();
                        string origin = txtOrigin.Text.Trim();

                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@desc", desc.Length == 0 ? (object)DBNull.Value : desc);
                        cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@price", nudPrice.Value);
                        cmd.Parameters.AddWithValue("@stock", (int)nudStock.Value);
                        cmd.Parameters.AddWithValue("@rare", chkRare.Checked);
                        cmd.Parameters.AddWithValue("@origin", chkRare.Checked ? (object)origin : DBNull.Value);
                        cmd.Parameters.AddWithValue("@est", chkRare.Checked && nudEstimated.Value > 0 ? (object)nudEstimated.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@saleType", saleType);
                        cmd.Parameters.AddWithValue("@currentBid", currentBid);
                        cmd.Parameters.AddWithValue("@startTime", startTimeObj);
                        cmd.Parameters.AddWithValue("@endTime", endTimeObj);
                        cmd.Parameters.AddWithValue("@initEndTime", endTimeObj);
                        cmd.Parameters.AddWithValue("@reservePrice", reservePrice.HasValue ? (object)reservePrice.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@imgPath", string.IsNullOrEmpty(savedRelativeImagePath) ? (object)DBNull.Value : savedRelativeImagePath);
                        cmd.ExecuteNonQuery();
                    }
                }

                string reserveText = reservePrice.HasValue ? $" (Gizli Rezerv: {reservePrice.Value:N2} ₺)" : "";
                string scheduleText = (isAuction && auctionStart > DateTime.Now.AddMinutes(1))
                    ? $"\nTakvim Başlangıcı: {auctionStart:dd.MM.yyyy HH:mm}"
                    : "";

                string msg = isAuction
                    ? $"Ürün {(int)numAuctionHours.Value} saatlik müzayede olarak kaydedildi!{reserveText}{scheduleText}"
                    : (chkRare.Checked ? "Ürün eklendi. Nadir eser başvurunuz kürator onayına gönderildi." : "Ürün başarıyla eklendi!");

                MessageBox.Show(msg, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}