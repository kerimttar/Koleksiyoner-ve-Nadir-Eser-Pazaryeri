using System;
using System.Configuration;
using Npgsql;

namespace RetroLab.Data
{
    public static class DbHelper
    {
        private static readonly string DefaultConnectionString =
            "Host=localhost;Port=5432;Database=retrolab;Username=postgres;Password=41993149000";

        private static string GetConnectionString()
        {
            string envConn = Environment.GetEnvironmentVariable("RETROLAB_DB_CONN");
            if (!string.IsNullOrWhiteSpace(envConn))
                return envConn;

            var configSetting = ConfigurationManager.ConnectionStrings["RetroLabDb"];
            if (configSetting != null && !string.IsNullOrWhiteSpace(configSetting.ConnectionString))
                return configSetting.ConnectionString;

            return DefaultConnectionString;
        }

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(GetConnectionString());
            conn.Open();
            return conn;
        }
    }
}