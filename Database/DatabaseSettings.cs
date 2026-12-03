namespace FLOSSLOOP.Database
{
    public class DatabaseSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string Database { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";

        /// <summary>
        /// Load database settings dari environment variables (dari .env file)
        /// </summary>
        public static DatabaseSettings LoadFromEnvironment()
        {
            int port;
            if (!int.TryParse(Baca("DB_PORT", "5432"), out port))
            {
                port = 5432;  // default port PostgreSQL
            }

            DatabaseSettings settings = new DatabaseSettings();
            settings.Host = Baca("DB_HOST", "localhost");
            settings.Port = port;
            settings.Database = Baca("DB_NAME", "FLOSSLOOP_db");
            settings.Username = Baca("DB_USERNAME", "postgres");
            settings.Password = Baca("DB_PASSWORD", "Dias020905");
            return settings;
        }

        /// <summary>Buat objek DatabaseConnection dari pengaturan ini.</summary>
        public DatabaseConnection BuatKoneksi()
        {
            return new DatabaseConnection(Host, Port, Database, Username, Password);
        }

        private static string Baca(string nama, string bawaan)
        {
            string? nilai = Environment.GetEnvironmentVariable(nama);
            if (nilai == null)
            {
                return bawaan;
            }
            return nilai;
        }
    }
}
