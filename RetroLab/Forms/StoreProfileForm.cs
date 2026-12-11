using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class StoreProfileForm : Form
    {
        private readonly int _sellerId;
        private string _storeName = "Mağaza";
        private bool _isFollowing = false;

        public StoreProfileForm(int sellerId)
        {
            _sellerId = sellerId;
            InitializeComponent();

            this.Load += StoreProfileForm_Load;
            lblStoreTitle.Cursor = Cursors.Hand;
            lblStoreTitle.Click += (s, e) => ReportStoreAccount();
            btnFollowToggle.Click += btnFollowToggle_Click;
            btnMessageStore.Click += btnMessageStore_Click;
            dgvListings.CellDoubleClick += dgvListings_CellDoubleClick;
            dgvReviews.CellDoubleClick += dgvReviews_CellDoubleClick;
        }

        private void StoreProfileForm_Load(object sender, EventArgs e)
        {
            LoadStoreHeaderAndStats();
            LoadActiveListings();
            LoadStoreReviews();
        }

        private void ReportStoreAccount()
        {
            if (CurrentUser.UserId <= 0 || CurrentUser.Role == "Guest" || _sellerId == CurrentUser.UserId) return;

            var ans = MessageBox.Show(
                $"'{_storeName}' mağaza hesabını kural ihlali nedeniyle şikayet etmek istiyor musunuz?",
                "Kullanıcı / Mağaza Şikayeti", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ans == DialogResult.Yes)
            {
                using (var rep = new ReportForm("USER", _sellerId, $"Mağaza #{_sellerId} - {_storeName}"))
                {
                    rep.ShowDialog(this);
                }
            }
        }

        private void dgvReviews_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (CurrentUser.UserId <= 0 || CurrentUser.Role == "Guest") return;
            if (!dgvReviews.Columns.Contains("ID")) return;

            int reviewId = Convert.ToInt32(dgvReviews.Rows[e.RowIndex].Cells["ID"].Value);
            string buyer = Convert.ToString(dgvReviews.Rows[e.RowIndex].Cells["Alıcı"].Value);
            string comment = Convert.ToString(dgvReviews.Rows[e.RowIndex].Cells["Alıcı Yorumu"].Value);

            var ans = MessageBox.Show(
                $"'{buyer}' kullanıcısının yorumunu kural ihlali nedeniyle şikayet etmek istiyor musunuz?",
                "Yorum Şikayeti", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ans == DialogResult.Yes)
            {
                using (var rep = new ReportForm("REVIEW", reviewId, $"Yorum #{reviewId} ({buyer}): {comment}"))
                {
                    rep.ShowDialog(this);
                }
            }
        }

        private void LoadStoreHeaderAndStats()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT COALESCE(NULLIF(u.store_name, ''), u.full_name) AS sname,
                               COALESCE(u.seller_status, 'None') AS sstatus,
                               u.created_at,
                               COALESCE((SELECT ROUND(AVG(rating)::numeric, 2) FROM seller_reviews WHERE seller_id = u.user_id), 0) AS avg_rating,
                               COALESCE((SELECT COUNT(1) FROM seller_reviews WHERE seller_id = u.user_id), 0) AS review_count,
                               COALESCE((SELECT COUNT(1) FROM seller_followers WHERE seller_id = u.user_id), 0) AS follower_count,
                               COALESCE((SELECT COUNT(1) FROM seller_followers WHERE seller_id = u.user_id AND follower_id = @uid), 0) AS is_following
                        FROM users u
                        WHERE u.user_id = @sid";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", _sellerId);
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                _storeName = r.IsDBNull(0) ? "Mağaza" : r.GetString(0);
                                string status = r.IsDBNull(1) ? "None" : r.GetString(1);
                                DateTime memberSince = r.IsDBNull(2) ? DateTime.Now : r.GetDateTime(2);
                                decimal avgRating = r.IsDBNull(3) ? 0m : r.GetDecimal(3);
                                long reviewCount = r.IsDBNull(4) ? 0L : r.GetInt64(4);
                                long followerCount = r.IsDBNull(5) ? 0L : r.GetInt64(5);
                                _isFollowing = !r.IsDBNull(6) && r.GetInt64(6) > 0;

                                lblStoreTitle.Text = _storeName + (status == "Approved" ? "  [Onaylı Mağaza]" : "") + "  (Şikayet Et ⚑)";
                                string ratingText = reviewCount > 0
                                    ? $"★ {avgRating:0.00} / 5.00 ({reviewCount} değerlendirme)"
                                    : "★ Henüz değerlendirme yapılmadı";

                                lblStoreMeta.Text = $"{ratingText}   |   {followerCount} Takipçi   |   Üyelik: {memberSince:yyyy}";
                                this.Text = $"RetroLab - {_storeName} Mağaza Profili";
                            }
                        }
                    }
                }

                UpdateFollowButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mağaza bilgileri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateFollowButtonState()
        {
            if (CurrentUser.UserId <= 0 || CurrentUser.Role == "Guest")
            {
                btnFollowToggle.Enabled = false;
                btnFollowToggle.Text = "Takip İçin Giriş Yap";
                btnMessageStore.Enabled = false;
                return;
            }

            if (_sellerId == CurrentUser.UserId)
            {
                btnFollowToggle.Enabled = false;
                btnFollowToggle.Text = "Kendi Mağazanız";
                btnMessageStore.Enabled = false;
                return;
            }

            btnFollowToggle.Enabled = true;
            btnMessageStore.Enabled = true;

            if (_isFollowing)
            {
                btnFollowToggle.Text = "✓ Takip Ediliyor";
                btnFollowToggle.BackColor = Color.FromArgb(46, 125, 50);
                btnFollowToggle.ForeColor = Color.White;
            }
            else
            {
                btnFollowToggle.Text = "+ Mağazayı Takip Et";
                btnFollowToggle.BackColor = Color.FromArgb(21, 101, 192);
                btnFollowToggle.ForeColor = Color.White;
            }
        }

        private void LoadActiveListings()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT p.product_id AS ""ID"",
                               p.title AS ""Ürün Adı"",
                               p.category AS ""Kategori"",
                               CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN 'Müzayede' ELSE 'Sabit Fiyat' END AS ""Satış Türü"",
                               CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN COALESCE(p.current_bid, p.price) ELSE p.price END AS ""Fiyat / Pey (₺)"",
                               p.stock AS ""Stok"",
                               CASE WHEN p.rare_approved = TRUE THEN 'Sertifikalı Nadir Eser' ELSE 'Standart' END AS ""Durum""
                        FROM products p
                        WHERE p.seller_id = @sid
                          AND p.stock > 0
                          AND COALESCE(p.is_hidden_by_moderation, FALSE) = FALSE
                        ORDER BY p.product_id DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", _sellerId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvListings.DataSource = dt;
                            tabListings.Text = $"Yayındaki İlanlar ({dt.Rows.Count})";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mağaza ilanları yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStoreReviews()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT r.review_id AS ""ID"",
                               r.order_id AS ""Sipariş No"",
                               p.title AS ""Satın Alınan Ürün"",
                               u.full_name AS ""Alıcı"",
                               REPEAT('★', r.rating) || REPEAT('☆', 5 - r.rating) || ' (' || r.rating || '/5)' AS ""Puan"",
                               COALESCE(NULLIF(r.comment, ''), '(Yorum yazılmadı)') AS ""Alıcı Yorumu"",
                               r.created_at AS ""Tarih""
                        FROM seller_reviews r
                        JOIN users u ON r.buyer_id = u.user_id
                        JOIN products p ON r.product_id = p.product_id
                        WHERE r.seller_id = @sid
                        ORDER BY r.created_at DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", _sellerId);
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvReviews.DataSource = dt;
                            if (dgvReviews.Columns.Contains("ID")) dgvReviews.Columns["ID"].Visible = false;
                            tabReviews.Text = $"Alıcı Değerlendirmeleri ({dt.Rows.Count})";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Değerlendirmeler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFollowToggle_Click(object sender, EventArgs e)
        {
            if (CurrentUser.UserId <= 0 || CurrentUser.Role == "Guest" || _sellerId == CurrentUser.UserId) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    if (_isFollowing)
                    {
                        using (var cmd = new NpgsqlCommand("DELETE FROM seller_followers WHERE follower_id = @uid AND seller_id = @sid", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@sid", _sellerId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var cmd = new NpgsqlCommand(@"
                            INSERT INTO seller_followers (follower_id, seller_id)
                            VALUES (@uid, @sid)
                            ON CONFLICT (follower_id, seller_id) DO NOTHING", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@sid", _sellerId);
                            cmd.ExecuteNonQuery();
                        }

                        NotificationService.Send(_sellerId, "Mağaza", "Yeni Takipçi!",
                            $"{CurrentUser.FullName} mağazanızı takip etmeye başladı.", "SellerDashboard", CurrentUser.UserId);
                    }
                }

                LoadStoreHeaderAndStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takip işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMessageStore_Click(object sender, EventArgs e)
        {
            if (_sellerId == CurrentUser.UserId) return;

            using (var msgForm = new MessagesAndDisputesForm(_sellerId, null))
            {
                msgForm.ShowDialog();
            }
        }

        private void dgvListings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int productId = Convert.ToInt32(dgvListings.Rows[e.RowIndex].Cells["ID"].Value);
            using (var detail = new ProductDetailForm(productId))
            {
                detail.ShowDialog();
            }
            LoadActiveListings();
        }
    }
}