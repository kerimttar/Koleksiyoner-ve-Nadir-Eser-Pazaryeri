using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class SellerFinanceForm : Form
    {
        private decimal _netWithdrawableBalance = 0m;
        private bool _isSuspendedOrRevoked = false;
        private bool _ibanApproved = false;
        private string _ibanText = "";

        public SellerFinanceForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            this.Load += SellerFinanceForm_Load;
            btnRequestPayout.Click += btnRequestPayout_Click;
            btnRefresh.Click += btnRefresh_Click;
        }

        private void SellerFinanceForm_Load(object sender, EventArgs e)
        {
            SyncSuspendedPayoutFreeze();
            LoadFinancialSummaryAndLedgers();
        }

        // Askıya alınan / yetkisi geri alınan mağazaların bekleyen IBAN ödemelerini otomatik dondurur
        private void SyncSuspendedPayoutFreeze()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    UPDATE seller_payouts sp
                    SET status = 'FROZEN_SUSPENDED',
                        note = COALESCE(sp.note || ' | ', '') || 'Mağaza askıya alındığı için IBAN ödemesi donduruldu.'
                    FROM users u
                    WHERE sp.seller_id = u.user_id
                      AND sp.seller_id = @sid
                      AND sp.status = 'PENDING'
                      AND (u.role = 'Banned' OR COALESCE(u.seller_status, '') IN ('Suspended', 'Revoked'))", conn))
                {
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private void LoadFinancialSummaryAndLedgers()
        {
            decimal stdRate = ParameterService.GetDecimal("COMMISSION_RATE_STANDARD", 8m);
            decimal aucRate = ParameterService.GetDecimal("COMMISSION_RATE_AUCTION", 12m);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    // 1. Mağaza askı & IBAN durumu
                    using (var uCmd = new NpgsqlCommand(@"
                        SELECT role, COALESCE(seller_status, 'None'), COALESCE(iban, ''), COALESCE(iban_status, 'PENDING')
                        FROM users WHERE user_id = @sid", conn))
                    {
                        uCmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var r = uCmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string role = r.IsDBNull(0) ? "User" : r.GetString(0);
                                string st = r.IsDBNull(1) ? "None" : r.GetString(1);
                                _ibanText = r.IsDBNull(2) ? "" : r.GetString(2);
                                string ibanSt = r.IsDBNull(3) ? "PENDING" : r.GetString(3).ToUpperInvariant();

                                _ibanApproved = (ibanSt == "APPROVED" || ibanSt == "VERIFIED");
                                _isSuspendedOrRevoked = (role == "Banned" || st == "Suspended" || st == "Revoked");
                            }
                        }
                    }

                    // 2. Sipariş bazlı brüt, iade payı, satıcı payı ve komisyon dökümü
                    string ledgerSql = @"
                        SELECT o.order_id AS ""Sipariş No"",
                               p.title AS ""Ürün"",
                               CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN 'Müzayede (%' || @aucRate || ')' ELSE 'Standart (%' || @stdRate || ')' END AS ""Tür & Komisyon"",
                               ROUND((oi.quantity * oi.unit_price)::numeric, 2) AS ""Brüt Tutar (₺)"",
                               COALESCE(
                                   (SELECT MAX(d.buyer_refund_percent)
                                    FROM disputes d
                                    WHERE d.order_id = o.order_id
                                      AND d.status IN ('RESOLVED_REFUNDED', 'RESOLVED_RELEASED', 'RESOLVED')),
                                   CASE WHEN o.status LIKE 'İade Tamamlandı%' OR o.status LIKE 'İade Edildi%' THEN 100 ELSE 0 END
                               ) AS ""Alıcı İade (%)"",
                               ROUND((
                                   (oi.quantity * oi.unit_price) *
                                   (100 - COALESCE(
                                       (SELECT MAX(d.buyer_refund_percent)
                                        FROM disputes d
                                        WHERE d.order_id = o.order_id
                                          AND d.status IN ('RESOLVED_REFUNDED', 'RESOLVED_RELEASED', 'RESOLVED')),
                                       CASE WHEN o.status LIKE 'İade Tamamlandı%' OR o.status LIKE 'İade Edildi%' THEN 100 ELSE 0 END
                                   )) / 100.0
                               )::numeric, 2) AS ""Satıcı Brüt Payı (₺)"",
                               ROUND((
                                   ((oi.quantity * oi.unit_price) *
                                   (100 - COALESCE(
                                       (SELECT MAX(d.buyer_refund_percent)
                                        FROM disputes d
                                        WHERE d.order_id = o.order_id
                                          AND d.status IN ('RESOLVED_REFUNDED', 'RESOLVED_RELEASED', 'RESOLVED')),
                                       CASE WHEN o.status LIKE 'İade Tamamlandı%' OR o.status LIKE 'İade Edildi%' THEN 100 ELSE 0 END
                                   )) / 100.0) *
                                   (CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN @aucRate ELSE @stdRate END) / 100.0
                               )::numeric, 2) AS ""Kesilen Komisyon (₺)"",
                               ROUND((
                                   ((oi.quantity * oi.unit_price) *
                                   (100 - COALESCE(
                                       (SELECT MAX(d.buyer_refund_percent)
                                        FROM disputes d
                                        WHERE d.order_id = o.order_id
                                          AND d.status IN ('RESOLVED_REFUNDED', 'RESOLVED_RELEASED', 'RESOLVED')),
                                       CASE WHEN o.status LIKE 'İade Tamamlandı%' OR o.status LIKE 'İade Edildi%' THEN 100 ELSE 0 END
                                   )) / 100.0) *
                                   (100 - (CASE WHEN COALESCE(p.sale_type, 'direct') = 'auction' THEN @aucRate ELSE @stdRate END)) / 100.0
                               )::numeric, 2) AS ""Net Kazanç (₺)"",
                               CASE WHEN o.status IN ('Completed', 'Tamamlandı') THEN 'Tamamlandı' ELSE o.status END AS ""Durum""
                        FROM orders o
                        JOIN order_items oi ON o.order_id = oi.order_id
                        JOIN products p ON oi.product_id = p.product_id
                        WHERE p.seller_id = @sid
                          AND o.status NOT LIKE 'İptal%'
                        ORDER BY o.created_at DESC";

                    DataTable dtLedger = new DataTable();
                    using (var cmd = new NpgsqlCommand(ledgerSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@stdRate", stdRate);
                        cmd.Parameters.AddWithValue("@aucRate", aucRate);
                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            da.Fill(dtLedger);
                            dgvOrderEarnings.DataSource = dtLedger;
                        }
                    }

                    // 3. Onaylanan İade Mahsupları (Askıya alınsa dahi bakiyeden düşmeye devam eder)
                    string clawbackSql = @"
                        SELECT d.dispute_id AS ""Dosya No"",
                               d.order_id AS ""Sipariş No"",
                               COALESCE(d.dispute_type, 'PRE_RELEASE') AS ""İade Türü"",
                               COALESCE(d.buyer_refund_percent, 100) AS ""Alıcı İade (%)"",
                               COALESCE(d.clawback_amount, 0) AS ""Mahsup Tutarı (₺)"",
                               COALESCE(d.admin_note, '-') AS ""Açıklama"",
                               d.resolved_at AS ""Kesinleşme Tarihi""
                        FROM disputes d
                        WHERE d.seller_id = @sid
                          AND COALESCE(d.clawback_amount, 0) > 0
                        ORDER BY d.resolved_at DESC NULLS LAST";

                    DataTable dtClawbacks = new DataTable();
                    using (var cbCmd = new NpgsqlCommand(clawbackSql, conn))
                    {
                        cbCmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var da = new NpgsqlDataAdapter(cbCmd))
                        {
                            da.Fill(dtClawbacks);
                            dgvClawbacks.DataSource = dtClawbacks;
                        }
                    }

                    // 4. IBAN Ödeme Talepleri Geçmişi
                    string payoutSql = @"
                        SELECT payout_id AS ""Talep No"",
                               requested_amount AS ""Talep Tutarı (₺)"",
                               iban_snapshot AS ""IBAN"",
                               CASE status
                                    WHEN 'PENDING' THEN 'Ödeme Sırasında'
                                    WHEN 'FROZEN_SUSPENDED' THEN 'DONDURULDU (Mağaza Askıda)'
                                    WHEN 'PAID' THEN 'Ödendi'
                                    ELSE status END AS ""Durum"",
                               COALESCE(note, '-') AS ""Not"",
                               created_at AS ""Talep Tarihi""
                        FROM seller_payouts
                        WHERE seller_id = @sid
                        ORDER BY created_at DESC";

                    DataTable dtPayouts = new DataTable();
                    using (var pCmd = new NpgsqlCommand(payoutSql, conn))
                    {
                        pCmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        using (var da = new NpgsqlDataAdapter(pCmd))
                        {
                            da.Fill(dtPayouts);
                            dgvPayouts.DataSource = dtPayouts;
                        }
                    }

                    // 5. Toplam Net Bakiye Hesabı
                    decimal completedNet = 0m;
                    decimal escrowPendingNet = 0m;

                    foreach (DataRow row in dtLedger.Rows)
                    {
                        string st = Convert.ToString(row["Durum"]);
                        decimal net = Convert.ToDecimal(row["Net Kazanç (₺)"]);

                        if (st == "Tamamlandı" || st == "Completed" || st.StartsWith("Kısmi İade Tamamlandı"))
                            completedNet += net;
                        else if (st == "Escrow (Güvende)" || st == "Kargoda" || st.StartsWith("İtirazlı"))
                            escrowPendingNet += net;
                    }

                    decimal totalClawback = 0m;
                    foreach (DataRow row in dtClawbacks.Rows)
                        totalClawback += Convert.ToDecimal(row["Mahsup Tutarı (₺)"]);

                    decimal totalPaidOrPending = 0m;
                    using (var sumPay = new NpgsqlCommand(@"
                        SELECT COALESCE(SUM(requested_amount), 0)
                        FROM seller_payouts
                        WHERE seller_id = @sid AND status IN ('PENDING', 'PAID', 'FROZEN_SUSPENDED')", conn))
                    {
                        sumPay.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                        totalPaidOrPending = Convert.ToDecimal(sumPay.ExecuteScalar());
                    }

                    _netWithdrawableBalance = completedNet - totalClawback - totalPaidOrPending;

                    lblRatesInfo.Text = $"Aktif Komisyon Oranları -> Standart Ürün: %{stdRate:0.##} | Müzayede Ürünü: %{aucRate:0.##} (Tam iadede %0, kısmi paylaşımda yalnız satıcı payından kesilir)";
                    lblBalanceSummary.Text =
                        $"Tamamlanan Net Kazanç: {completedNet:N2} ₺   |   Escrow Bekleyen: {escrowPendingNet:N2} ₺   |   " +
                        $"İade Mahsubu: -{totalClawback:N2} ₺   |   Çekilebilir Net Bakiye: {_netWithdrawableBalance:N2} ₺";

                    if (_isSuspendedOrRevoked)
                    {
                        lblFreezeWarning.Visible = true;
                        lblFreezeWarning.Text = "UYARI: Mağazanız askıya alındığı / yetkisi geri alındığı için IBAN ödemeleriniz DONDURULMUŞTUR. Onaylanan iade mahsupları bakiyenizden düşmeye devam eder.";
                        btnRequestPayout.Enabled = false;
                        btnRequestPayout.BackColor = Theme.Kursun;
                        btnRequestPayout.Text = "IBAN Ödemeleri Donduruldu";
                    }
                    else
                    {
                        lblFreezeWarning.Visible = false;
                        btnRequestPayout.Enabled = _netWithdrawableBalance > 0;
                        btnRequestPayout.BackColor = Theme.Basari;
                        btnRequestPayout.Text = "IBAN'a Ödeme Talep Et";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Finansal veriler yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRequestPayout_Click(object sender, EventArgs e)
        {
            if (_isSuspendedOrRevoked)
            {
                MessageBox.Show("Askıya alınan mağazaların IBAN ödemeleri dondurulmuştur.", "Ödeme Donduruldu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_ibanText) || !_ibanApproved)
            {
                MessageBox.Show("IBAN ödeme talebi oluşturabilmek için önce 'Hesabım & Mağaza' ekranından IBAN girip Muhasebe Admin onayını tamamlamalısınız.",
                    "IBAN Onayı Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_netWithdrawableBalance <= 0)
            {
                MessageBox.Show("Çekilebilir net bakiyeniz bulunmamaktadır. (Varsa iade mahsupları bakiyenizden düşülmüştür.)",
                    "Yetersiz Bakiye", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Onaylı IBAN ({_ibanText}) hesabınıza {_netWithdrawableBalance:N2} ₺ tutarında ödeme talebi oluşturulsun mu?",
                "IBAN Ödeme Talebi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO seller_payouts (seller_id, requested_amount, iban_snapshot, status, note)
                    VALUES (@sid, @amt, @iban, 'PENDING', 'Satıcı IBAN ödeme talebi')", conn))
                {
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@amt", _netWithdrawableBalance);
                    cmd.Parameters.AddWithValue("@iban", _ibanText);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("IBAN ödeme talebiniz oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFinancialSummaryAndLedgers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme talebi oluşturulurken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SyncSuspendedPayoutFreeze();
            LoadFinancialSummaryAndLedgers();
        }
    }
}