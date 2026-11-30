using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using Npgsql;
using NpgsqlTypes;

namespace FLOSSLOOP.Repositories
{
    public class HasilPanenRepository
    {
        private readonly DatabaseConnection _db;

        public HasilPanenRepository()
        {
            // Konfigurasi database dibaca dari .env (sama seperti UserRepository)
            var s = DatabaseSettings.LoadFromEnvironment();
            _db = new DatabaseConnection(s.Host, s.Port, s.Database, s.Username, s.Password);
        }

        private static HasilPanen BacaBaris(NpgsqlDataReader reader)
        {
            return new HasilPanen
            {
                Id = reader.GetInt32(0),
                Tanggal = reader.GetDateTime(1),
                Komoditas = reader.GetString(2),
                Lokasi = reader.GetString(3),
                BeratPanen = reader.GetDecimal(4),
                FoodLossKg = reader.GetDecimal(5),
                CreatedBy = reader.IsDBNull(6) ? null : reader.GetInt32(6)
            };
        }

        public List<HasilPanen> GetAll()
        {
            var hasil = new List<HasilPanen>();

            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = @"SELECT id, tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by
                                   FROM hasil_panen
                                   ORDER BY tanggal, id";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                hasil.Add(BacaBaris(reader));
            }

            return hasil;
        }

        public void Insert(HasilPanen h)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = @"INSERT INTO hasil_panen
                                       (tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by)
                                   VALUES (@tgl, @kom, @lok, @panen, @loss, @by)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("tgl", NpgsqlDbType.Date, h.Tanggal.Date);
            cmd.Parameters.AddWithValue("kom", h.Komoditas);
            cmd.Parameters.AddWithValue("lok", h.Lokasi);
            cmd.Parameters.AddWithValue("panen", h.BeratPanen);
            cmd.Parameters.AddWithValue("loss", h.FoodLossKg);
            cmd.Parameters.AddWithValue("by", (object?)h.CreatedBy ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Rekap seluruh hasil panen (tanpa filter).
        /// Ini overloading: memanggil versi berfilter dengan rentang tanggap lebar.
        /// </summary>
        public List<LaporanPanen> GetRekap()
        {
            return GetRekap(new DateTime(2000, 1, 1), DateTime.Today.AddYears(10), true, "");
        }

        /// <summary>
        /// Ambil daftar komoditas unik dari database untuk mengisi ComboBox filter.
        /// </summary>
        public List<string> GetKomoditas()
        {
            var daftar = new List<string>();

            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = "SELECT DISTINCT komoditas FROM hasil_panen ORDER BY komoditas";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                daftar.Add(reader.GetString(0));

            return daftar;
        }

        /// <summary>
        /// Rekap hasil panen dengan filter rentang tanggal dan jenis komoditas.
        /// Baris HasilPanen dibaca satu per satu, lalu dikelompokkan di C#
        /// memakai Dictionary dan dimasukkan ke LaporanPanen lewat Tambah().
        /// Ini yang membuat relasi Aggregation antara LaporanPanen dan HasilPanen.
        /// Jika semuaKomoditas = true maka filter komoditas diabaikan.
        /// </summary>
        public List<LaporanPanen> GetRekap(DateTime dari, DateTime sampai, bool semuaKomoditas, string komoditas)
        {
            var grup = new Dictionary<string, LaporanPanen>();
            var urutan = new List<string>();

            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = @"SELECT id, tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by
                                   FROM hasil_panen
                                   WHERE tanggal >= @dari
                                     AND tanggal <= @sampai
                                     AND (@semua OR komoditas = @kom)
                                   ORDER BY komoditas, tanggal, id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("dari", NpgsqlDbType.Date, dari.Date);
            cmd.Parameters.AddWithValue("sampai", NpgsqlDbType.Date, sampai.Date);
            cmd.Parameters.AddWithValue("semua", NpgsqlDbType.Boolean, semuaKomoditas);
            cmd.Parameters.AddWithValue("kom", komoditas ?? "");
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                HasilPanen h = BacaBaris(reader);

                if (!grup.ContainsKey(h.Komoditas))
                {
                    grup[h.Komoditas] = new LaporanPanen();
                    urutan.Add(h.Komoditas);
                }

                grup[h.Komoditas].Tambah(h);
            }

            var rekap = new List<LaporanPanen>();
            foreach (string namaKomoditas in urutan)
                rekap.Add(grup[namaKomoditas]);

            return rekap;
        }
    }
}
