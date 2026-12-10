using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class SellerDashboardForm : Form
    {
        public SellerDashboardForm()
        {
            InitializeComponent();
            btnUpdateStock.Click += btnUpdateStock_Click;
            dgvMyProducts.CellDoubleClick += dgvMyProducts_CellDoubleClick;
            dgvOffers.CellDoubleClick += dgvOffers_CellDoubleClick;
            dgvMyProducts.SelectionChanged += (s, e) => UpdateProductActionButton();
        }

        private void SellerDashboardForm_Load(object sender, EventArgs e)
        {
            LoadSellerSummary();
            LoadMyProducts();
            LoadIncomingOffers();
            UpdateProductActionButton();
        }

        // Satıcının Escrow'da bekleyen ve tamamlanan toplam bakiyesini üst başlıkta gösterir
        private void LoadSellerSummary()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT 
                            COALESCE(SUM(CASE WHEN o.status IN ('Escrow (Güvende)', 'Kargoda') THEN oi.quantity * oi.unit_price ELSE 0 END), 0) AS escrow_total,
                            COALESCE(SUM(CASE WHEN o.status IN ('Tamamlandı', 'Completed') THEN oi.quantity * oi.unit_price ELSE 0 END), 0) AS released_total
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE p.seller_id = @sid";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                decimal escrowTotal = r.GetDecimal(0);
                                decimal releasedTotal = r.GetDecimal(1);
                                lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName} | Escrow Havuzu: {escrowTotal:N2} ₺ | Aktarılan Kazanç: {releasedTotal:N2} ₺";
                                return;
                            }
                        }
                    }
                }
            }
            catch { }

            lblTitle.Text = $"Satıcı Paneli - {CurrentUser.FullName}";
        }

        // Seçili ürünün durumuna göre butonu dinamik olarak 'Kargo Takip No Gir' veya 'Stok Güncelle' yapar
        private void UpdateProductActionButton()
        {
            if (dgvMyProducts.SelectedRows.Count > 0)
            {
                string status = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Durum / Escrow"].Value);
                if (status.StartsWith("Escrow") || status.StartsWith("Kargoda"))
                {
                    btnUpdateStock.Text = "Kargo Takip No Gir";
                    return;
                }
            }
            btnUpdateStock.Text = "Stok Güncelle";
        }

        private void LoadMyProducts()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT p.product_id AS ""ID"",
                               p.title AS ""Ürün Adı"",
                               p.category AS ""Kategori"",
                               CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN 'Müzayede' ELSE 'Sabit Fiyat' END AS ""Satış Türü"",
                               p.price AS ""Fiyat (₺)"",
                               COALESCE(p.current_bid, 0) AS ""Güncel Pey (₺)"",
                               p.stock AS ""Stok"",
                               COALESCE(
                                   (SELECT o.status || COALESCE(' (' || o.tracking_number || ')', '')
                                    FROM orders o 
                                    JOIN order_items oi ON o.order_id = oi.order_id 
                                    WHERE oi.product_id = p.product_id 
                                    ORDER BY o.order_id DESC LIMIT 1),
                                   CASE WHEN p.rare_approved = TRUE THEN 'Nadir Eser (Onaylı)'
                                        WHEN p.is_rare_request = TRUE THEN 'Nadir Onayı Bekliyor'
                                        ELSE 'Satışta' END
                               ) AS ""Durum / Escrow"",
                               p.certificate_code AS ""Sertifika Kodu""
                        FROM products p
                        WHERE p.seller_id = @sid
                        ORDER BY p.product_id DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMyProducts.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadIncomingOffers()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT o.offer_id AS ""Teklif ID"",
                               p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               u.full_name AS ""Alıcı"",
                               p.price AS ""Liste Fiyatı (₺)"",
                               o.offered_price AS ""Teklif Edilen (₺)"",
                               CASE o.status 
                                    WHEN 'pending' THEN 'Beklemede'
                                    WHEN 'accepted' THEN 'Onaylandı'
                                    WHEN 'rejected' THEN 'Reddedildi'
                                    WHEN 'used' THEN 'Sipariş Verildi'
                                    ELSE o.status END AS ""Durum""
                        FROM offers o
                        JOIN products p ON o.product_id = p.product_id
                        JOIN users u ON o.buyer_id = u.user_id
                        WHERE p.seller_id = @sid
                        ORDER BY o.created_at DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvOffers.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklifler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShipOrderForProduct(int productId, string productTitle)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string findOrderSql = @"
                        SELECT o.order_id, o.status, o.tracking_number
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE p.product_id = @pid AND p.seller_id = @sid
                        ORDER BY o.order_id DESC LIMIT 1";

                    int orderId = 0;
                    string orderStatus = null;
                    string currentTracking = null;

                    using (var cmd = new NpgsqlCommand(findOrderSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", productId);
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                orderId = r.GetInt32(0);
                                orderStatus = r.GetString(1);
                                currentTracking = r.IsDBNull(2) ? "" : r.GetString(2);
                            }
                        }
                    }

                    if (orderId == 0)
                    {
                        MessageBox.Show("Bu ürün için henüz oluşturulmuş bir sipariş bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (orderStatus == "Tamamlandı" || orderStatus == "Completed")
                    {
                        MessageBox.Show($"#{orderId} numaralı sipariş zaten teslim edildi ve Escrow ödemesi tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string trackingNo = Microsoft.VisualBasic.Interaction.InputBox(
                        $"Sipariş #{orderId} ('{productTitle}') için Kargo Takip Numarasını girin:\n(Kargoya verildiğinde alıcının 7 günlük teslimat onay süresi başlar.)",
                        "Kargo Bilgisi Gir",
                        string.IsNullOrEmpty(currentTracking) ? "YK-" + DateTime.Now.ToString("yyMMdd") + "-" + orderId : currentTracking);

                    if (string.IsNullOrWhiteSpace(trackingNo)) return;

                    string shipSql = @"
                        UPDATE orders 
                        SET status = 'Kargoda',
                            tracking_number = @track,
                            shipped_at = CURRENT_TIMESTAMP,
                            escrow_release_at = CURRENT_TIMESTAMP + INTERVAL '7 days'
                        WHERE order_id = @oid";

                    using (var upCmd = new NpgsqlCommand(shipSql, conn))
                    {
                        upCmd.Parameters.AddWithValue("@track", trackingNo.Trim());
                        upCmd.Parameters.AddWithValue("@oid", orderId);
                        upCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Kargo takip numarası ({trackingNo.Trim()}) kaydedildi! Sipariş 'Kargoda' durumuna güncellendi.", "Kargo Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSellerSummary();
                    LoadMyProducts();
                    UpdateProductActionButton();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kargo bilgisi güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMyProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int productId = Convert.ToInt32(dgvMyProducts.Rows[e.RowIndex].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.Rows[e.RowIndex].Cells["Ürün Adı"].Value);
            ShipOrderForProduct(productId, title);
        }

        private void dgvOffers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int productId = Convert.ToInt32(dgvOffers.Rows[e.RowIndex].Cells["Ürün ID"].Value);
            string title = Convert.ToString(dgvOffers.Rows[e.RowIndex].Cells["Ürün Adı"].Value);
            ShipOrderForProduct(productId, title);
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvMyProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Ürün Adı"].Value);
            string status = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Durum / Escrow"].Value);

            if (status.StartsWith("Escrow") || status.StartsWith("Kargoda"))
            {
                ShipOrderForProduct(productId, title);
                return;
            }

            string saleType = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Satış Türü"].Value);
            if (saleType == "Müzayede")
            {
                MessageBox.Show("Müzayede ürünlerinin stoğu 1 adet ile sınırlıdır, değiştirilemez.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int currentStock = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["Stok"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"'{title}' ürünü için yeni stok miktarını girin (0 girerseniz ürün vitrinden gizlenir):",
                "Stok Güncelle",
                currentStock.ToString());

            if (string.IsNullOrWhiteSpace(input)) return;

            if (!int.TryParse(input.Trim(), out int newStock) || newStock < 0)
            {
                MessageBox.Show("Lütfen 0 veya pozitif bir tam sayı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("UPDATE products SET stock = @stock WHERE product_id = @id AND seller_id = @sid", conn))
                {
                    cmd.Parameters.AddWithValue("@stock", newStock);
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show($"Stok miktarı {newStock} adet olarak güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOfferStatus(string newStatus)
        {
            if (dgvOffers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden işlem yapmak istediğiniz teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = Convert.ToString(dgvOffers.SelectedRows[0].Cells["Durum"].Value);
            if (currentStatus != "Beklemede")
            {
                MessageBox.Show("Bu teklif zaten sonuçlandırılmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int offerId = Convert.ToInt32(dgvOffers.SelectedRows[0].Cells["Teklif ID"].Value);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = "UPDATE offers SET status = @status WHERE offer_id = @oid";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@oid", offerId);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadIncomingOffers();
                string msg = newStatus == "accepted" ? "Pazarlık teklifi onaylandı!" : "Pazarlık teklifi reddedildi.";
                MessageBox.Show(msg, "Teklif Güncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklif güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcceptOffer_Click(object sender, EventArgs e) => UpdateOfferStatus("accepted");
        private void btnRejectOffer_Click(object sender, EventArgs e) => UpdateOfferStatus("rejected");

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddProductFormcs())
            {
                addForm.ShowDialog();
            }
            LoadSellerSummary();
            LoadMyProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMyProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvMyProducts.SelectedRows[0].Cells["ID"].Value);
            string title = Convert.ToString(dgvMyProducts.SelectedRows[0].Cells["Ürün Adı"].Value);

            var answer = MessageBox.Show($"'{title}' ürününü silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("DELETE FROM products WHERE product_id = @id AND seller_id = @sid", conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
                LoadMyProducts();
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "23503")
            {
                var archiveAnswer = MessageBox.Show(
                    "Bu ürünün geçmiş sipariş/teklif kayıtları bulunduğu için tamamen silinemiyor.\n\nStoğunu 0 yaparak vitrinden (yayından) kaldırmak ister misiniz?",
                    "Yayından Kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (archiveAnswer == DialogResult.Yes)
                {
                    using (var conn = DbHelper.GetConnection())
                    using (var cmd = new NpgsqlCommand("UPDATE products SET stock = 0 WHERE product_id = @id AND seller_id = @sid", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.ExecuteNonQuery();
                    }
                    LoadMyProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSellerSummary();
            LoadMyProducts();
            LoadIncomingOffers();
            UpdateProductActionButton();
        }

        private void btnBackHome_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SellerDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            var home = Application.OpenForms.OfType<HomeForm>().FirstOrDefault();
            if (home != null)
            {
                home.Show();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}