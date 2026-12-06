using System;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class AddProductFormcs : Form
    {
        public AddProductFormcs()
        {
            InitializeComponent();
        }

        // Nadir eser kutusu işaretlenince menşei ve tahmini değer alanları açılır
        private void chkRare_CheckedChanged(object sender, EventArgs e)
        {
            txtOrigin.Enabled = chkRare.Checked;
            nudEstimated.Enabled = chkRare.Checked;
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
                MessageBox.Show("Fiyat 0'dan büyük olmalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chkRare.Checked && txtOrigin.Text.Trim().Length == 0)
            {
                MessageBox.Show("Nadir eser başvurusu için menşei (ülke) girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        INSERT INTO products
                            (seller_id, title, description, category, price, stock,
                             is_rare_request, rare_approved, origin_country, estimated_value)
                        VALUES
                            (@sid, @title, @desc, @cat, @price, @stock,
                             @rare, FALSE, @origin, @est)";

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
                        cmd.ExecuteNonQuery();
                    }
                }

                string msg = chkRare.Checked
                    ? "Ürün eklendi. Nadir eser başvurunuz kürator onayına gönderildi."
                    : "Ürün başarıyla eklendi!";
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
