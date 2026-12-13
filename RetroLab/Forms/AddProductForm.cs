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
        private string _selectedImageSourcePath = null;

        public AddProductFormcs()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static object ToDbValue(decimal? value)
        {
            return value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static object ToDbValue(DateTime? value)
        {
            return value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private void AddProductFormcs_Load(object sender, EventArgs e)
        {
            if (cmbCategory.Items.Count > 0 && cmbCategory.SelectedIndex < 0)
                cmbCategory.SelectedIndex = 0;

            if (cmbSaleType.Items.Count > 0 && cmbSaleType.SelectedIndex < 0)
                cmbSaleType.SelectedIndex = 0;

            UpdateAuctionControls();
            UpdateRareControls();
        }

        private void cmbSaleType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            UpdateAuctionControls();
        }

        private void UpdateAuctionControls()
        {
            bool isAuction = string.Equals(
                cmbSaleType.SelectedItem?.ToString(),
                "Müzayede",
                StringComparison.OrdinalIgnoreCase);

            lblAuctionDuration.Visible = isAuction;
            numAuctionHours.Visible = isAuction;
            lblReserve.Visible = isAuction;
            nudReservePrice.Visible = isAuction;

            nudStock.Enabled = !isAuction;
            if (isAuction)
            {
                nudStock.Value = 1;
            }
        }

        private void chkRare_CheckedChanged(object sender, EventArgs e)
        {
            UpdateRareControls();
        }

        private void UpdateRareControls()
        {
            bool rare = chkRare.Checked;
            txtOrigin.Enabled = rare;
            nudEstimated.Enabled = rare;
            if (!rare)
            {
                txtOrigin.Clear();
                nudEstimated.Value = 0;
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Eser / Ürün Görseli Seç";
                ofd.Filter = "Görsel Dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm Dosyalar|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedImageSourcePath = ofd.FileName;
                    try
                    {
                        byte[] bytes = File.ReadAllBytes(ofd.FileName);
                        using (var ms = new MemoryStream(bytes))
                        {
                            pbPreview.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Görsel önizlemesi açılamadı: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private string SaveProductImageIfAny()
        {
            if (string.IsNullOrWhiteSpace(_selectedImageSourcePath) || !File.Exists(_selectedImageSourcePath))
                return null;

            string folder = Path.Combine(Application.StartupPath, "product_images");
            Directory.CreateDirectory(folder);

            string ext = Path.GetExtension(_selectedImageSourcePath);
            string fileName = $"prod_{CurrentUser.UserId}_{DateTime.Now:yyyyMMddHHmmssfff}{ext}";
            string destFull = Path.Combine(folder, fileName);
            File.Copy(_selectedImageSourcePath, destFull, true);

            return Path.Combine("product_images", fileName).Replace('\\', '/');
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string category = cmbCategory.SelectedItem != null ? cmbCategory.SelectedItem.ToString() : "Genel";
            string desc = txtDescription.Text.Trim();
            decimal price = nudPrice.Value;
            bool isAuction = string.Equals(
                cmbSaleType.SelectedItem != null ? cmbSaleType.SelectedItem.ToString() : "",
                "Müzayede",
                StringComparison.OrdinalIgnoreCase);
            int stock = isAuction ? 1 : (int)nudStock.Value;
            bool rareReq = chkRare.Checked;
            string origin = rareReq ? txtOrigin.Text.Trim() : null;
            decimal? estVal = (rareReq && nudEstimated.Value > 0) ? nudEstimated.Value : (decimal?)null;
            decimal? reserve = (isAuction && nudReservePrice.Value > 0) ? nudReservePrice.Value : (decimal?)null;
            int hours = (int)numAuctionHours.Value;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Lütfen eser / ürün başlığı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Fiyat / başlangıç fiyatı 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rareReq && string.IsNullOrWhiteSpace(origin))
            {
                MessageBox.Show("Nadir eser başvurusu için menşei (ülke / dönem) alanı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string savedImagePath = SaveProductImageIfAny();
                DateTime now = DateTime.Now;
                DateTime? endTime = isAuction ? now.AddHours(hours) : (DateTime?)null;

                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        INSERT INTO products (
                            seller_id, title, description, category, price, stock,
                            sale_type, current_bid, reserve_price,
                            auction_start_time, auction_end_time, initial_end_time, auction_stage,
                            is_rare_request, rare_approved, origin_country, estimated_value, image_path
                        )
                        VALUES (
                            @sid, @title, @desc, @cat, @price, @stock,
                            @stype, @curBid, @resPrice,
                            @startTime, @endTime, @initEnd, @stage,
                            @rareReq, FALSE, @origin, @estVal, @imgPath
                        )";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@desc", ToDbValue(desc));
                        cmd.Parameters.AddWithValue("@cat", category);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@stype", isAuction ? "auction" : "direct");
                        cmd.Parameters.AddWithValue("@curBid", isAuction ? price : 0m);
                        cmd.Parameters.AddWithValue("@resPrice", ToDbValue(reserve));
                        cmd.Parameters.AddWithValue("@startTime", isAuction ? (object)now : DBNull.Value);
                        cmd.Parameters.AddWithValue("@endTime", ToDbValue(endTime));
                        cmd.Parameters.AddWithValue("@initEnd", ToDbValue(endTime));
                        cmd.Parameters.AddWithValue("@stage", isAuction ? (object)"ACTIVE" : DBNull.Value);
                        cmd.Parameters.AddWithValue("@rareReq", rareReq);
                        cmd.Parameters.AddWithValue("@origin", ToDbValue(origin));
                        cmd.Parameters.AddWithValue("@estVal", ToDbValue(estVal));
                        cmd.Parameters.AddWithValue("@imgPath", ToDbValue(savedImagePath));
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("İlan başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan kaydedilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}