using System;
using System.Drawing;
using System.IO;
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
        private int _stock;
        private bool _hasDiscount = false;

        // Müzayede değişkenleri
        private string _saleType = "direct";
        private decimal _currentBid = 0;
        private int? _highestBidderId = null;
        private DateTime? _auctionEndTime = null;
        private DateTime? _initialEndTime = null;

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
            btnViewCertificate.Click += btnViewCertificate_Click;
        }

        public ProductDetailForm(int productId) : this()
        {
            _productId = productId;
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            LoadProductDetail();
        }

        // RAPOR EK TABLO: Kademeli asgari pey artışı hesabı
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
            lblAuctionInfo.Text = $"Güncel Teklif: {_currentBid:N2} ₺  |  En Az Yeni Pey: {minNextBid:N2} ₺";
        }

        private void LoadProductDetail()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string query = @"
                        SELECT p.title, p.description, p.category, p.price, p.stock, p.rare_approved, u.store_name,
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
                               p.initial_end_time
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

                                LoadProductImage(imagePath);

                                _hasDiscount = (_saleType != "auction" && acceptedOffer.HasValue);
                                _price = _hasDiscount ? acceptedOffer.Value : listPrice;

                                lblTitle.Text = _title;
                                txtDescription.Text = desc;
                                lblCategory.Text = "Kategori: " + cat;
                                lblSeller.Text = "Satıcı Mağaza: " + _storeName;
                                lblStock.Text = $"Stok: {_stock} adet";
                                lblRareStatus.Text = _isRareApproved
                                    ? $"Sertifika: Nadir Eser Onaylı ({_certificateCode})"
                                    : "Sertifika: Standart Ürün";

                                btnViewCertificate.Visible = (_isRareApproved && !string.IsNullOrEmpty(_certificateCode));

                                SetupSaleModeUI();

                                if (_hasDiscount)
                                {
                                    lblPrice.Text = $"Size Özel Teklif Fiyatı: {_price:N2} ₺ (Liste: {listPrice:N2} ₺)";
                                    nudQuantity.Value = 1;
                                    nudQuantity.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnSendOffer.Enabled = false;
                                    btnSendOffer.Text = "Teklif Onaylandı";
                                }

                                // RAPOR MADDE 10 & 24: Satıcı kendi ürününe teklif veremez, satın alamaz
                                if (IsOwnProduct)
                                {
                                    btnAddToCart.Enabled = false;
                                    btnAddToCart.Text = "Kendi İlanınız";
                                    btnSendOffer.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnPlaceBid.Enabled = false;
                                    btnPlaceBid.Text = "Kendi İlanınız";
                                    txtBidAmount.Enabled = false;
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

                lblPrice.Text = $"Başlangıç Fiyatı: {_price:N2} ₺";
                UpdateAuctionLabels();

                nudQuantity.Visible = false;
                btnAddToCart.Visible = false;
                txtOfferPrice.Visible = false;
                btnSendOffer.Visible = false;

                lblAuctionInfo.Visible = true;
                lblRemainingTime.Visible = true;
                txtBidAmount.Visible = true;
                btnPlaceBid.Visible = true;

                if (_auctionEndTime.HasValue && (_auctionEndTime.Value - DateTime.Now).TotalSeconds <= 0)
                {
                    FinishAuction();
                }
                else
                {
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

        private void FinishAuction()
        {
            timerAuction.Stop();
            btnPlaceBid.Enabled = false;
            txtBidAmount.Enabled = false;

            if (_stock <= 0)
            {
                lblRemainingTime.Text = "Müzayede Sona Erdi (Satıldı)";
                btnAddToCart.Visible = false;
                return;
            }

            if (!IsGuest && _highestBidderId.HasValue && _highestBidderId.Value == CurrentUser.UserId)
            {
                lblRemainingTime.Text = "Tebrikler! Müzayedeyi Kazandınız!";
                _price = _currentBid;
                _hasDiscount = true;

                btnAddToCart.Text = "Kazandığın Ürünü Sepete Ekle";
                btnAddToCart.Visible = true;
                btnAddToCart.Enabled = true;
            }
            else
            {
                lblRemainingTime.Text = "Kalan Süre: Müzayede Sona Erdi!";
                btnAddToCart.Visible = false;
            }
        }

        private void timerAuction_Tick(object sender, EventArgs e)
        {
            if (_auctionEndTime == null) return;

            TimeSpan kalan = _auctionEndTime.Value - DateTime.Now;
            if (kalan.TotalSeconds <= 0)
            {
                FinishAuction();
            }
            else
            {
                lblRemainingTime.Text = $"Kalan Süre: {kalan.Days}g {kalan.Hours:D2}:{kalan.Minutes:D2}:{kalan.Seconds:D2}";
            }
        }

        // MÜZAYEDEYE PEY SÜRME (Kademeli Artış + Son 5 Dakika Uzatma / Maks 2 Saat)
        private void btnPlaceBid_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Müzayedeye pey vermek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsOwnProduct) return;

            decimal minIncrement = GetMinBidIncrement(_currentBid);
            decimal minRequired = _currentBid + minIncrement;

            if (!decimal.TryParse(txtBidAmount.Text.Trim(), out decimal yeniPey) || yeniPey < minRequired)
            {
                MessageBox.Show(
                    $"Kademeli artış kuralına göre en az {minIncrement:N2} ₺ artış yapmalısınız.\nVerebileceğiniz minimum pey: {minRequired:N2} ₺",
                    "Yetersiz Pey Tutarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // RAPOR MADDE 24: Son 5 dakika içinde geçerli pey gelirse müzayede +5 dakika uzar (toplam en çok 2 saat)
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

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    using (var trans = conn.BeginTransaction())
                    {
                        string insertBid = "INSERT INTO bids (product_id, bidder_id, bid_amount) VALUES (@pid, @uid, @amount)";
                        using (var cmd1 = new NpgsqlCommand(insertBid, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@pid", _productId);
                            cmd1.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd1.Parameters.AddWithValue("@amount", yeniPey);
                            cmd1.ExecuteNonQuery();
                        }

                        string updateProd = extended
                            ? "UPDATE products SET current_bid = @amount, highest_bidder_id = @uid, auction_end_time = @endTime WHERE product_id = @pid"
                            : "UPDATE products SET current_bid = @amount, highest_bidder_id = @uid WHERE product_id = @pid";

                        using (var cmd2 = new NpgsqlCommand(updateProd, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@amount", yeniPey);
                            cmd2.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd2.Parameters.AddWithValue("@pid", _productId);
                            if (extended) cmd2.Parameters.AddWithValue("@endTime", newEndTime);
                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                }

                _currentBid = yeniPey;
                _highestBidderId = CurrentUser.UserId;
                if (extended) _auctionEndTime = newEndTime;

                UpdateAuctionLabels();
                txtBidAmount.Clear();

                string infoMsg = extended
                    ? "Peyiniz kaydedildi! Son 5 dakika içinde teklif geldiği için müzayede süresi +5 dakika uzatıldı."
                    : (maxExtensionReached
                        ? "Peyiniz kaydedildi! (Maksimum 2 saatlik uzatma sınırına ulaşıldığı için süre uzatılmadı.)"
                        : "Peyiniz başarıyla kaydedildi!");
                MessageBox.Show(infoMsg, "Canlı Müzayede", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pey verilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PAZARLIK TEKLİFİ GÖNDERME
        private void btnSendOffer_Click(object sender, EventArgs e)
        {
            if (IsGuest)
            {
                MessageBox.Show("Pazarlık teklifi göndermek için giriş yapmalısınız.", "Ziyaretçi Modu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (IsOwnProduct) return;

            if (!decimal.TryParse(txtOfferPrice.Text.Trim(), out decimal teklifFiyati) || teklifFiyati <= 0)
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
                    string query = "INSERT INTO offers (product_id, buyer_id, offered_price, status) VALUES (@pid, @uid, @price, 'pending')";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@pid", _productId);
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@price", teklifFiyati);
                        cmd.ExecuteNonQuery();
                    }
                }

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
            if (IsOwnProduct) return;

            int qty = _hasDiscount ? 1 : (int)nudQuantity.Value;

            CartManager.AddItem(new CartItem
            {
                ProductId = _productId,
                Title = _title,
                Price = _price,
                Quantity = qty,
                MaxStock = _hasDiscount ? 1 : _stock
            });

            MessageBox.Show($"{_title} ({qty} adet) sepete eklendi!", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}