using System;
using System.Data;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class NotificationService
    {
        // 1. Tek Satırda Yeni Bildirim Gönder (Aynı bildirimin spam olmasını önlemek için opsiyonel tekillik kontrolü içerir)
        public static void Send(int userId, string category, string title, string message, string relatedScreen = null, int? relatedId = null, bool preventDuplicateToday = false)
        {
            if (userId <= 0) return;

            try
            {
                using (var conn = DbHelper.GetConnection())
                {
                    if (preventDuplicateToday)
                    {
                        string dupSql = @"
                            SELECT COUNT(*) FROM notifications 
                            WHERE user_id = @uid 
                              AND title = @title 
                              AND COALESCE(related_id, 0) = COALESCE(@rid, 0)
                              AND created_at >= CURRENT_DATE";
                        using (var chk = new NpgsqlCommand(dupSql, conn))
                        {
                            chk.Parameters.AddWithValue("@uid", userId);
                            chk.Parameters.AddWithValue("@title", title);
                            chk.Parameters.AddWithValue("@rid", (object)relatedId ?? DBNull.Value);
                            if (Convert.ToInt32(chk.ExecuteScalar()) > 0) return;
                        }
                    }

                    string sql = @"
                        INSERT INTO notifications (user_id, category, title, message, related_screen, related_id)
                        VALUES (@uid, @cat, @title, @msg, @scr, @rid)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.Parameters.AddWithValue("@cat", category);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@msg", message);
                        cmd.Parameters.AddWithValue("@scr", (object)relatedScreen ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@rid", (object)relatedId ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Arka plan bildirim hatası ana iş akışını kesmemeli
            }
        }

        // 2. Transaction (İşlem) İçinden Bildirim Gönderme (Ödeme, teklif kabulü vb. atomik işlemler için)
        public static void Send(NpgsqlConnection conn, NpgsqlTransaction tr, int userId, string category, string title, string message, string relatedScreen = null, int? relatedId = null)
        {
            if (userId <= 0) return;

            string sql = @"
                INSERT INTO notifications (user_id, category, title, message, related_screen, related_id)
                VALUES (@uid, @cat, @title, @msg, @scr, @rid)";

            using (var cmd = new NpgsqlCommand(sql, conn, tr))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@cat", category);
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@msg", message);
                cmd.Parameters.AddWithValue("@scr", (object)relatedScreen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@rid", (object)relatedId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        // 3. Üst Menü Rozeti İçin Okunmamış Bildirim Sayısı (Örn: "Bildirimler (3)")
        public static int GetUnreadCount(int userId)
        {
            if (userId <= 0) return 0;

            try
            {
                using (var conn = DbHelper.GetConnection())
                using (var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM notifications WHERE user_id = @uid AND is_read = FALSE", conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        // 4. Ekran 5 için Kategori Filtreli Bildirim Listesi
        public static DataTable GetUserNotifications(int userId, string categoryFilter = "Tümü")
        {
            var dt = new DataTable();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT notification_id AS ""ID"",
                           CASE WHEN is_read THEN 'Okundu' ELSE 'YENİ' END AS ""Durum"",
                           category AS ""Kategori"",
                           title AS ""Başlık"",
                           message AS ""Açıklama"",
                           related_screen AS ""Ekran"",
                           related_id AS ""Kayıt No"",
                           created_at AS ""Tarih""
                    FROM notifications
                    WHERE user_id = @uid";

                if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "Tümü")
                {
                    sql += " AND category = @cat";
                }

                sql += " ORDER BY is_read ASC, created_at DESC";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "Tümü")
                    {
                        cmd.Parameters.AddWithValue("@cat", categoryFilter);
                    }

                    using (var da = new NpgsqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 5. Seçili Bildirimi Okundu İşaretle
        public static void MarkAsRead(int notificationId, int userId)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new NpgsqlCommand("UPDATE notifications SET is_read = TRUE WHERE notification_id = @nid AND user_id = @uid", conn))
            {
                cmd.Parameters.AddWithValue("@nid", notificationId);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.ExecuteNonQuery();
            }
        }

        // 6. Tüm Bildirimleri Okundu İşaretle
        public static void MarkAllAsRead(int userId)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new NpgsqlCommand("UPDATE notifications SET is_read = TRUE WHERE user_id = @uid AND is_read = FALSE", conn))
            {
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}