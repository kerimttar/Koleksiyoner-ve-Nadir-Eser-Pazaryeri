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

        public AddProductFormcs()
        {
            InitializeComponent();
            btnSelectImage.Click += btnSelectImage_Click;
            var tip = new ToolTip();
            tip.SetToolTip(nudEstimated, "Nadir eserde Tahmini Değer; Müzayedede opsiyonel Gizli Rezerv Fiyat olarak kullanılır (0 = Rezervsiz).");
        }

        private void AddProductFormcs_Load(object sender, EventArgs e)
        {
            if (cmbSaleType.Items.Count > 0)
                cmbSaleType.SelectedIndex = 0; // Varsayılan: Sabit Fiyat
        }

        // BİLGİSAYARDAN ÜRÜN FOTOĞRAFI SEÇME VE ÖNİZLEME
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

        // Seçilen görseli uygulamanın çalıştığı klasördeki ProductImages dizinine kopyalar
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

            if (isAuction)
            {
                nudStock.Value = 1;
                nudStock.Enabled = false;
            }
            else
            {
                nudStock.Enabled = true;
            }

            txtOrigin.Enabled = chkRare.Checked;
            // Nadir eser onayında tahmini değer, müzayedede ise opsiyonel gizli rezerv fiyat olarak kullanılır
            nudEstimated.Enabled = chkRare.Checked || isAuction;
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

            if (isAuction && nudEstimated.Value > 0)
            {
                if (nudEstimated.Value < nudPrice.Value)
                {
                    MessageBox.Show("Gizli rezerv fiyat, müzayede başlangıç fiyatından düşük olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                reservePrice = nudEstimated.Value;
            }

            string saleType = isAuction ? "auction" : "direct";
            decimal currentBid = isAuction ? nudPrice.Value : 0;
            DateTime? auctionEnd = isAuction ? DateTime.Now.AddHours((int)numAuctionHours.Value) : (DateTime?)null;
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
                             sale_type, current_bid, auction_end_time, initial_end_time, reserve_price, image_path)
                        VALUES
                            (@sid, @title, @desc, @cat, @price, @stock,
                             @rare, FALSE, @origin, @est,
                             @saleType, @currentBid, @endTime, @initEndTime, @reservePrice, @imgPath)";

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
                        cmd.Parameters.AddWithValue("@endTime", endTimeObj);
                        cmd.Parameters.AddWithValue("@initEndTime", endTimeObj);
                        cmd.Parameters.AddWithValue("@reservePrice", reservePrice.HasValue ? (object)reservePrice.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@imgPath", string.IsNullOrEmpty(savedRelativeImagePath) ? (object)DBNull.Value : savedRelativeImagePath);
                        cmd.ExecuteNonQuery();
                    }
                }

                string reserveText = reservePrice.HasValue ? $" (Gizli Rezerv: {reservePrice.Value:N2} ₺)" : "";
                string msg = isAuction
                    ? $"Ürün {(int)numAuctionHours.Value} saatlik müzayede olarak yayına alındı!{reserveText}"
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