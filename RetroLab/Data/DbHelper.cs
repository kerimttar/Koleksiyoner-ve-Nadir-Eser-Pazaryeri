using Npgsql;

namespace RetroLab.Data
{
    public static class DbHelper
    {
        // PostgreSQL şifreni buraya yaz
        private static readonly string ConnectionString =
            "Host=localhost;Port=5432;Database=retrolab;Username=postgres;Password=41993149000";

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}