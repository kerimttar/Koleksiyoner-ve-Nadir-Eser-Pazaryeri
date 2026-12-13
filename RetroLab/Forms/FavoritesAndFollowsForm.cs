using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class FavoritesAndFollowsForm : Form
    {
        public FavoritesAndFollowsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void FavoritesAndFollowsForm_Load(object sender, EventArgs e)
        {
            LoadAllFavorites();
        }

        private void LoadAllFavorites()
        {
            LoadFavoriteProducts();
            LoadFollowedSellers();
            LoadWatchedAuctions();
        }

        private void LoadFavoriteProducts()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT p.product_id AS ""Ürün ID"",
                               p.title AS ""Ürün Adı"",
                               p.category AS ""Kategori"",
                               COALESCE(NULLIF(u.store_name, ''), u.full_name) AS ""Satıcı Mağaza"",
                               p.price AS ""Fiyat (₺)"",
                               p.stock AS ""Stok"",
                               CASE WHEN p.rare_approved = TRUE THEN 'Sertifikalı Nadir Eser' ELSE 'Standart' END AS ""Tür"",
                               f.created_at AS ""Eklenme Tarihi""
                        FROM favorites f
                        JOIN products p ON f.product_id = p.product_id
                        JOIN users u ON p.seller_id = u.user_id
                        WHERE f.user_id = @uid AND COALESCE(p.sale_type, 'direct') <> 'auction'
                        ORDER BY f.created_at DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvFavProducts.DataSource = dt;
                            if (dgvFavProducts.Rows.Count > 0) dgvFavProducts.Rows[0].Selected = true;
                            tabFavProducts.Text = $"Favori Ürünler ({dt.Rows.Count})";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Favori ürünler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFollowedSellers()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT u.user_id AS ""Satıcı ID"",
                               COALESCE(NULLIF(u.store_name, ''), u.full_name) AS ""Mağaza Adı"",
                               COALESCE((SELECT '★ ' || ROUND(AVG(sr.rating)::numeric, 2) || ' (' || COUNT(*) || ')' FROM seller_reviews sr WHERE sr.seller_id = u.user_id), 'Henüz Puanlanmadı') AS ""Mağaza Puanı"",
                               (SELECT COUNT(*) FROM products p WHERE p.seller_id = u.user_id AND p.stock > 0) AS ""Yayındaki İlan"",
                               sf.created_at AS ""Takip Tarihi""
                        FROM seller_followers sf
                        JOIN users u ON sf.seller_id = u.user_id
                        WHERE sf.follower_id = @uid
                        ORDER BY sf.created_at DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvFollowedSellers.DataSource = dt;
                            if (dgvFollowedSellers.Rows.Count > 0) dgvFollowedSellers.Rows[0].Selected = true;
                            tabFollowedSellers.Text = $"Takip Edilen Satıcılar ({dt.Rows.Count})";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takip edilen satıcılar yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWatchedAuctions()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT DISTINCT p.product_id AS ""Ürün ID"",
                               p.title AS ""Müzayede Eseri"",
                               COALESCE(NULLIF(u.store_name, ''), u.full_name) AS ""Satıcı"",
                               p.price AS ""Başlangıç (₺)"",
                               COALESCE(p.current_bid, p.price) AS ""Güncel Pey (₺)"",
                               CASE 
                                    WHEN p.stock <= 0 THEN 'Tamamlandı / Satıldı'
                                    WHEN p.auction_end_time <= CURRENT_TIMESTAMP THEN 'Süresi Doldu'
                                    WHEN p.highest_bidder_id = @uid THEN 'Canlı (Lidersiniz!)'
                                    ELSE 'Canlı Müzayede' END AS ""Durum"",
                               p.auction_end_time AS ""Bitiş Zamanı""
                        FROM products p
                        JOIN users u ON p.seller_id = u.user_id
                        LEFT JOIN favorites f ON f.product_id = p.product_id AND f.user_id = @uid
                        LEFT JOIN bids b ON b.product_id = p.product_id AND b.bidder_id = @uid
                        WHERE COALESCE(p.sale_type, 'direct') = 'auction'
                          AND (f.user_id IS NOT NULL OR b.bidder_id IS NOT NULL)
                        ORDER BY p.auction_end_time DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvWatchedAuctions.DataSource = dt;
                            if (dgvWatchedAuctions.Rows.Count > 0) dgvWatchedAuctions.Rows[0].Selected = true;
                            tabWatchedAuctions.Text = $"Takip Edilen Müzayedeler ({dt.Rows.Count})";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takip edilen müzayedeler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataGridViewRow GetSelectedRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return null;
            if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0];
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0) return grid.CurrentRow;
            return null;
        }

        private void btnOpenSelected_Click(object sender, EventArgs e)
        {
            if (tabFavMain.SelectedIndex == 0)
            {
                var row = GetSelectedRow(dgvFavProducts);
                if (row != null)
                {
                    int pid = Convert.ToInt32(row.Cells["Ürün ID"].Value);
                    using (var f = new ProductDetailForm(pid)) f.ShowDialog();
                    LoadAllFavorites();
                    return;
                }
            }
            else if (tabFavMain.SelectedIndex == 1)
            {
                var row = GetSelectedRow(dgvFollowedSellers);
                if (row != null)
                {
                    int sid = Convert.ToInt32(row.Cells["Satıcı ID"].Value);
                    using (var f = new StoreProfileForm(sid)) f.ShowDialog();
                    LoadAllFavorites();
                    return;
                }
            }
            else if (tabFavMain.SelectedIndex == 2)
            {
                var row = GetSelectedRow(dgvWatchedAuctions);
                if (row != null)
                {
                    int pid = Convert.ToInt32(row.Cells["Ürün ID"].Value);
                    using (var f = new ProductDetailForm(pid)) f.ShowDialog();
                    LoadAllFavorites();
                    return;
                }
            }

            MessageBox.Show("Lütfen listeden bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    if (tabFavMain.SelectedIndex == 0)
                    {
                        var row = GetSelectedRow(dgvFavProducts);
                        if (row == null)
                        {
                            MessageBox.Show("Lütfen listeden çıkarmak istediğiniz kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        int pid = Convert.ToInt32(row.Cells["Ürün ID"].Value);
                        using (var cmd = new NpgsqlCommand("DELETE FROM favorites WHERE user_id = @uid AND product_id = @pid", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", pid);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (tabFavMain.SelectedIndex == 1)
                    {
                        var row = GetSelectedRow(dgvFollowedSellers);
                        if (row == null)
                        {
                            MessageBox.Show("Lütfen listeden çıkarmak istediğiniz kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        int sid = Convert.ToInt32(row.Cells["Satıcı ID"].Value);
                        using (var cmd = new NpgsqlCommand("DELETE FROM seller_followers WHERE follower_id = @uid AND seller_id = @sid", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@sid", sid);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else if (tabFavMain.SelectedIndex == 2)
                    {
                        var row = GetSelectedRow(dgvWatchedAuctions);
                        if (row == null)
                        {
                            MessageBox.Show("Lütfen listeden çıkarmak istediğiniz kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        int pid = Convert.ToInt32(row.Cells["Ürün ID"].Value);
                        using (var cmd = new NpgsqlCommand("DELETE FROM favorites WHERE user_id = @uid AND product_id = @pid", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", pid);
                            int deleted = cmd.ExecuteNonQuery();
                            if (deleted == 0)
                            {
                                MessageBox.Show("Bu müzayede teklif verdiğiniz için izleme listenizde görünüyor ve aktif teklif kaydı olduğu için listeden kaldırılamaz.",
                                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                    }
                }

                LoadAllFavorites();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt kaldırılırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadAllFavorites();
    }
}