using System;
using System.Data;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class ViolationService
    {
        // 1. Yeni İhlal Kaydet ve Eşik Değerini Otomatik Denetle (Transaction İçinden veya Bağımsız)
        public static void RecordViolation(int userId, string roleContext, string violationType, int? relatedId, string description, NpgsqlConnection externalConn = null, NpgsqlTransaction externalTr = null)
        {
            if (userId <= 0) return;

            bool ownConn = (externalConn == null);
            var conn = externalConn ?? DbHelper.GetConnection();

            try
            {
                // İhlal kaydını ekle
                string insSql = @"
                    INSERT INTO violation_logs (user_id, role_context, violation_type, related_id, description)
                    VALUES (@uid, @role, @vtype, @rid, @desc)";

                using (var cmd = new NpgsqlCommand(insSql, conn, externalTr))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@role", roleContext);
                    cmd.Parameters.AddWithValue("@vtype", violationType);
                    cmd.Parameters.AddWithValue("@rid", (object)relatedId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.ExecuteNonQuery();
                }

                // Kullanıcıya ihlal bildirimi gönder
                string notifMsg = $"{description} Tekrarlayan ihlaller hesap kısıtlamasına veya mağaza askıya alınmasına yol açabilir.";
                if (externalTr != null)
                    NotificationService.Send(conn, externalTr, userId, "Sistem", "İhlal Kaydı Oluşturuldu", notifMsg, "Profile", relatedId);
                else
                    NotificationService.Send(userId, "Sistem", "İhlal Kaydı Oluşturuldu", notifMsg, "Profile", relatedId);

                // Eşik kontrolünü çalıştır
                EvaluateThresholds(userId, roleContext, conn, externalTr);
            }
            finally
            {
                if (ownConn)
                {
                    conn.Dispose();
                }
            }
        }

        // 2. Dinamik Parametre Eşiklerine Göre Otomatik Admin İşaretlemesi (90 günde 3 / 30 günde 3)
        private static void EvaluateThresholds(int userId, string roleContext, NpgsqlConnection conn, NpgsqlTransaction tr)
        {
            if (roleContext == "BUYER")
            {
                int threshold = ParameterService.GetInt("UNPAID_OFFER_THRESHOLD_COUNT", 3);
                int windowDays = ParameterService.GetInt("UNPAID_OFFER_WINDOW_DAYS", 90);

                string countSql = @"
                    SELECT COUNT(*) FROM violation_logs
                    WHERE user_id = @uid 
                      AND role_context = 'BUYER'
                      AND created_at >= CURRENT_TIMESTAMP - (@days || ' days')::INTERVAL";

                int count = 0;
                using (var cmd = new NpgsqlCommand(countSql, conn, tr))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@days", windowDays);
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (count >= threshold)
                {
                    string reason = $"Son {windowDays} gün içinde {count} adet ödenmeyen kabul/müzayede ihlali (Eşik: {threshold}).";
                    using (var flagCmd = new NpgsqlCommand(
                        "UPDATE users SET buyer_flagged = TRUE, flag_reason = @r WHERE user_id = @uid", conn, tr))
                    {
                        flagCmd.Parameters.AddWithValue("@r", reason);
                        flagCmd.Parameters.AddWithValue("@uid", userId);
                        flagCmd.ExecuteNonQuery();
                    }
                }
            }
            else if (roleContext == "SELLER")
            {
                int threshold = ParameterService.GetInt("CARGO_DELAY_THRESHOLD_COUNT", 3);
                int windowDays = ParameterService.GetInt("CARGO_DELAY_WINDOW_DAYS", 30);

                string countSql = @"
                    SELECT COUNT(*) FROM violation_logs
                    WHERE user_id = @uid 
                      AND role_context = 'SELLER'
                      AND created_at >= CURRENT_TIMESTAMP - (@days || ' days')::INTERVAL";

                int count = 0;
                using (var cmd = new NpgsqlCommand(countSql, conn, tr))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@days", windowDays);
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (count >= threshold)
                {
                    string reason = $"Son {windowDays} gün içinde {count} adet kargo gecikme/iptal ihlali (Eşik: {threshold}).";
                    using (var flagCmd = new NpgsqlCommand(
                        "UPDATE users SET seller_flagged = TRUE, flag_reason = @r WHERE user_id = @uid", conn, tr))
                    {
                        flagCmd.Parameters.AddWithValue("@r", reason);
                        flagCmd.Parameters.AddWithValue("@uid", userId);
                        flagCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // 3. Admin Ekranı (Ekran 18 & 22) İçin Kullanıcının İhlal Geçmişini Getir
        public static DataTable GetUserViolations(int userId)
        {
            var dt = new DataTable();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT violation_id AS ""İhlal ID"",
                           CASE role_context WHEN 'BUYER' THEN 'Alıcı' ELSE 'Satıcı' END AS ""Rol"",
                           violation_type AS ""İhlal Türü"",
                           description AS ""Açıklama"",
                           created_at AS ""Tarih""
                    FROM violation_logs
                    WHERE user_id = @uid
                    ORDER BY created_at DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}