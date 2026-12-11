using System;
using System.Data;
using System.Globalization;
using Npgsql;
using RetroLab.Data;

namespace RetroLab
{
    public static class ParameterService
    {
        // 1. Tam Sayı (INT) Parametre Okuma (Örn: GetInt("PAYMENT_LOCK_MINUTES", 15))
        public static int GetInt(string key, int defaultValue = 0)
        {
            string val = GetRawValue(key);
            return int.TryParse(val, out int result) ? result : defaultValue;
        }

        // 2. Ondalıklı (DECIMAL) Parametre Okuma (Örn: GetDecimal("AUCTION_DEPOSIT_RATE", 10m))
        public static decimal GetDecimal(string key, decimal defaultValue = 0m)
        {
            string val = GetRawValue(key);
            return decimal.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result)
                ? result
                : defaultValue;
        }

        // 3. Metin (TEXT) Parametre Okuma (Örn: GetString("AUCTION_DURATION_OPTIONS", "3,5,7"))
        public static string GetString(string key, string defaultValue = "")
        {
            string val = GetRawValue(key);
            return string.IsNullOrEmpty(val) ? defaultValue : val;
        }

        private static string GetRawValue(string key)
        {
            using (var conn = DbHelper.GetConnection())
            using (var cmd = new NpgsqlCommand("SELECT param_value FROM system_parameters WHERE param_key = @k", conn))
            {
                cmd.Parameters.AddWithValue("@k", key);
                var res = cmd.ExecuteScalar();
                return res?.ToString();
            }
        }

        // 4. Ekran 23 için Tüm Parametreleri Listeleme
        public static DataTable GetAllParameters()
        {
            var dt = new DataTable();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT param_key AS ""Anahtar"", 
                                      description AS ""Parametre Açıklaması"", 
                                      param_value AS ""Değer"", 
                                      category AS ""Kategori"", 
                                      owner_role AS ""Yetkili Rol"", 
                                      updated_at AS ""Son Güncelleme""
                               FROM system_parameters
                               ORDER BY category, param_key";
                using (var da = new NpgsqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // 5. Rol Yetki Kontrolü + Güncelleme + Denetim Kaydı (Audit Log)
        public static bool UpdateParameter(string key, string newValue, int adminId, string adminSubRole, out string message)
        {
            using (var conn = DbHelper.GetConnection())
            using (var tr = conn.BeginTransaction())
            {
                try
                {
                    string ownerRole = "";
                    string oldValue = "";
                    string dataType = "";

                    using (var checkCmd = new NpgsqlCommand(
                        "SELECT owner_role, param_value, data_type FROM system_parameters WHERE param_key = @k", conn, tr))
                    {
                        checkCmd.Parameters.AddWithValue("@k", key);
                        using (var dr = checkCmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                message = "Parametre bulunamadı.";
                                return false;
                            }
                            ownerRole = dr.GetString(0);
                            oldValue = dr.GetString(1);
                            dataType = dr.GetString(2);
                        }
                    }

                    // Rol Yetki Kontrolü: ANA_ADMIN her şeyi, diğerleri sadece kendi alanını değiştirebilir
                    if (adminSubRole != "ANA_ADMIN" && adminSubRole != ownerRole)
                    {
                        message = $"Yetkisiz işlem! Bu parametreyi yalnızca {ownerRole} veya ANA_ADMIN değiştirebilir.";
                        return false;
                    }

                    // Tip Doğrulaması
                    if (dataType == "INT" && (!int.TryParse(newValue, out int intVal) || intVal < 0))
                    {
                        message = "Bu parametre için geçerli pozitif bir tam sayı girmelisiniz.";
                        return false;
                    }
                    if (dataType == "DECIMAL" && (!decimal.TryParse(newValue.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal decVal) || decVal < 0))
                    {
                        message = "Bu parametre için geçerli pozitif bir ondalık sayı girmelisiniz.";
                        return false;
                    }

                    string normalizedValue = dataType == "DECIMAL" ? newValue.Replace(',', '.') : newValue.Trim();

                    // Parametreyi Güncelle
                    using (var updCmd = new NpgsqlCommand(@"
                        UPDATE system_parameters 
                        SET param_value = @val, updated_by = @uid, updated_at = CURRENT_TIMESTAMP 
                        WHERE param_key = @k", conn, tr))
                    {
                        updCmd.Parameters.AddWithValue("@val", normalizedValue);
                        updCmd.Parameters.AddWithValue("@uid", adminId);
                        updCmd.Parameters.AddWithValue("@k", key);
                        updCmd.ExecuteNonQuery();
                    }

                    // Denetim Kaydına (audit_logs) Yaz
                    using (var logCmd = new NpgsqlCommand(@"
                        INSERT INTO audit_logs (admin_id, admin_sub_role, action_type, target_info, details)
                        VALUES (@aid, @role, 'PARAMETRE_DEGISIKLIGI', @target, @details)", conn, tr))
                    {
                        logCmd.Parameters.AddWithValue("@aid", adminId);
                        logCmd.Parameters.AddWithValue("@role", adminSubRole);
                        logCmd.Parameters.AddWithValue("@target", key);
                        logCmd.Parameters.AddWithValue("@details", $"Eski değer: {oldValue} -> Yeni değer: {normalizedValue}");
                        logCmd.ExecuteNonQuery();
                    }

                    tr.Commit();
                    message = "Parametre güncellendi ve denetim kaydına işlendi. Yalnızca yeni başlayacak işlemlere uygulanacaktır.";
                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    message = "Hata: " + ex.Message;
                    return false;
                }
            }
        }
    }
}