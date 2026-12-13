using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using RetroLab.Data;

namespace RetroLab.Forms
{
    public partial class MessagesAndDisputesForm : Form
    {
        public MessagesAndDisputesForm(int? prefillReceiverId = null, int? prefillOrderId = null)
        {
            InitializeComponent();
            Theme.Apply(this);

            this.Load += MessagesAndDisputesForm_Load;
            btnSendMessage.Click += btnSendMessage_Click;
            btnOpenDispute.Click += btnOpenDispute_Click;
            btnSellerReplyDispute.Click += btnSellerReplyDispute_Click;

            dgvMessages.SelectionChanged += dgvMessages_SelectionChanged;
            dgvMessages.CellDoubleClick += dgvMessages_CellDoubleClick;
            dgvDisputes.CellDoubleClick += dgvDisputes_CellDoubleClick;
            dgvDisputes.SelectionChanged += (s, e) => UpdateDisputeButtonLabels();

            if (prefillReceiverId.HasValue) txtReceiverId.Text = prefillReceiverId.Value.ToString();
            if (prefillOrderId.HasValue)
            {
                txtDisputeOrderId.Text = prefillOrderId.Value.ToString();
                tabControl1.SelectedTab = tabDisputes;
            }
        }

        private void MessagesAndDisputesForm_Load(object sender, EventArgs e)
        {
            RunDisputeTimeoutEscalations();
            LoadMessages();
            LoadDisputes();
            UpdateDisputeButtonLabels();
        }

