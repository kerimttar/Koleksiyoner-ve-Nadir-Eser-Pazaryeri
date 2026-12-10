using System;
using System.Linq;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class CartForm : Form
    {
        public CartForm()
        {
            InitializeComponent();
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            RefreshCart();
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = CartManager.Items.Select(x => new
            {
                UrunID = x.ProductId,
                UrunAdi = x.Title,
                BirimFiyat = x.Price,
                Adet = x.Quantity,
                AraToplam = x.Total
            }).ToList();

            decimal grandTotal = CartManager.Items.Sum(x => x.Total);
            lblTotal.Text = $"Toplam Tutar: {grandTotal:N2} ₺";
            btnCheckout.Enabled = CartManager.Items.Count > 0;
        }

        private void ReleaseProductLock(int productId)
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(
                    "UPDATE products SET locked_by = NULL, lock_expires_at = NULL WHERE product_id = @pid AND locked_by = @uid", conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;

            int prodId = Convert.ToInt32(dgvCart.SelectedRows[0].Cells["UrunID"].Value);
            var item = CartManager.Items.FirstOrDefault(x => x.ProductId == prodId);
            if (item != null)
            {
                ReleaseProductLock(prodId);
                CartManager.Items.Remove(item);
                RefreshCart();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            foreach (var item in CartManager.Items)
            {
                ReleaseProductLock(item.ProductId);
            }
            CartManager.Clear();
            RefreshCart();
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (CartManager.Items.Count == 0) return;

            decimal totalAmount = CartManager.Items.Sum(x => x.Total);

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string orderSql = @"
                            INSERT INTO orders (buyer_id, total_amount, status, ship_deadline) 
                            VALUES (@buyer, @total, 'Escrow (Güvende)', CURRENT_TIMESTAMP + INTERVAL '3 days') 
                            RETURNING order_id";
                        int orderId;
                        using (var cmdOrder = new NpgsqlCommand(orderSql, conn, trans))
                        {
                            cmdOrder.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                            cmdOrder.Parameters.AddWithValue("@total", totalAmount);
                            orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                        }

                        foreach (var item in CartManager.Items)
                        {
                            string itemSql = "INSERT INTO order_items (order_id, product_id, quantity, unit_price) VALUES (@oid, @pid, @qty, @price)";
                            using (var cmdItem = new NpgsqlCommand(itemSql, conn, trans))
                            {
                                cmdItem.Parameters.AddWithValue("@oid", orderId);
                                cmdItem.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdItem.Parameters.AddWithValue("@qty", item.Quantity);
                                cmdItem.Parameters.AddWithValue("@price", item.Price);
                                cmdItem.ExecuteNonQuery();
                            }

                            string stockSql = @"
                                UPDATE products 
                                SET stock = stock - @qty,
                                    locked_by = NULL,
                                    lock_expires_at = NULL
                                WHERE product_id = @pid 
                                  AND stock >= @qty
                                  AND (locked_by IS NULL OR locked_by = @buyer OR lock_expires_at <= CURRENT_TIMESTAMP)";
                            using (var cmdStock = new NpgsqlCommand(stockSql, conn, trans))
                            {
                                cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                                cmdStock.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdStock.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                int affected = cmdStock.ExecuteNonQuery();
                                if (affected == 0)
                                    throw new Exception($"'{item.Title}' ürünü için stok kalmadı veya ödeme kilidi süresi doldu!");
                            }

                            // Müzayede ürünü ise kazananın teminatını 'Applied', diğer katılımcıların teminatını 'Released' yap
                            string depSql = @"
                                UPDATE auction_deposits
                                SET status = CASE WHEN user_id = @buyer THEN 'Applied' ELSE 'Released' END
                                WHERE product_id = @pid AND status = 'Blocked'";
                            using (var cmdDep = new NpgsqlCommand(depSql, conn, trans))
                            {
                                cmdDep.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                cmdDep.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdDep.ExecuteNonQuery();
                            }

                            string offerSql = "UPDATE offers SET status = 'used' WHERE product_id = @pid AND buyer_id = @buyer AND status = 'accepted'";
                            using (var cmdOffer = new NpgsqlCommand(offerSql, conn, trans))
                            {
                                cmdOffer.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdOffer.Parameters.AddWithValue("@buyer", CurrentUser.UserId);
                                cmdOffer.ExecuteNonQuery();
                            }

                            string cancelOthersSql = @"
                                UPDATE offers SET status = 'rejected' 
                                WHERE product_id = @pid 
                                  AND status = 'pending' 
                                  AND (SELECT stock FROM products WHERE product_id = @pid) <= 0";
                            using (var cmdCancelOthers = new NpgsqlCommand(cancelOthersSql, conn, trans))
                            {
                                cmdCancelOthers.Parameters.AddWithValue("@pid", item.ProductId);
                                cmdCancelOthers.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        CartManager.Clear();
                        MessageBox.Show(
                            $"Ödemeniz Escrow (Güvende) havuzuna alındı! (Sipariş No: #{orderId})\nSatıcının 3 iş günü içinde kargo takip numarası girmesi beklenmektedir.",
                            "Sipariş Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}