using System;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class ProductDetailForm : Form
    {
        private int _productId;
        private string _title;
        private decimal _price;
        private int _stock;
        private bool _hasDiscount = false;

        // Müzayede değişkenleri
        private string _saleType = "direct";
        private decimal _currentBid = 0;
        private DateTime? _auctionEndTime = null;

        public ProductDetailForm()
        {
            InitializeComponent();
        }

        public ProductDetailForm(int productId)
        {
            InitializeComponent();
            _productId = productId;
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            LoadProductDetail();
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
                       (SELECT offered_price FROM offers 
                        WHERE product_id = p.product_id 
                          AND buyer_id = @uid 
                          AND status = 'accepted' 
                        ORDER BY offer_id DESC LIMIT 1) AS accepted_offer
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
                                bool isRare = reader.GetBoolean(5);
                                string store = reader.GetString(6);
                                _saleType = reader.GetString(7);
                                _currentBid = reader.GetDecimal(8);
                                _auctionEndTime = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9);
                                decimal? acceptedOffer = reader.IsDBNull(10) ? (decimal?)null : reader.GetDecimal(10);

                                // Onaylanmış pazarlık teklifi varsa aktif fiyatı o yap
                                _hasDiscount = (_saleType != "auction" && acceptedOffer.HasValue);
                                _price = _hasDiscount ? acceptedOffer.Value : listPrice;

                                lblTitle.Text = _title;
                                txtDescription.Text = desc;
                                lblCategory.Text = "Kategori: " + cat;
                                lblSeller.Text = "Satıcı Mağaza: " + store;
                                lblStock.Text = $"Stok: {_stock} adet";
                                lblRareStatus.Text = isRare ? "Sertifika: Nadir Eser Onaylı" : "Sertifika: Standart Ürün";

                                SetupSaleModeUI();

                                // Onaylı teklif varsa fiyat etiketini vurgula, adedi 1'e kilitle ve tekrar teklif vermeyi kapat
                                if (_hasDiscount)
                                {
                                    lblPrice.Text = $"Size Özel Teklif Fiyatı: {_price:N2} ₺ (Liste: {listPrice:N2} ₺)";
                                    nudQuantity.Value = 1;
                                    nudQuantity.Enabled = false;
                                    txtOfferPrice.Enabled = false;
                                    btnSendOffer.Enabled = false;
                                    btnSendOffer.Text = "Teklif Onaylandı";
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

        private void SetupSaleModeUI()
        {
            bool isAuction = (_saleType == "auction");

            if (isAuction)
            {
                if (_currentBid <= 0) _currentBid = _price;

                lblPrice.Text = $"Başlangıç Fiyatı: {_price:N2} ₺";
                lblAuctionInfo.Text = $"Güncel Teklif: {_currentBid:N2} ₺";

                // Sepete Ekle ve Pazarlık gizlenir
                nudQuantity.Visible = false;
                btnAddToCart.Visible = false;
                txtOfferPrice.Visible = false;
                btnSendOffer.Visible = false;

                // Müzayede kontrolleri açılır
                lblAuctionInfo.Visible = true;
                lblRemainingTime.Visible = true;
                txtBidAmount.Visible = true;
                btnPlaceBid.Visible = true;

                timerAuction.Start();
            }
            else
            {
                lblPrice.Text = $"Fiyat: {_price:N2} ₺";

                // Müzayede gizlenir
                lblAuctionInfo.Visible = false;
                lblRemainingTime.Visible = false;
                txtBidAmount.Visible = false;
                btnPlaceBid.Visible = false;
                timerAuction.Stop();

                // Sepete Ekle ve Pazarlık açılır
                nudQuantity.Visible = true;
                btnAddToCart.Visible = true;
                txtOfferPrice.Visible = true;
                btnSendOffer.Visible = true;

                nudQuantity.Enabled = true;
                nudQuantity.Maximum = _stock > 0 ? _stock : 1;
                btnAddToCart.Enabled = _stock > 0;
                btnSendOffer.Enabled = _stock > 0;
            }
        }

        // CANLI GERİ SAYIM
        private void timerAuction_Tick(object sender, EventArgs e)
        {
            if (_auctionEndTime == null) return;

            TimeSpan kalan = _auctionEndTime.Value - DateTime.Now;
            if (kalan.TotalSeconds <= 0)
            {
                timerAuction.Stop();
                lblRemainingTime.Text = "Kalan Süre: Müzayede Sona Erdi!";
                btnPlaceBid.Enabled = false;
                txtBidAmount.Enabled = false;
            }
            else
            {
                lblRemainingTime.Text = $"Kalan Süre: {kalan.Days}g {kalan.Hours:D2}:{kalan.Minutes:D2}:{kalan.Seconds:D2}";
            }
        }

        // MÜZAYEDEYE PEY SÜRME
        private void btnPlaceBid_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtBidAmount.Text.Trim(), out decimal yeniPey) || yeniPey <= _currentBid)
            {
                MessageBox.Show($"Pey tutarınız mevcut güncel tekliften ({_currentBid:N2} ₺) yüksek olmalıdır!", "Geçersiz Teklif", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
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

                        string updateProd = "UPDATE products SET current_bid = @amount, highest_bidder_id = @uid WHERE product_id = @pid";
                        using (var cmd2 = new NpgsqlCommand(updateProd, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue("@amount", yeniPey);
                            cmd2.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                            cmd2.Parameters.AddWithValue("@pid", _productId);
                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                }

                _currentBid = yeniPey;
                lblAuctionInfo.Text = $"Güncel Teklif: {_currentBid:N2} ₺";
                txtBidAmount.Clear();
                MessageBox.Show("Peyiniz başarıyla kaydedildi!", "Canlı Müzayede", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pey verilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PAZARLIK TEKLİFİ GÖNDERME
        private void btnSendOffer_Click(object sender, EventArgs e)
        {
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