        private DataGridViewRow GetSelectedRow(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0) return null;
            if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0];
            if (grid.CurrentRow != null && grid.CurrentRow.Index >= 0) return grid.CurrentRow;
            return null;
        }

        // MADDE 6.5 OTOMATİK SÜRE DENETİMİ:
        // 1) Satıcı 3 gün içinde yanıt vermezse talep otomatik Admin Anlaşmazlık ekranına (Ekran 20) yükselir.
        // 2) İade kargosuna satıcı 3 gün içinde teslim onayı vermezse kargo kaydı geçerli sayılır ve tekil ürün yeniden satışa açılır.
        public static void RunDisputeTimeoutEscalations()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    // 1. Satıcı 3 gün yanıt vermediyse -> ESCALATED_ADMIN (Admin Ekran 20'ye yükselir)
                    string escSql = @"
                        UPDATE disputes
                        SET status = 'ESCALATED_ADMIN',
                            admin_note = COALESCE(admin_note || ' | ', '') || 'Satıcı 3 gün içinde yanıt vermediği için otomatik Admin incelemesine yükseltildi.'
                        WHERE status = 'WAITING_SELLER'
                          AND seller_response_deadline IS NOT NULL
                          AND seller_response_deadline <= CURRENT_TIMESTAMP";

                    using (var cmd1 = new NpgsqlCommand(escSql, conn))
                    {
                        cmd1.ExecuteNonQuery();
                    }

                    // 2. İade kargosuna satıcı 3 gün içinde onay vermediyse -> Otomatik geçerli say, mahsubu uygula, tekil ürünü yeniden satışa aç
                    string autoReturnSql = @"
                        SELECT d.dispute_id, d.order_id, d.buyer_id, d.seller_id, COALESCE(d.dispute_type, 'PRE_RELEASE') AS dispute_type,
                               (SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0) FROM order_items oi WHERE oi.order_id = d.order_id) AS order_total
                        FROM disputes d
                        WHERE d.status = 'RETURN_SHIPPED'
                          AND d.return_delivery_deadline IS NOT NULL
                          AND d.return_delivery_deadline <= CURRENT_TIMESTAMP";

                    var expiredReturns = new DataTable();
                    using (var da = new NpgsqlDataAdapter(autoReturnSql, conn))
                    {
                        da.Fill(expiredReturns);
                    }

                    foreach (DataRow row in expiredReturns.Rows)
                    {
                        int disputeId = Convert.ToInt32(row["dispute_id"]);
                        int orderId = Convert.ToInt32(row["order_id"]);
                        int buyerId = Convert.ToInt32(row["buyer_id"]);
                        int sellerId = Convert.ToInt32(row["seller_id"]);
                        string dType = Convert.ToString(row["dispute_type"]);
                        decimal total = Convert.ToDecimal(row["order_total"]);

                        CompleteApprovedReturn(conn, disputeId, orderId, buyerId, sellerId, dType, total,
                            "Satıcı 3 gün içinde iade teslimini onaylamadığı için kargo kaydı otomatik geçerli sayıldı.");
                    }
                }
            }
            catch { }
        }

        private static void CompleteApprovedReturn(NpgsqlConnection conn, int disputeId, int orderId, int buyerId, int sellerId, string disputeType, decimal orderTotal, string note)
        {
            using (var tr = conn.BeginTransaction())
            {
                decimal clawback = (disputeType == "POST_ESCROW_14D") ? orderTotal : 0m;

                using (var upDisp = new NpgsqlCommand(@"
                    UPDATE disputes
                    SET status = 'RESOLVED_REFUNDED',
                        final_decision = 'REFUND_BUYER',
                        clawback_amount = @cb,
                        admin_note = COALESCE(admin_note || ' | ', '') || @note,
                        resolved_at = CURRENT_TIMESTAMP
                    WHERE dispute_id = @did", conn, tr))
                {
                    upDisp.Parameters.AddWithValue("@cb", clawback);
                    upDisp.Parameters.AddWithValue("@note", note);
                    upDisp.Parameters.AddWithValue("@did", disputeId);
                    upDisp.ExecuteNonQuery();
                }

                using (var upOrd = new NpgsqlCommand(@"
                    UPDATE orders
                    SET status = 'İade Tamamlandı (Ücret İadesi)'
                    WHERE order_id = @oid", conn, tr))
                {
                    upOrd.Parameters.AddWithValue("@oid", orderId);
                    upOrd.ExecuteNonQuery();
                }

                // Tekil ürünleri (stok = 0 olan nadir/tekil eserler) yeniden satışa aç
                using (var upProd = new NpgsqlCommand(@"
                    UPDATE products p
                    SET stock = p.stock + oi.quantity,
                        locked_by = NULL,
                        lock_expires_at = NULL
                    FROM order_items oi
                    WHERE oi.order_id = @oid AND p.product_id = oi.product_id", conn, tr))
                {
                    upProd.Parameters.AddWithValue("@oid", orderId);
                    upProd.ExecuteNonQuery();
                }

                NotificationService.Send(conn, tr, buyerId, "İade", "İade Süreci Tamamlandı",
                    $"#{orderId} numaralı siparişinizin iadesi onaylandı ve {orderTotal:N2} ₺ tutarındaki iadeniz işleme alındı.",
                    "Orders", orderId);

                string sellerMsg = clawback > 0
                    ? $"#{orderId} numaralı teslim sonrası iade tamamlandı. Daha önce aktarılan {clawback:N2} ₺ tutar bekleyen/gelecek kazançlarınızdan mahsup edilecektir."
                    : $"#{orderId} numaralı iade tamamlandı ve ürün yeniden satış stoğuna eklendi.";

                NotificationService.Send(conn, tr, sellerId, "İade", "İade Onaylandı & Stok Güncellendi",
                    sellerMsg, "SellerDashboard", orderId);

                tr.Commit();
            }
        }

        private void LoadMessages()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT m.message_id AS ""ID"",
                               CASE WHEN m.sender_id = @uid THEN m.receiver_id ELSE m.sender_id END AS ""Karşı Taraf ID"",
                               CASE WHEN m.sender_id = @uid THEN 'Giden -> ' || ur.full_name ELSE 'Gelen <- ' || us.full_name END AS ""Taraf"",
                               COALESCE(p.title, 'Genel Mesaj') AS ""İlgili Ürün"",
                               COALESCE('#' || m.order_id::text, '-') AS ""Sipariş"",
                               m.content AS ""Mesaj İçeriği"",
                               m.created_at AS ""Tarih""
                        FROM messages m
                        JOIN users us ON m.sender_id = us.user_id
                        JOIN users ur ON m.receiver_id = ur.user_id
                        LEFT JOIN products p ON m.product_id = p.product_id
                        WHERE (m.sender_id = @uid OR m.receiver_id = @uid)
                          AND COALESCE(m.is_deleted, FALSE) = FALSE
                        ORDER BY m.created_at DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            da.Fill(dt);
                            dgvMessages.DataSource = dt;
                            if (dgvMessages.Rows.Count > 0) dgvMessages.Rows[0].Selected = true;
                        }
                    }

                    using (var readCmd = new NpgsqlCommand("UPDATE messages SET is_read = TRUE WHERE receiver_id = @uid AND is_read = FALSE", conn))
                    {
                        readCmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        readCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesajlar yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMessages_SelectionChanged(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvMessages);
            if (row != null && dgvMessages.Columns.Contains("Karşı Taraf ID"))
            {
                txtReceiverId.Text = Convert.ToString(row.Cells["Karşı Taraf ID"].Value);
            }
        }

        private void dgvMessages_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int messageId = Convert.ToInt32(dgvMessages.Rows[e.RowIndex].Cells["ID"].Value);
            string side = Convert.ToString(dgvMessages.Rows[e.RowIndex].Cells["Taraf"].Value);
            string content = Convert.ToString(dgvMessages.Rows[e.RowIndex].Cells["Mesaj İçeriği"].Value);

            var ans = MessageBox.Show(
                $"#{messageId} numaralı mesajı ({side}) kural ihlali / taciz / platform dışı ödeme nedeniyle şikayet etmek istiyor musunuz?",
                "Mesaj Şikayeti (Ekran 9)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ans == DialogResult.Yes)
            {
                using (var rep = new ReportForm("MESSAGE", messageId, $"Mesaj #{messageId} ({side}): {content}"))
                {
                    rep.ShowDialog(this);
                }
            }
        }

        private void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtReceiverId.Text.Trim(), out int receiverId) || receiverId <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir Alıcı Kullanıcı ID girin (veya listeden bir mesaja tıklayın).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (receiverId == CurrentUser.UserId)
            {
                MessageBox.Show("Kendinize mesaj gönderemezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string body = txtMessageBody.Text.Trim();
            if (string.IsNullOrWhiteSpace(body))
            {
                MessageBox.Show("Mesaj içeriği boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? orderId = null;
            if (int.TryParse(txtDisputeOrderId.Text.Trim(), out int parsedOrderId) && parsedOrderId > 0)
                orderId = parsedOrderId;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand(@"
                    INSERT INTO messages (sender_id, receiver_id, order_id, content)
                    VALUES (@sid, @rid, @oid, @cnt)", conn))
                {
                    cmd.Parameters.AddWithValue("@sid", CurrentUser.UserId);
                    cmd.Parameters.AddWithValue("@rid", receiverId);
                    cmd.Parameters.AddWithValue("@oid", orderId.HasValue ? (object)orderId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@cnt", body);
                    cmd.ExecuteNonQuery();
                }

                NotificationService.Send(receiverId, "Mesaj", "Yeni Mesajınız Var",
                    $"{CurrentUser.FullName} size yeni bir mesaj gönderdi.", "Messages", orderId ?? 0);

                txtMessageBody.Clear();
                LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDisputes()
        {
            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string sql = @"
                        SELECT d.dispute_id AS ""Talep ID"",
                               d.order_id AS ""Sipariş No"",
                               CASE WHEN COALESCE(d.dispute_type, 'PRE_RELEASE') = 'POST_ESCROW_14D' THEN 'Teslim Sonrası (14 Gün)' ELSE 'Teslimat Öncesi Escrow' END AS ""Tür"",
                               ub.full_name AS ""Alıcı"",
                               us.full_name AS ""Satıcı"",
                               d.reason AS ""Alıcı Talebi"",
                               COALESCE(d.seller_response, '-') AS ""Satıcı Yanıtı"",
                               CASE d.status
                                    WHEN 'WAITING_SELLER' THEN 'Satıcı Yanıtı Bekleniyor (3 Gün)'
                                    WHEN 'ESCALATED_ADMIN' THEN 'Admin İncelemesinde (Ekran 20)'
                                    WHEN 'OPEN' THEN 'Admin İncelemesinde (Ekran 20)'
                                    WHEN 'RETURN_APPROVED_SHIPPING' THEN 'İade Onaylandı (Alıcı Kargosu Bekleniyor)'
                                    WHEN 'RETURN_SHIPPED' THEN 'İade Kargoda (Satıcı Teslim Onayı - 3 Gün)'
                                    WHEN 'RESOLVED_REFUNDED' THEN 'Tamamlandı (İade & Mahsup Yapıldı)'
                                    WHEN 'RESOLVED_RELEASED' THEN 'Tamamlandı (Satıcı Haklı Bulundu)'
                                    WHEN 'RESOLVED' THEN 'Tamamlandı (Admin Kararı Uygulandı)'
                                    ELSE d.status END AS ""Durum"",
                               COALESCE(d.return_tracking_number, '-') AS ""İade Kargo No"",
                               d.seller_response_deadline AS ""Son Yanıt / Onay Tarihi"",
                               d.status AS ""HamDurum"",
                               d.buyer_id AS ""AliciID"",
                               d.seller_id AS ""SaticiID"",
                               COALESCE(d.dispute_type, 'PRE_RELEASE') AS ""HamTur""
                        FROM disputes d
                        JOIN users ub ON d.buyer_id = ub.user_id
                        JOIN users us ON d.seller_id = us.user_id
                        WHERE d.buyer_id = @uid OR d.seller_id = @uid
                        ORDER BY d.created_at DESC";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", CurrentUser.UserId);
                        using (var da = new NpgsqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            da.Fill(dt);
                            dgvDisputes.DataSource = dt;
                            if (dgvDisputes.Rows.Count > 0) dgvDisputes.Rows[0].Selected = true;

                            if (dgvDisputes.Columns.Contains("HamDurum")) dgvDisputes.Columns["HamDurum"].Visible = false;
                            if (dgvDisputes.Columns.Contains("AliciID")) dgvDisputes.Columns["AliciID"].Visible = false;
                            if (dgvDisputes.Columns.Contains("SaticiID")) dgvDisputes.Columns["SaticiID"].Visible = false;
                            if (dgvDisputes.Columns.Contains("HamTur")) dgvDisputes.Columns["HamTur"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade talepleri yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDisputeButtonLabels()
        {
            var row = GetSelectedRow(dgvDisputes);
            if (row == null)
            {
                btnSellerReplyDispute.Text = "Satıcı: Seçili Talebe Savunma / Yanıt Yaz";
                return;
            }

            string rawStatus = Convert.ToString(row.Cells["HamDurum"].Value);
            int buyerId = Convert.ToInt32(row.Cells["AliciID"].Value);
            int sellerId = Convert.ToInt32(row.Cells["SaticiID"].Value);

            if (buyerId == CurrentUser.UserId && rawStatus == "RETURN_APPROVED_SHIPPING")
            {
                btnSellerReplyDispute.Text = "Alıcı: İade Kargo Takip No Gir";
            }
            else if (sellerId == CurrentUser.UserId && rawStatus == "RETURN_SHIPPED")
            {
                btnSellerReplyDispute.Text = "Satıcı: İade Kargoyu Teslim Aldım (Onayla)";
            }
            else
            {
                btnSellerReplyDispute.Text = "Satıcı: Seçili Talebe Savunma / Yanıt Yaz";
            }
        }

        // ALICI: TESLİMAT ÖNCESİ VEYA TESLİM SONRASI 14 GÜN İÇİNDE İADE / ANLAŞMAZLIK TALEBİ AÇAR
        private void btnOpenDispute_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDisputeOrderId.Text.Trim(), out int orderId) || orderId <= 0)
            {
                MessageBox.Show("Lütfen iade talebi açmak istediğiniz Sipariş Numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = txtDisputeReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Lütfen iade / anlaşmazlık gerekçenizi yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int returnWindowDays = ParameterService.GetInt("POST_DELIVERY_RETURN_DAYS", 14);
            int sellerReplyDays = ParameterService.GetInt("DISPUTE_SELLER_REPLY_DAYS", 3);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    string ordSql = @"
                        SELECT o.buyer_id, o.status, COALESCE(o.completed_at, o.created_at) AS ref_date,
                               (SELECT p.seller_id FROM order_items oi JOIN products p ON oi.product_id = p.product_id WHERE oi.order_id = o.order_id LIMIT 1) AS seller_id
                        FROM orders o
                        WHERE o.order_id = @oid";

                    int buyerId = 0, sellerId = 0;
                    string orderStatus = "";
                    DateTime refDate = DateTime.Now;

                    using (var cmd = new NpgsqlCommand(ordSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@oid", orderId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (!r.Read())
                            {
                                MessageBox.Show("Girilen sipariş numarası bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            buyerId = r.GetInt32(0);
                            orderStatus = r.GetString(1);
                            refDate = r.GetDateTime(2);
                            sellerId = r.IsDBNull(3) ? 0 : r.GetInt32(3);
                        }
                    }

                    if (buyerId != CurrentUser.UserId)
                    {
                        MessageBox.Show("Yalnızca kendi siparişleriniz için iade talebi oluşturabilirsiniz.", "Yetkisiz İşlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool isCompleted = (orderStatus == "Tamamlandı" || orderStatus == "Completed");
                    bool isInTransit = (orderStatus == "Kargoda");

                    if (!isCompleted && !isInTransit)
                    {
                        MessageBox.Show($"Mevcut sipariş durumu ('{orderStatus}') için iade talebi açılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (isCompleted && (DateTime.Now - refDate).TotalDays > returnWindowDays)
                    {
                        MessageBox.Show($"Teslimat onayından sonraki {returnWindowDays} günlük yasal iade penceresi dolmuştur.", "Süre Doldu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var chk = new NpgsqlCommand("SELECT COUNT(1) FROM disputes WHERE order_id = @oid AND status NOT IN ('RESOLVED_REFUNDED', 'RESOLVED_RELEASED', 'RESOLVED')", conn))
                    {
                        chk.Parameters.AddWithValue("@oid", orderId);
                        if (Convert.ToInt64(chk.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Bu sipariş için zaten aktif bir iade / anlaşmazlık kaydı mevcut.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    string disputeType = isCompleted ? "POST_ESCROW_14D" : "PRE_RELEASE";

                    using (var tr = conn.BeginTransaction())
                    {
                        using (var ins = new NpgsqlCommand(@"
                            INSERT INTO disputes (order_id, buyer_id, seller_id, reason, status, dispute_type, seller_response_deadline)
                            VALUES (@oid, @bid, @sid, @rsn, 'WAITING_SELLER', @dtype, CURRENT_TIMESTAMP + (@days || ' days')::INTERVAL)", conn, tr))
                        {
                            ins.Parameters.AddWithValue("@oid", orderId);
                            ins.Parameters.AddWithValue("@bid", CurrentUser.UserId);
                            ins.Parameters.AddWithValue("@sid", sellerId);
                            ins.Parameters.AddWithValue("@rsn", reason);
                            ins.Parameters.AddWithValue("@dtype", disputeType);
                            ins.Parameters.AddWithValue("@days", sellerReplyDays);
                            ins.ExecuteNonQuery();
                        }

                        if (!isCompleted)
                        {
                            using (var upOrd = new NpgsqlCommand("UPDATE orders SET status = 'İtirazlı (Satıcı Yanıtı Bekleniyor)' WHERE order_id = @oid", conn, tr))
                            {
                                upOrd.Parameters.AddWithValue("@oid", orderId);
                                upOrd.ExecuteNonQuery();
                            }
                        }

                        NotificationService.Send(conn, tr, sellerId, "İade / İtiraz", "Yeni İade / Anlaşmazlık Talebi",
                            $"#{orderId} numaralı sipariş için alıcı iade talebi açtı. {sellerReplyDays} gün içinde yanıt vermezseniz talep otomatik Admin incelemesine yükselecektir.",
                            "Messages", orderId);

                        tr.Commit();
                    }

                    txtDisputeReason.Clear();
                    LoadDisputes();

                    string extraInfo = isCompleted
                        ? "Teslim sonrası 14 günlük iade penceresi kapsamında talebiniz oluşturuldu. İade onaylanırsa tutar satıcının gelecek/bekleyen kazançlarından mahsup edilecektir."
                        : "Escrow ödemesi donduruldu ve satıcıya 3 günlük yanıt süresi başlatıldı.";

                    MessageBox.Show($"İade talebiniz kaydedildi!\n\n{extraInfo}", "İade Talebi Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade talebi oluşturulurken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SATICI YANITI / ALICI İADE KARGO GİRİŞİ / SATICI İADE TESLİM ONAYI
        private void btnSellerReplyDispute_Click(object sender, EventArgs e)
        {
            var row = GetSelectedRow(dgvDisputes);
            if (row == null)
            {
                MessageBox.Show("Lütfen listeden işlem yapmak istediğiniz talebi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int disputeId = Convert.ToInt32(row.Cells["Talep ID"].Value);
            int orderId = Convert.ToInt32(row.Cells["Sipariş No"].Value);
            int buyerId = Convert.ToInt32(row.Cells["AliciID"].Value);
            int sellerId = Convert.ToInt32(row.Cells["SaticiID"].Value);
            string rawStatus = Convert.ToString(row.Cells["HamDurum"].Value);
            string disputeType = Convert.ToString(row.Cells["HamTur"].Value);

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    // SENARYO A: ALICI İADE KARGO TAKİP NO GİRİYOR
                    if (buyerId == CurrentUser.UserId && rawStatus == "RETURN_APPROVED_SHIPPING")
                    {
                        string trackNo = Microsoft.VisualBasic.Interaction.InputBox(
                            $"#{orderId} numaralı siparişin iade kargo takip numarasını girin:\n(Satıcı 3 gün içinde teslim onayı vermezse kargo kaydı otomatik geçerli sayılır.)",
                            "İade Kargo Takip Numarası", "IADE-" + DateTime.Now.ToString("yyMMdd") + "-" + orderId);

                        if (string.IsNullOrWhiteSpace(trackNo)) return;

                        using (var up = new NpgsqlCommand(@"
                            UPDATE disputes
                            SET status = 'RETURN_SHIPPED',
                                return_tracking_number = @trk,
                                return_shipped_at = CURRENT_TIMESTAMP,
                                return_delivery_deadline = CURRENT_TIMESTAMP + INTERVAL '3 days'
                            WHERE dispute_id = @did", conn))
                        {
                            up.Parameters.AddWithValue("@trk", trackNo.Trim());
                            up.Parameters.AddWithValue("@did", disputeId);
                            up.ExecuteNonQuery();
                        }

                        NotificationService.Send(sellerId, "İade", "İade Kargosu Gönderildi",
                            $"Alıcı #{orderId} siparişi için {trackNo.Trim()} takip numarasıyla iade kargosunu gönderdi. 3 gün içinde teslim onayı vermelisiniz.",
                            "Messages", orderId);

                        MessageBox.Show("İade kargo takip numarası kaydedildi! Satıcıya 3 günlük teslim onay süresi başlatıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDisputes();
                        UpdateDisputeButtonLabels();
                        return;
                    }

                    // SENARYO B: SATICI İADE KARGOSUNU TESLİM ALDIĞINI ONAYLIYOR
                    if (sellerId == CurrentUser.UserId && rawStatus == "RETURN_SHIPPED")
                    {
                        var confirm = MessageBox.Show(
                            $"#{orderId} numaralı siparişin iade kargosunu teslim aldığınızı onaylıyor musunuz?\n\nOnayladığınızda alıcıya ücret iadesi/mahsup işlenir ve tekil ürün yeniden satışa açılır.",
                            "İade Kargo Teslim Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (confirm != DialogResult.Yes) return;

                        decimal orderTotal = 0;
                        using (var tCmd = new NpgsqlCommand("SELECT COALESCE(SUM(quantity * unit_price), 0) FROM order_items WHERE order_id = @oid", conn))
                        {
                            tCmd.Parameters.AddWithValue("@oid", orderId);
                            orderTotal = Convert.ToDecimal(tCmd.ExecuteScalar());
                        }

                        CompleteApprovedReturn(conn, disputeId, orderId, buyerId, sellerId, disputeType, orderTotal,
                            "Satıcı iade kargosunu teslim aldığını onayladı.");

                        MessageBox.Show("İade teslimatı onaylandı! Ücret iadesi/mahsup tamamlandı ve ürün stoğu yeniden satışa açıldı.", "İade Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDisputes();
                        UpdateDisputeButtonLabels();
                        return;
                    }

                    // SENARYO C: SATICI İADE TALEBİNE YANIT VERİYOR (KABUL ET -> KARGO BEKLE | İTİRAZ ET -> ADMIN EKRAN 20'YE YÜKSELT)
                    if (sellerId != CurrentUser.UserId)
                    {
                        MessageBox.Show("Bu işlem yalnızca ilgili siparişin satıcısı tarafından yapılabilir.", "Yetkisiz İşlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (rawStatus != "WAITING_SELLER")
                    {
                        MessageBox.Show("Bu talep için satıcı yanıt aşaması tamamlanmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    string replyText = txtDisputeReason.Text.Trim();
                    if (string.IsNullOrWhiteSpace(replyText))
                    {
                        replyText = Microsoft.VisualBasic.Interaction.InputBox(
                            $"#{orderId} numaralı siparişin iade talebine satıcı açıklamanızı / savunmanızı girin:",
                            "Satıcı İade Yanıtı", "");
                        if (string.IsNullOrWhiteSpace(replyText)) return;
                    }

                    var choice = MessageBox.Show(
                        $"#{orderId} numaralı siparişin iade talebi için kararınızı seçin:\n\n" +
                        "• EVET: İade Talebini KABUL ET (Alıcıdan iade kargo takip no istenir)\n" +
                        "• HAYIR: Talebe İTİRAZ ET / Savunma Gönder (Admin Anlaşmazlık Ekranı 20'ye yükseltilir)",
                        "Satıcı İade Yanıtı", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                    if (choice == DialogResult.Cancel) return;

                    if (choice == DialogResult.Yes)
                    {
                        using (var up = new NpgsqlCommand(@"
                            UPDATE disputes
                            SET status = 'RETURN_APPROVED_SHIPPING',
                                seller_response = @resp,
                                seller_responded_at = CURRENT_TIMESTAMP
                            WHERE dispute_id = @did", conn))
                        {
                            up.Parameters.AddWithValue("@resp", replyText);
                            up.Parameters.AddWithValue("@did", disputeId);
                            up.ExecuteNonQuery();
                        }

                        NotificationService.Send(buyerId, "İade", "İade Talebiniz Satıcı Tarafından Kabul Edildi",
                            $"Satıcı #{orderId} siparişi için iade talebinizi kabul etti. Lütfen 'Mesajlar & İade' ekranından iade kargo takip numarasını girin.",
                            "Messages", orderId);

                        MessageBox.Show("İade talebi kabul edildi! Alıcıya iade kargosunu göndermesi için bildirim iletildi.", "İade Kabul Edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        using (var up = new NpgsqlCommand(@"
                            UPDATE disputes
                            SET status = 'ESCALATED_ADMIN',
                                seller_response = @resp,
                                seller_responded_at = CURRENT_TIMESTAMP
                            WHERE dispute_id = @did", conn))
                        {
                            up.Parameters.AddWithValue("@resp", replyText);
                            up.Parameters.AddWithValue("@did", disputeId);
                            up.ExecuteNonQuery();
                        }

                        NotificationService.Send(buyerId, "İade / İtiraz", "Talep Admin İncelemesine Aktarıldı",
                            $"Satıcı #{orderId} siparişindeki iade talebine savunma sundu; dosya Dört Göz Admin incelemesine yükseltildi.",
                            "Messages", orderId);

                        MessageBox.Show("Savunmanız kaydedildi ve dosya Admin Anlaşmazlık (Dört Göz) incelemesine yükseltildi.", "Admin İncelemesine Aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    txtDisputeReason.Clear();
                    LoadDisputes();
                    UpdateDisputeButtonLabels();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDisputes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnSellerReplyDispute_Click(sender, e);
        }
    }
}