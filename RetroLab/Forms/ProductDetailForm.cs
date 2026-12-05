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
                        SELECT p.title, p.description, p.category, p.price, p.stock, p.rare_approved, u.store_name
                        FROM products p
                        JOIN users u ON p.seller_id = u.user_id
                        WHERE p.product_id = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _productId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _title = reader.GetString(0);
                                string desc = reader.IsDBNull(1) ? "Açıklama yok." : reader.GetString(1);
                                string cat = reader.GetString(2);
                                _price = reader.GetDecimal(3);
                                _stock = reader.GetInt32(4);
                                bool isRare = reader.GetBoolean(5);
                                string store = reader.GetString(6);

                                lblTitle.Text = _title;
                                txtDescription.Text = desc;
                                lblCategory.Text = "Kategori: " + cat;
                                lblSeller.Text = "Satıcı Mağaza: " + store;
                                lblPrice.Text = $"Fiyat: {_price:N2} ₺";
                                lblStock.Text = $"Stok: {_stock} adet";
                                lblRareStatus.Text = isRare ? "Sertifika: Nadir Eser Onaylı" : "Sertifika: Standart Ürün";

                                nudQuantity.Maximum = _stock > 0 ? _stock : 1;
                                btnAddToCart.Enabled = _stock > 0;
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

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            int qty = (int)nudQuantity.Value;

            CartManager.AddItem(new CartItem
            {
                ProductId = _productId,
                Title = _title,
                Price = _price,
                Quantity = qty,
                MaxStock = _stock
            });

            MessageBox.Show($"{_title} ({qty} adet) sepete eklendi!", "Sepet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}