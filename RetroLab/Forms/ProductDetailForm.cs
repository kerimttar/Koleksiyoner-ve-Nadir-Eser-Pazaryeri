using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class ProductDetailForm : Form
    {
        private int _productId;
        private int _sellerId;
        private string _title;
        private decimal _price;
        private decimal _startingPrice;
        private int _stock;
        private bool _hasDiscount = false;
        private bool _isFavorited = false;
        private bool _isHiddenByModeration = false;

        // Müzayede değişkenleri
        private string _saleType = "direct";
        private decimal _currentBid = 0;
        private decimal _highestMaxBid = 0;
        private decimal? _reservePrice = null;
        private int? _highestBidderId = null;
        private DateTime? _auctionStartTime = null;
        private DateTime? _auctionEndTime = null;
        private DateTime? _initialEndTime = null;
        private string _auctionStage = "ACTIVE";
        private DateTime? _reserveDecisionDeadline = null;
        private DateTime? _winnerPaymentDeadline = null;

        // Nadir eser & sertifika bilgileri
        private bool _isRareApproved = false;
        private string _certificateCode = null;
        private string _originCountry = null;
        private decimal? _estimatedValue = null;
        private string _storeName = null;

        private bool IsGuest => CurrentUser.UserId == 0 || CurrentUser.Role == "Guest";
        private bool IsOwnProduct => !IsGuest && _sellerId == CurrentUser.UserId;

        public ProductDetailForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            btnViewCertificate.Click += btnViewCertificate_Click;
            btnFavorite.Click += btnFavorite_Click;
            btnAskSeller.Click += btnAskSeller_Click;

            lblSeller.Cursor = Cursors.Hand;
            lblSeller.Click += (s, e) => OpenStoreProfile();
        }

        public ProductDetailForm(int productId) : this()
        {
            _productId = productId;
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            AuctionLifecycleService.ProcessAllAuctions();
            LoadProductDetail();
            LoadFavoriteState();
        }

        private static bool TryParseAmount(string rawText, out decimal amount)
        {
            amount = 0m;
            if (string.IsNullOrWhiteSpace(rawText)) return false;

            string cleaned = rawText.Replace("₺", "").Trim();
            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out amount))
                return true;

            string normalized = cleaned.Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out amount);
        }

        private (bool bidRestricted, bool buyRestricted, string reason) GetBuyerRestrictions(NpgsqlConnection conn, NpgsqlTransaction tr = null)
        {
            if (IsGuest) return (false, false, "");

            string sql = @"
                SELECT COALESCE(bid_restricted, FALSE),
                       COALESCE(buy_restricted, FALSE),
                       COALESCE(restriction_reason, 'Hesabınızda moderasyon kısıtlaması bulunuyor.')
                FROM users
                WHERE user_id = @uid";

            using (var cmd = tr != null ? new NpgsqlCommand(sql, conn, tr) : new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return (r.GetBoolean(0), r.GetBoolean(1), r.GetString(2));
                    }
                }
            }
            return (false, false, "");
        }

        private void OpenStoreProfile()
        {
            if (_sellerId <= 0) return;

            using (var storeForm = new StoreProfileForm(_sellerId))
            {
                storeForm.ShowDialog();
            }
            AuctionLifecycleService.ProcessAllAuctions();
            LoadProductDetail();
        }

        private decimal GetMinBidIncrement(decimal currentPrice)
        {
            if (currentPrice < 1000m) return 50m;
            if (currentPrice < 10000m) return 250m;
            if (currentPrice < 50000m) return 1000m;
            return 2500m;
        }

        private void UpdateAuctionLabels()
        {
            decimal minNextBid = _currentBid + GetMinBidIncrement(_currentBid);
            string reserveInfo = "";
            if (_reservePrice.HasValue && _reservePrice.Value > 0)
            {
                reserveInfo = _currentBid >= _reservePrice.Value ? " | Rezerv: Aşıldı" : " | Rezerv: Bekleniyor";
            }

            string myMaxInfo = (!IsGuest && _highestBidderId == CurrentUser.UserId && _highestMaxBid > _currentBid)
                ? $" (Oto-Üst Limitiniz: {_highestMaxBid:N2} ₺)"
                : "";

            lblAuctionInfo.Text = $"Güncel Teklif: {_currentBid:N2} ₺{myMaxInfo} | En Az Yeni Pey: {minNextBid:N2} ₺{reserveInfo}";
        }

        private void LoadFavoriteState()
        {
            if (IsGuest)
            {
                btnFavorite.Text = "☆ Favoriye Ekle";
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("SELECT COUNT(1) FROM favorites WHERE user_id = @uid AND product_id = @pid", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@pid", _productId);
                    _isFavorited = Convert.ToInt64(cmd.ExecuteScalar()) > 0;
                }
            }
            catch
            {
                _isFavorited = false;
            }

            UpdateFavoriteButtonUI();
        }

        private void UpdateFavoriteButtonUI()
        {
            if (_isFavorited)
            {
                btnFavorite.Text = "♥ Favorilerimde";
                btnFavorite.BackColor = Theme.Hata;
                btnFavorite.ForeColor = Color.White;
            }
            else
            {
                btnFavorite.Text = "♡ Favoriye Ekle";
                btnFavorite.BackColor = Theme.UyariAcik;
                btnFavorite.ForeColor = Theme.Murekkep;
            }
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Favorilere eklemek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (IsOwnProduct)
            {
                MessageBox.Show("Kendi ilanınızı favorilere ekleyemezsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    if (_isFavorited)
                    {
                        using (var cmd = new NpgsqlCommand("DELETE FROM favorites WHERE user_id = @uid AND product_id = @pid", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", _productId);
                            cmd.ExecuteNonQuery();
                        }
                        _isFavorited = false;
                    }
                    else
                    {
                        using (var cmd = new NpgsqlCommand("INSERT INTO favorites (user_id, product_id) VALUES (@uid, @pid) ON CONFLICT DO NOTHING", conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", _productId);
                            cmd.ExecuteNonQuery();
                        }
                        _isFavorited = true;
                    }
                }

                UpdateFavoriteButtonUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Favori güncellenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAskSeller_Click(object sender, EventArgs e)
        {
            if (_sellerId <= 0) return;

            if (IsGuest || IsOwnProduct)
            {
                OpenStoreProfile();
                return;
            }

            var choice = MessageBox.Show(
                $"'{_storeName}' / '{_title}' için işlem seçin:\n\n" +
                "• EVET: Satıcı Mağaza Profilini Aç (Puan, Yorumlar, İlanlar & Takip Et)\n" +
                "• HAYIR: Satıcıya Ürün Hakkında Soru Gönder\n" +
                "• İPTAL: Bu İlanı / Satıcıyı Şikayet Et (Ekran 9)",
                "Mağaza Profili, İletişim & Şikayet", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                OpenStoreProfile();
                return;
            }

            if (choice == DialogResult.Cancel)
            {
                var repAsk = MessageBox.Show(
                    $"'{_title}' ilanı hakkında kural ihlali şikayeti oluşturmak istiyor musunuz?",
                    "İlan Şikayeti", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (repAsk == DialogResult.Yes)
                {
                    using (var repForm = new ReportForm("PRODUCT", _productId, $"İlan #{_productId} - {_title}"))
                    {
                        repForm.ShowDialog(this);
                    }
                }
                return;
            }

            string question = Microsoft.VisualBasic.Interaction.InputBox(
                $"'{_storeName}' mağazasına '{_title}' eseri hakkında sorunuzu yazın:",
                "Satıcıya Soru Sor", "");

            if (string.IsNullOrWhiteSpace(question)) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO messages (product_id, sender_id, receiver_id, content)
                    VALUES (@pid, @sid, @rid, @msg)", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", _productId);
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@rid", _sellerId);
                    cmd.Parameters.AddWithValue("@msg", question.Trim());
                    cmd.ExecuteNonQuery();
                }

                NotificationService.Send(_sellerId, "Mesaj", "Yeni Ürün Sorusu",
                    $"{CurrentUser.FullName}, '{_title}' eseriniz hakkında bir soru sordu.", "Messages", _productId);

                MessageBox.Show("Sorunuz satıcıya iletildi! Yanıtları üst menüdeki 'Mesajlar & İade' ekranından takip edebilirsiniz.",
                    "Soru Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductDetail()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT p.title, p.description, p.category, p.price, p.stock, p.rare_approved,
                               COALESCE(NULLIF(u.store_name, ''), u.full_name) AS store_name,
                               COALESCE(p.sale_type, 'direct') AS sale_type,
                               COALESCE(p.current_bid, 0) AS current_bid,
                               p.auction_end_time,
                               p.highest_bidder_id,
                               (SELECT offered_price FROM offers 
                                WHERE product_id = p.product_id 
                                  AND buyer_id = @uid 
                                  AND status = 'accepted' 
                                ORDER BY offer_id DESC LIMIT 1) AS accepted_offer,
                               p.image_path,
                               p.certificate_code,
                               p.origin_country,
                               p.estimated_value,
                               p.seller_id,
                               p.initial_end_time,
                               p.reserve_price,
                               COALESCE(p.highest_max_bid, 0) AS highest_max_bid,
                               COALESCE((SELECT ROUND(AVG(rating)::numeric, 1) FROM seller_reviews WHERE seller_id = u.user_id), 0) AS seller_rating,
                               (SELECT COUNT(*) FROM seller_reviews WHERE seller_id = u.user_id) AS review_count,
                               COALESCE(p.auction_stage, 'ACTIVE') AS auction_stage,
                               p.reserve_decision_deadline,
                               p.winner_payment_deadline,
                               p.auction_start_time,
                               COALESCE(p.is_hidden_by_moderation, FALSE)
                        FROM products p
                        JOIN users u ON p.seller_id = u.user_id
                        WHERE p.product_id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _productId);
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _title = reader.GetString(0);
                                string desc = reader.IsDBNull(1) ? "Açıklama yok." : reader.GetString(1);
                                string cat = reader.GetString(2);
                                decimal listPrice = reader.GetDecimal(3);
                                _startingPrice = listPrice;
                                _stock = reader.GetInt32(4);
                                _isRareApproved = reader.GetBoolean(5);
                                _storeName = reader.GetString(6);
                                _saleType = reader.GetString(7);
                                _currentBid = reader.GetDecimal(8);
                                _auctionEndTime = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9);
                                _highestBidderId = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10);
                                decimal? acceptedOffer = reader.IsDBNull(11) ? (decimal?)null : reader.GetDecimal(11);
                                string imagePath = reader.IsDBNull(12) ? null : reader.GetString(12);
                                _certificateCode = reader.IsDBNull(13) ? null : reader.GetString(13);
                                _originCountry = reader.IsDBNull(14) ? null : reader.GetString(14);
                                _estimatedValue = reader.IsDBNull(15) ? (decimal?)null : reader.GetDecimal(15);
                                _sellerId = reader.GetInt32(16);
                                _initialEndTime = reader.IsDBNull(17) ? _auctionEndTime : reader.GetDateTime(17);
                                _reservePrice = reader.IsDBNull(18) ? (decimal?)null : reader.GetDecimal(18);
                                _highestMaxBid = reader.GetDecimal(19);
                                decimal sellerRating = reader.GetDecimal(20);
                                int reviewCount = reader.GetInt32(21);
                                _auctionStage = reader.GetString(22);
                                _reserveDecisionDeadline = reader.IsDBNull(23) ? (DateTime?)null : reader.GetDateTime(23);
                                _winnerPaymentDeadline = reader.IsDBNull(24) ? (DateTime?)null : reader.GetDateTime(24);
                                _auctionStartTime = reader.IsDBNull(25) ? (DateTime?)null : reader.GetDateTime(25);
                                _isHiddenByModeration = !reader.IsDBNull(26) && reader.GetBoolean(26);

                                if (_highestMaxBid <= 0) _highestMaxBid = _currentBid;

                                LoadProductImage(imagePath);

                                _hasDiscount = (_saleType != "auction" && acceptedOffer.HasValue);
                                _price = _hasDiscount ? acceptedOffer.Value : listPrice;

                                lblTitle.Text = _title;
                                txtDescription.Text = desc;
                                lblCategory.Text = "Kategori: " + cat;
                                string ratingText = reviewCount > 0 ? $" ★ {sellerRating:N1}/5 ({reviewCount} değerlendirme)" : " (Henüz puanlanmadı)";
                                lblSeller.Text = "Satıcı Mağaza: " + _storeName + ratingText + "  [Mağazayı Gör ↗]";
                                lblStock.Text = _isHiddenByModeration ? "Stok: 0 (Yayından Kaldırıldı)" : $"Stok: {_stock} adet";
                                lblRareStatus.Text = _isRareApproved
                                    ? $"Sertifika: Nadir Eser Onaylı ({_certificateCode})"
                                    : "Sertifika: Standart Ürün";

                                btnViewCertificate.Visible = (_isRareApproved && !string.IsNullOrEmpty(_certificateCode));

                                SetupSaleModeUI();

                                if (_isHiddenByModeration)
                                {
                                    btnAddToCart.Enabled = false;
                                    btnSendOffer.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnPlaceBid.Enabled = false;
                                    txtBidAmount.Enabled = false;
                                    return;
                                }

                                if (_hasDiscount)
                                {
                                    lblPrice.Text = $"Size Özel Teklif Fiyatı: {_price:N2} ₺ (Liste: {listPrice:N2} ₺)";
                                    nudQuantity.Value = 1;
                                    nudQuantity.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnSendOffer.Enabled = false;
                                    btnSendOffer.Text = "Teklif Onaylandı";
                                }

                                if (IsOwnProduct)
                                {
                                    btnAddToCart.Enabled = false;
                                    btnAddToCart.Text = "Kendi İlanınız";
                                    btnSendOffer.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnPlaceBid.Enabled = false;
                                    btnPlaceBid.Text = "Kendi İlanınız";
                                    txtBidAmount.Enabled = false;
                                    btnFavorite.Enabled = false;
                                    btnAskSeller.Enabled = true;
                                    btnAskSeller.Text = "Mağaza Profilimi Gör";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Detay yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewCertificate_Click(object sender, EventArgs e)
        {
            if (!_isRareApproved || string.IsNullOrEmpty(_certificateCode)) return;

            using (var certForm = new CertificateForm(_title, _certificateCode, _originCountry, _estimatedValue, _storeName))
            {
                certForm.ShowDialog();
            }
        }

        private void LoadProductImage(string relativePath)
        {
            pbProductImage.Image = null;
            if (string.IsNullOrEmpty(relativePath)) return;

            string fullPath = Path.Combine(Application.StartupPath, relativePath);
            if (!File.Exists(fullPath)) return;

            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    pbProductImage.Image = Image.FromStream(ms);
                }
            }
            catch { }
        }

        private void SetupSaleModeUI()
        {
            bool isAuction = (_saleType == "auction");

            if (isAuction)
            {
                if (_currentBid <= 0) _currentBid = _price;

                decimal depositAmount = Math.Round(_startingPrice * 0.10m, 2);
                lblPrice.Text = $"Başlangıç: {_startingPrice:N2} ₺ (Katılım Teminatı %10: {depositAmount:N2} ₺)";
                UpdateAuctionLabels();

                nudQuantity.Visible = false;
                btnAddToCart.Visible = false;
                txtOfferPrice.Visible = false;
                btnSendOffer.Visible = false;

                lblAuctionInfo.Visible = true;
                lblRemainingTime.Visible = true;
                txtBidAmount.Visible = true;
                btnPlaceBid.Visible = true;

                // Takvim kontrolü: Müzayede başlangıç zamanı henüz gelmediyse
                if (_auctionStartTime.HasValue && _auctionStartTime.Value > DateTime.Now)
                {
                    btnPlaceBid.Enabled = false;
                    btnPlaceBid.Text = "Takvimde (Başlamadı)";
                    txtBidAmount.Enabled = false;
                    timerAuction.Start();
                    return;
                }

                if (_auctionEndTime.HasValue && (_auctionEndTime.Value - DateTime.Now).TotalSeconds <= 0)
                {
                    FinishAuction();
                }
                else
                {
                    btnPlaceBid.Enabled = !IsOwnProduct;
                    btnPlaceBid.Text = IsOwnProduct ? "Kendi İlanınız" : "Pey Ver";
                    txtBidAmount.Enabled = !IsOwnProduct;
                    timerAuction.Start();
                }
            }
            else
            {
                lblPrice.Text = $"Fiyat: {_price:N2} ₺";

                lblAuctionInfo.Visible = false;
                lblRemainingTime.Visible = false;
                txtBidAmount.Visible = false;
                btnPlaceBid.Visible = false;
                timerAuction.Stop();

                nudQuantity.Visible = true;
                btnAddToCart.Visible = true;
                txtOfferPrice.Visible = true;
                btnSendOffer.Visible = true;

                nudQuantity.Enabled = true;
                nudQuantity.Maximum = _stock > 0 ? _stock : 1;
                btnAddToCart.Text = "Sepete Ekle";
                btnAddToCart.Enabled = _stock > 0;
                btnSendOffer.Enabled = _stock > 0;
            }
        }

        private string FormatRemaining(DateTime? deadline)
        {
            if (!deadline.HasValue) return "";
            TimeSpan rem = deadline.Value - DateTime.Now;
            if (rem.TotalSeconds <= 0) return "Süre Doldu";
            return $"{(int)rem.TotalHours}s {rem.Minutes:D2}dk";
        }

        private void FinishAuction()
        {
            timerAuction.Stop();
            btnPlaceBid.Enabled = false;
            txtBidAmount.Enabled = false;

            if (_stock <= 0)
            {
                lblRemainingTime.Text = (_auctionStage == "UNSOLD" || _auctionStage == "RESERVE_NOT_MET")
                    ? "Müzayede Sona Erdi (Satışsız Kapandı)"
                    : "Müzayede Sona Erdi (Satıldı)";
                btnAddToCart.Visible = false;
                return;
            }

            if (_auctionStage == "AWAITING_RESERVE_DECISION" ||
                (_reservePrice.HasValue && _reservePrice.Value > 0 && _currentBid < _reservePrice.Value))
            {
                string rem = FormatRemaining(_reserveDecisionDeadline);
                lblRemainingTime.Text = string.IsNullOrEmpty(rem)
                    ? "Müzayede Sona Erdi (Satıcının 48 Saatlik Rezerv Kararı Bekleniyor)"
                    : $"Rezerv Altı — Satıcı Kararı Bekleniyor (Kalan: {rem})";
                btnAddToCart.Visible = false;
                return;
            }

            if (!IsGuest && _highestBidderId.HasValue && _highestBidderId.Value == CurrentUser.UserId &&
                (_auctionStage == "WINNER_PAYMENT" || _auctionStage == "SECOND_BIDDER_PAYMENT" || _auctionStage == "ACTIVE"))
            {
                string rem = FormatRemaining(_winnerPaymentDeadline);
                bool isSecondDevir = (_auctionStage == "SECOND_BIDDER_PAYMENT");

                lblRemainingTime.Text = isSecondDevir
                    ? $"2. Teklif Sahibi Devri! Kendi Teklifinizden Ödeme Süresi (Kalan: {rem})"
                    : $"Tebrikler! Müzayedeyi Kazandınız! Ödeme Süresi (Kalan: {rem})";

                _price = _currentBid;
                _hasDiscount = true;

                btnAddToCart.Text = isSecondDevir
                    ? $"Devralınan Ürünü Sepete Ekle ({_currentBid:N2} ₺)"
                    : $"Kazandığın Ürünü Sepete Ekle ({_currentBid:N2} ₺)";
                btnAddToCart.Visible = true;
                btnAddToCart.Enabled = true;
            }
            else if (_auctionStage == "SECOND_BIDDER_PAYMENT")
            {
                lblRemainingTime.Text = "Müzayede Sona Erdi (Satın Alma Hakkı 2. Teklif Sahibine Devredildi)";
                btnAddToCart.Visible = false;
            }
            else
            {
                lblRemainingTime.Text = "Kalan Süre: Müzayede Sona Erdi!";
                btnAddToCart.Visible = false;
            }
        }

        private void timerAuction_Tick(object sender, EventArgs e)
        {
            if (_auctionStartTime.HasValue && _auctionStartTime.Value > DateTime.Now)
            {
                TimeSpan baslamayaKalan = _auctionStartTime.Value - DateTime.Now;
                lblRemainingTime.Text = $"Takvimde — Başlangıca Kalan: {baslamayaKalan.Days}g {baslamayaKalan.Hours:D2}:{baslamayaKalan.Minutes:D2}:{baslamayaKalan.Seconds:D2} ({_auctionStartTime.Value:dd.MM.yyyy HH:mm})";
                return;
            }
            else if (!btnPlaceBid.Enabled && btnPlaceBid.Text == "Takvimde (Başlamadı)")
            {
                btnPlaceBid.Enabled = !IsOwnProduct;
                btnPlaceBid.Text = IsOwnProduct ? "Kendi İlanınız" : "Pey Ver";
                txtBidAmount.Enabled = !IsOwnProduct;
            }

            if (_auctionEndTime == null) return;

            TimeSpan kalan = _auctionEndTime.Value - DateTime.Now;
            if (kalan.TotalSeconds <= 0)
            {
                AuctionLifecycleService.ProcessAllAuctions();
                LoadProductDetail();
            }
            else
            {
                lblRemainingTime.Text = $"Kalan Süre: {kalan.Days}g {kalan.Hours:D2}:{kalan.Minutes:D2}:{kalan.Seconds:D2}";
            }
        }

        private string DetectSuspiciousBid(NpgsqlConnection conn, NpgsqlTransaction tr, decimal userMaxBid, decimal minIncrement)
        {
            var flags = new List<string>();

            // 1. Satıcı ile ilişkili hesap / aynı soyadı / aynı e-posta domaini kontrolü (Shill Bidding)
            using (var relCmd = new NpgsqlCommand(@"
                SELECT b.full_name, b.email, s.full_name, s.email
                FROM users b, users s
                WHERE b.user_id = @bidder AND s.user_id = @seller", conn, tr))
            {
                relCmd.Parameters.AddWithValue("@bidder", CurrentUser.UserId);
                relCmd.Parameters.AddWithValue("@seller", _sellerId);
                using (var r = relCmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        string bName = r.GetString(0).Trim();
                        string bMail = r.GetString(1).Trim().ToLowerInvariant();
                        string sName = r.GetString(2).Trim();
                        string sMail = r.GetString(3).Trim().ToLowerInvariant();

                        string bLast = bName.Split(' ').LastOrDefault() ?? "";
                        string sLast = sName.Split(' ').LastOrDefault() ?? "";
                        if (bLast.Length >= 3 && string.Equals(bLast, sLast, StringComparison.OrdinalIgnoreCase))
                            flags.Add("Satıcı ile aynı soyadı (İlişkili hesap şüphesi)");

                        string bDom = bMail.Contains("@") ? bMail.Split('@')[1] : "";
                        string sDom = sMail.Contains("@") ? sMail.Split('@')[1] : "";
                        if (!string.IsNullOrEmpty(bDom) && bDom == sDom &&
                            bDom != "gmail.com" && bDom != "hotmail.com" && bDom != "outlook.com" && bDom != "yahoo.com")
                        {
                            flags.Add($"Satıcı ile aynı kurumsal e-posta alanı (@{bDom})");
                        }
                    }
                }
            }

            // 2. Kendi lider teklifinin üzerine fiyat şişirme veya olağandışı sıçrama (>10x kademe)
            if (_highestBidderId.HasValue && _highestBidderId.Value == CurrentUser.UserId)
                flags.Add("Kendi mevcut lider teklifinin üzerine mükerrer artış");

            if (userMaxBid >= _currentBid + (minIncrement * 10m))
                flags.Add($"Tek seferde olağandışı yüksek sıçrama ({userMaxBid:N2} ₺)");

            // 3. Son 2 dakika içinde yoğun ardışık teklif fırtınası
            using (var freqCmd = new NpgsqlCommand(@"
                SELECT COUNT(1)
                FROM bids
                WHERE product_id = @pid
                  AND bidder_id = @uid
                  AND COALESCE(is_cancelled, FALSE) = FALSE
                  AND bid_time >= CURRENT_TIMESTAMP - INTERVAL '2 minutes'", conn, tr))
            {
                freqCmd.Parameters.AddWithValue("@pid", _productId);
                freqCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                long recentCount = Convert.ToInt64(freqCmd.ExecuteScalar());
                if (recentCount >= 3)
                    flags.Add("2 dakika içinde 4+ ardışık hızlı teklif fırtınası");
            }

            return flags.Count > 0 ? string.Join(" | ", flags) : null;
        }

        private void btnPlaceBid_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Müzayedeye pey vermek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsOwnProduct || _isHiddenByModeration) return;

            if (_auctionStartTime.HasValue && _auctionStartTime.Value > DateTime.Now)
            {
                MessageBox.Show($"Bu açık artırma takvime alınmıştır ve {_auctionStartTime.Value:dd.MM.yyyy HH:mm} tarihinde başlayacaktır.",
                    "Müzayede Henüz Başlamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_auctionEndTime.HasValue && _auctionEndTime.Value <= DateTime.Now)
            {
                AuctionLifecycleService.ProcessAllAuctions();
                LoadProductDetail();
                MessageBox.Show("Müzayede süresi dolduğu için yeni pey kabul edilmiyor.", "Süre Doldu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal minIncrement = GetMinBidIncrement(_currentBid);
            decimal minRequired = _currentBid + minIncrement;

            if (!TryParseAmount(txtBidAmount.Text, out decimal userMaxBid) || userMaxBid < minRequired)
            {
                MessageBox.Show(
                    $"Kademeli artış kuralına göre en az {minIncrement:N2} ₺ artış yapmalısınız.\nVerebileceğiniz minimum pey (veya oto-üst limit): {minRequired:N2} ₺",
                    "Yetersiz Pey Tutarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    var restrictions = GetBuyerRestrictions(conn);
                    if (restrictions.bidRestricted)
                    {
                        MessageBox.Show($"Müzayedelere teklif (pey) verme yetkiniz kısıtlanmıştır.\nGerekçe: {restrictions.reason}",
                            "Teklif Kısıtlaması", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    // Müzayededen men kontrolü
                    using (var banCmd = new NpgsqlCommand("SELECT reason FROM auction_bans WHERE product_id = @pid AND user_id = @uid", conn))
                    {
                        banCmd.Parameters.AddWithValue("@pid", _productId);
                        banCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        object banReason = banCmd.ExecuteScalar();
                        if (banReason != null)
                        {
                            MessageBox.Show($"Müzayede Admini tarafından bu açık artırmadan men edildiniz.\nGerekçe: {banReason}",
                                "Müzayededen Men Edildiniz", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                    }

                    bool hasDeposit = false;
                    using (var chkDep = new NpgsqlCommand("SELECT COUNT(1) FROM auction_deposits WHERE product_id = @pid AND user_id = @uid AND status = 'Blocked'", conn))
                    {
                        chkDep.Parameters.AddWithValue("@pid", _productId);
                        chkDep.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        hasDeposit = Convert.ToInt64(chkDep.ExecuteScalar()) > 0;
                    }

                    decimal depositAmount = Math.Round(_startingPrice * 0.10m, 2);
                    if (!hasDeposit)
                    {
                        var depConfirm = MessageBox.Show(
                            $"Müzayede katılım kuralı gereği başlangıç fiyatının %10'u ({depositAmount:N2} ₺) tutarında geçici teminat blokesi uygulanacaktır.\n" +
                            "Kazanamazsanız teminatınız otomatik iade edilir. Onaylıyor musunuz?",
                            "Katılım Teminatı Blokesi (%10)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (depConfirm != DialogResult.Yes) return;
                    }

                    bool extended = false;
                    bool maxExtensionReached = false;
                    DateTime newEndTime = _auctionEndTime ?? DateTime.Now;

                    if (_auctionEndTime.HasValue && (_auctionEndTime.Value - DateTime.Now).TotalMinutes <= 5)
                    {
                        DateTime baseEnd = _initialEndTime ?? _auctionEndTime.Value;
                        DateTime maxAllowedEnd = baseEnd.AddHours(2);

                        if (_auctionEndTime.Value < maxAllowedEnd)
                        {
                            newEndTime = _auctionEndTime.Value.AddMinutes(5);
                            if (newEndTime > maxAllowedEnd) newEndTime = maxAllowedEnd;
                            extended = true;
                        }
                        else
                        {
                            maxExtensionReached = true;
                        }
                    }

                    int newLeaderId;
                    decimal newVisibleBid;
                    decimal newLeaderMaxBid;
                    string resultExplanation;
                    int? previousLeaderId = _highestBidderId;

                    if (!_highestBidderId.HasValue)
                    {
                        newLeaderId = CurrentUser.UserId;
                        newVisibleBid = minRequired;
                        newLeaderMaxBid = userMaxBid;
                        resultExplanation = userMaxBid > minRequired
                            ? $"Peyiniz {newVisibleBid:N2} ₺ olarak işlendi! ({userMaxBid:N2} ₺ gizli üst limitiniz aktif edildi.)"
                            : $"Peyiniz {newVisibleBid:N2} ₺ olarak başarıyla kaydedildi!";
                    }
                    else if (_highestBidderId.Value == CurrentUser.UserId)
                    {
                        newLeaderId = CurrentUser.UserId;
                        newVisibleBid = _currentBid;
                        newLeaderMaxBid = Math.Max(_highestMaxBid, userMaxBid);
                        resultExplanation = $"Liderliğiniz devam ediyor. Otomatik teklif üst limitiniz {newLeaderMaxBid:N2} ₺ olarak güncellendi!";
                    }
                    else
                    {
                        if (userMaxBid > _highestMaxBid)
                        {
                            newLeaderId = CurrentUser.UserId;
                            decimal stepOverPrev = _highestMaxBid + GetMinBidIncrement(_highestMaxBid);
                            newVisibleBid = Math.Min(userMaxBid, Math.Max(minRequired, stepOverPrev));
                            newLeaderMaxBid = userMaxBid;
                            resultExplanation = $"Önceki liderin otomatik teklif limitini geçtiniz! Güncel lider teklifiniz: {newVisibleBid:N2} ₺";
                        }
                        else
                        {
                            newLeaderId = _highestBidderId.Value;
                            decimal autoReply = userMaxBid + GetMinBidIncrement(userMaxBid);
                            newVisibleBid = Math.Min(_highestMaxBid, autoReply);
                            newLeaderMaxBid = _highestMaxBid;
                            resultExplanation = $"Mevcut liderin gizli otomatik teklif limiti devreye girdi ve fiyatı {newVisibleBid:N2} ₺ seviyesine çıkardı!";
                        }
                    }

                    using (var trans = conn.BeginTransaction())
                    {
                        string suspiciousReason = DetectSuspiciousBid(conn, trans, userMaxBid, minIncrement);
                        bool isSuspicious = !string.IsNullOrEmpty(suspiciousReason);

                        if (!hasDeposit)
                        {
                            string insDep = "INSERT INTO auction_deposits (product_id, user_id, deposit_amount, status) VALUES (@pid, @uid, @dep, 'Blocked')";
                            using (var cmdDep = new NpgsqlCommand(insDep, conn, trans))
                            {
                                cmdDep.Parameters.AddWithValue("@pid", _productId);
                                cmdDep.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                                cmdDep.Parameters.AddWithValue("@dep", depositAmount);
                                cmdDep.ExecuteNonQuery();
                            }
                        }

                        string insertUserBid = @"
                            INSERT INTO bids (product_id, bidder_id, bid_amount, max_auto_bid, is_auto_bid, is_suspicious, suspicious_reason)
                            VALUES (@pid, @uid, @amount, @maxBid, FALSE, @susp, @sreason)";
                        using (var cmd1 = new NpgsqlCommand(insertUserBid, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@pid", _productId);
                            cmd1.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd1.Parameters.AddWithValue("@amount", Math.Min(userMaxBid, newVisibleBid));
                            cmd1.Parameters.AddWithValue("@maxBid", userMaxBid);
                            cmd1.Parameters.AddWithValue("@susp", isSuspicious);
                            cmd1.Parameters.AddWithValue("@sreason", (object)suspiciousReason ?? DBNull.Value);
                            cmd1.ExecuteNonQuery();
                        }

                        if (newLeaderId != CurrentUser.UserId)
                        {
                            string insertAutoBid = "INSERT INTO bids (product_id, bidder_id, bid_amount, max_auto_bid, is_auto_bid) VALUES (@pid, @leaderId, @amount, @maxBid, TRUE)";
                            using (var cmdAuto = new NpgsqlCommand(insertAutoBid, conn, trans))
                            {
                                cmdAuto.Parameters.AddWithValue("@pid", _productId);
                                cmdAuto.Parameters.AddWithValue("@leaderId", newLeaderId);
                                cmdAuto.Parameters.AddWithValue("@amount", newVisibleBid);
                                cmdAuto.Parameters.AddWithValue("@maxBid", newLeaderMaxBid);
                                cmdAuto.ExecuteNonQuery();
                            }
                        }

                        string updateProd = extended
                            ? "UPDATE products SET current_bid = @amount, highest_bidder_id = @uid, highest_max_bid = @maxBid, auction_end_time = @endTime WHERE product_id = @pid"
                            : "UPDATE products SET current_bid = @amount, highest_bidder_id = @uid, highest_max_bid = @maxBid WHERE product_id = @pid";

                        using (var cmd2 = new NpgsqlCommand(updateProd, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@amount", newVisibleBid);
                            cmd2.Parameters.AddWithValue("@uid", newLeaderId);
                            cmd2.Parameters.AddWithValue("@maxBid", newLeaderMaxBid);
                            cmd2.Parameters.AddWithValue("@pid", _productId);
                            if (extended) cmd2.Parameters.AddWithValue("@endTime", newEndTime);
                            cmd2.ExecuteNonQuery();
                        }

                        if (previousLeaderId.HasValue && previousLeaderId.Value != newLeaderId)
                        {
                            NotificationService.Send(conn, trans, previousLeaderId.Value, "Müzayede", "Teklifiniz Geçildi!",
                                $"'{_title}' müzayedesinde teklifiniz geçildi. Yeni güncel pey: {newVisibleBid:N2} ₺.", "ProductDetail", _productId);
                        }

                        if (isSuspicious)
                        {
                            using (var admCmd = new NpgsqlCommand("SELECT user_id FROM users WHERE role IN ('AuctionAdmin', 'SuperAdmin')", conn, trans))
                            using (var ar = admCmd.ExecuteReader())
                            {
                                var adminIds = new List<int>();
                                while (ar.Read()) adminIds.Add(ar.GetInt32(0));
                                ar.Close();

                                foreach (int aid in adminIds)
                                {
                                    NotificationService.Send(conn, trans, aid, "Müzayede Güvenliği", "Şüpheli / İlişkili Teklif Uyarısı!",
                                        $"'{_title}' (ID:{_productId}) müzayedesinde {CurrentUser.FullName} tarafından şüpheli teklif tespit edildi: {suspiciousReason}",
                                        "AdminPanel", _productId);
                                }
                            }
                        }

                        trans.Commit();
                    }

                    _currentBid = newVisibleBid;
                    _highestBidderId = newLeaderId;
                    _highestMaxBid = newLeaderMaxBid;
                    if (extended) _auctionEndTime = newEndTime;

                    UpdateAuctionLabels();
                    txtBidAmount.Clear();

                    if (extended)
                        resultExplanation += "\n(Son 5 dakika içinde teklif geldiği için müzayede süresi +5 dakika uzatıldı.)";
                    else if (maxExtensionReached)
                        resultExplanation += "\n(Maksimum 2 saatlik uzatma sınırına ulaşıldığı için süre uzatılmadı.)";

                    MessageBox.Show(resultExplanation, "Canlı Müzayede", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pey verilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSendOffer_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Pazarlık teklifi göndermek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsOwnProduct || _isHiddenByModeration) return;

            if (!TryParseAmount(txtOfferPrice.Text, out decimal teklifFiyati) || teklifFiyati <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir teklif fiyatı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (teklifFiyati >= _price)
            {
                MessageBox.Show("Pazarlık teklifiniz ürünün liste fiyatından düşük olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    var restrictions = GetBuyerRestrictions(conn);
                    if (restrictions.buyRestricted)
                    {
                        MessageBox.Show($"Satın alma / teklif yetkiniz kısıtlanmıştır.\nGerekçe: {restrictions.reason}",
                            "Satın Alma Kısıtlaması", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    string query = "INSERT INTO offers (product_id, buyer_id, offered_price, status) VALUES (@pid, @uid, @price, 'pending')";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", _productId);
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@price", teklifFiyati);
                        cmd.ExecuteNonQuery();
                    }
                }

                NotificationService.Send(_sellerId, "Teklif", "Yeni Pazarlık Teklifi",
                    $"{CurrentUser.FullName}, '{_title}' ürününüz için {teklifFiyati:N2} ₺ teklif gönderdi.", "SellerDashboard", _productId);

                txtOfferPrice.Clear();
                MessageBox.Show("Pazarlık teklifiniz satıcıya iletildi! Satıcı onayladığında panelinizden görebilirsiniz.", "Teklif Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teklif gönderilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Ürünü sepete eklemek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsOwnProduct || _isHiddenByModeration) return;

            if (_saleType == "auction")
            {
                AuctionLifecycleService.ProcessAllAuctions();
                LoadProductDetail();
                if (_stock <= 0 || _highestBidderId != CurrentUser.UserId ||
                    (_auctionStage != "WINNER_PAYMENT" && _auctionStage != "SECOND_BIDDER_PAYMENT"))
                {
                    MessageBox.Show("Bu müzayede için ödeme süreniz dolmuş veya satın alma hakkınız bulunmuyor.", "Ödeme Yetkisi Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int qty = _hasDiscount ? 1 : (int)nudQuantity.Value;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    var restrictions = GetBuyerRestrictions(conn);
                    if (restrictions.buyRestricted)
                    {
                        MessageBox.Show($"Hemen Al / satın alma yetkiniz kısıtlanmıştır.\nGerekçe: {restrictions.reason}",
                            "Satın Alma Kısıtlaması", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    if (_stock == 1)
                    {
                        bool hasOfferReserve = false;
                        using (var resCmd = new NpgsqlCommand(@"
                            SELECT EXISTS(
                                SELECT 1 FROM offers
                                WHERE product_id = @pid AND buyer_id = @uid
                                  AND status = 'accepted' AND reserved_until > CURRENT_TIMESTAMP
                            )", conn))
                        {
                            resCmd.Parameters.AddWithValue("@pid", _productId);
                            resCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            hasOfferReserve = Convert.ToBoolean(resCmd.ExecuteScalar());
                        }

                        if (!hasOfferReserve && _saleType != "auction")
                        {
                            using (var cdCmd = new NpgsqlCommand(@"
                                SELECT cooldown_until FROM product_lock_cooldowns
                                WHERE user_id = @uid AND product_id = @pid AND cooldown_until > CURRENT_TIMESTAMP
                                ORDER BY cooldown_until DESC LIMIT 1", conn))
                            {
                                cdCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                                cdCmd.Parameters.AddWithValue("@pid", _productId);
                                var cdObj = cdCmd.ExecuteScalar();
                                if (cdObj != null && cdObj != DBNull.Value)
                                {
                                    DateTime until = Convert.ToDateTime(cdObj);
                                    MessageBox.Show($"Önceki ödeme kilidiniz dolduğu için bu tekil ürünü {until:HH:mm} saatine kadar tekrar kilitleyemezsiniz.",
                                        "Bekleme Süresi Aktif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }

                        string lockSql = @"
                            UPDATE products
                            SET locked_by = @uid,
                                lock_expires_at = CURRENT_TIMESTAMP + INTERVAL '15 minutes'
                            WHERE product_id = @pid
                              AND stock = 1
                              AND COALESCE(is_hidden_by_moderation, FALSE) = FALSE
                              AND (locked_by IS NULL OR locked_by = @uid OR lock_expires_at <= CURRENT_TIMESTAMP)";

                        using (var cmd = new NpgsqlCommand(lockSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd.Parameters.AddWithValue("@pid", _productId);
                            int locked = cmd.ExecuteNonQuery();

                            if (locked == 0)
                            {
                                MessageBox.Show(
                                    "Bu tekil ürün şu anda başka bir alıcının sepetinde 15 dakikalık ödeme kilidi altındadır.\nÖdeme tamamlanmazsa süre sonunda tekrar erişilebilir olacaktır.",
                                    "Ödeme Kilidi Aktif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme kilidi kontrolünde hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CartManager.AddItem(new CartItem
            {
                ProductId = _productId,
                Title = _title,
                Price = _price,
                Quantity = qty,
                MaxStock = _hasDiscount ? 1 : _stock
            });

            string lockNotice = _stock == 1 ? "\n(Tekil eser olduğu için ürün 15 dakika boyunca sizin adınıza kilitlendi.)" : "";
            MessageBox.Show($"{_title} ({qty} adet) sepete eklendi!{lockNotice}", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}