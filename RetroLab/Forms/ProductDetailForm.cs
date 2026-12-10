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
        private decimal _startingPrice;
        private int _stock;
        private bool _hasDiscount = false;

        // Müzayede değişkenleri
        private string _saleType = "direct";
        private decimal _currentBid = 0;
        private decimal _highestMaxBid = 0;
        private decimal? _reservePrice = null;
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
                               p.initial_end_time,
                               p.reserve_price,
                               COALESCE(p.highest_max_bid, 0) AS highest_max_bid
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

                                if (_highestMaxBid <= 0) _highestMaxBid = _currentBid;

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

            // RAPOR MADDE 25: Gizli rezerv fiyat kontrolü
            if (_reservePrice.HasValue && _reservePrice.Value > 0 && _currentBid < _reservePrice.Value)
            {
                lblRemainingTime.Text = "Müzayede Sona Erdi (Gizli Rezerv Fiyata Ulaşılamadı)";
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

        // MÜZAYEDEYE PEY SÜRME (%10 Teminat Blokesi + Gizli Otomatik Teklif Motoru + Son 5 Dk Uzatma)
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

            if (!decimal.TryParse(txtBidAmount.Text.Trim(), out decimal userMaxBid) || userMaxBid < minRequired)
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
                    // 1. RAPOR MADDE 23: İlk kez katılıyorsa %10 Katılım Teminatı Blokesi onayı al
                    bool hasDeposit = false;
                    using (var chkDep = new NpgsqlCommand("SELECT COUNT(1) FROM auction_deposits WHERE product_id = @pid AND user_id = @uid", conn))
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

                    // 2. RAPOR MADDE 24: Son 5 dakika içinde geçerli pey gelirse müzayede +5 dakika uzar (toplam en çok 2 saat)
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

                    // 3. RAPOR MADDE 23 & 24: Gizli Üst Limitli Otomatik Teklif (Proxy Bidding) Hesabı
                    int newLeaderId;
                    decimal newVisibleBid;
                    decimal newLeaderMaxBid;
                    string resultExplanation;

                    if (!_highestBidderId.HasValue)
                    {
                        // İlk teklif: Görünen pey minimum artış kadar olur, fazlası gizli üst limit olarak saklanır
                        newLeaderId = CurrentUser.UserId;
                        newVisibleBid = minRequired;
                        newLeaderMaxBid = userMaxBid;
                        resultExplanation = userMaxBid > minRequired
                            ? $"Peyiniz {newVisibleBid:N2} ₺ olarak işlendi! ({userMaxBid:N2} ₺ gizli üst limitiniz aktif edildi.)"
                            : $"Peyiniz {newVisibleBid:N2} ₺ olarak başarıyla kaydedildi!";
                    }
                    else if (_highestBidderId.Value == CurrentUser.UserId)
                    {
                        // Mevcut lider kendi gizli üst limitini güncelliyor
                        newLeaderId = CurrentUser.UserId;
                        newVisibleBid = _currentBid;
                        newLeaderMaxBid = Math.Max(_highestMaxBid, userMaxBid);
                        resultExplanation = $"Liderliğiniz devam ediyor. Otomatik teklif üst limitiniz {newLeaderMaxBid:N2} ₺ olarak güncellendi!";
                    }
                    else
                    {
                        // Farklı bir kullanıcı teklif veriyor -> mevcut liderin gizli üst limiti ile karşılaştır
                        if (userMaxBid > _highestMaxBid)
                        {
                            // Yeni teklif sahibi mevcut liderin gizli limitini geçti
                            newLeaderId = CurrentUser.UserId;
                            decimal stepOverPrev = _highestMaxBid + GetMinBidIncrement(_highestMaxBid);
                            newVisibleBid = Math.Min(userMaxBid, Math.Max(minRequired, stepOverPrev));
                            newLeaderMaxBid = userMaxBid;
                            resultExplanation = $"Önceki liderin otomatik teklif limitini geçtiniz! Güncel lider teklifiniz: {newVisibleBid:N2} ₺";
                        }
                        else
                        {
                            // Mevcut liderin gizli otomatik teklifi yeni teklifi karşıladı!
                            newLeaderId = _highestBidderId.Value;
                            decimal autoReply = userMaxBid + GetMinBidIncrement(userMaxBid);
                            newVisibleBid = Math.Min(_highestMaxBid, autoReply);
                            newLeaderMaxBid = _highestMaxBid;
                            resultExplanation = $"Mevcut liderin gizli otomatik teklif limiti devreye girdi ve fiyatı {newVisibleBid:N2} ₺ seviyesine çıkardı!";
                        }
                    }

                    using (var trans = conn.BeginTransaction())
                    {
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

                        // Kullanıcının verdiği pey kaydı
                        string insertUserBid = "INSERT INTO bids (product_id, bidder_id, bid_amount, max_auto_bid, is_auto_bid) VALUES (@pid, @uid, @amount, @maxBid, FALSE)";
                        using (var cmd1 = new NpgsqlCommand(insertUserBid, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue("@pid", _productId);
                            cmd1.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd1.Parameters.AddWithValue("@amount", Math.Min(userMaxBid, newVisibleBid));
                            cmd1.Parameters.AddWithValue("@maxBid", userMaxBid);
                            cmd1.ExecuteNonQuery();
                        }

                        // Eğer önceki liderin otomatik teklifi karşı pey ürettiyse onu da geçmişe yaz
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

            // RAPOR MADDE 12: Tekil ürünlerde (stok == 1) 15 dakikalık ödeme kilidi kontrolü ve ataması
            if (_stock == 1)
            {
                try
                {
                    using (var conn = DbHelper.GetConnection())
                    {
                        string lockSql = @"
                            UPDATE products
                            SET locked_by = @uid,
                                lock_expires_at = CURRENT_TIMESTAMP + INTERVAL '15 minutes'
                            WHERE product_id = @pid
                              AND stock = 1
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
                catch (Exception ex)
                {
                    MessageBox.Show("Ödeme kilidi kontrolünde hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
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