using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using Npgsql;
using NpgsqlTypes;

namespace FLOSSLOOP.Repositories
{
    public class HasilPanenRepository
    {
        private readonly DatabaseConnection _db;
        private static bool _kolomAlokasiSiap = false;

        // Koneksi dikirim dari luar lewat constructor
        public HasilPanenRepository(DatabaseConnection db)
        {
            _db = db;
        }

        private static void PastikanKolomAlokasi(NpgsqlConnection conn)
        {
            if (_kolomAlokasiSiap) return;
            const string alter = @"ALTER TABLE public.hasil_panen
                                       ADD COLUMN IF NOT EXISTS alokasi_kompos_kg    NUMERIC(10,2) NOT NULL DEFAULT 0,
                                       ADD COLUMN IF NOT EXISTS alokasi_pakan_kg     NUMERIC(10,2) NOT NULL DEFAULT 0,
                                       ADD COLUMN IF NOT EXISTS alokasi_poc_kg       NUMERIC(10,2) NOT NULL DEFAULT 0,
                                       ADD COLUMN IF NOT EXISTS alokasi_ecoenzyme_kg NUMERIC(10,2) NOT NULL DEFAULT 0,
                                       ADD COLUMN IF NOT EXISTS penyebab_loss        VARCHAR(80)   NOT NULL DEFAULT '',
                                       ADD COLUMN IF NOT EXISTS harga_per_kg         NUMERIC(12,2) NOT NULL DEFAULT 0;";
            using var cmd = new NpgsqlCommand(alter, conn);
            cmd.ExecuteNonQuery();
            _kolomAlokasiSiap = true;
        }

        private static HasilPanen BacaBaris(NpgsqlDataReader reader)
        {
            HasilPanen h = new HasilPanen();
            h.Id = reader.GetInt32(0);
            h.Tanggal = reader.GetDateTime(1);
            h.Komoditas = Komoditas.DariNama(reader.GetString(2));
            h.Lokasi = reader.GetString(3);
            h.BeratPanen = reader.GetDecimal(4);
            h.FoodLossKg = reader.GetDecimal(5);
            if (!reader.IsDBNull(6))
            {
                h.CreatedBy = reader.GetInt32(6);
            }
            h.AlokasiKomposKg = reader.GetDecimal(7);
            h.AlokasiPakanKg = reader.GetDecimal(8);
            h.AlokasiPocKg = reader.GetDecimal(9);
            h.AlokasiEcoenzymeKg = reader.GetDecimal(10);
            h.PenyebabLoss = reader.GetString(11);
            h.HargaPerKg = reader.GetDecimal(12);
            return h;
        }

        public List<HasilPanen> GetAll()
        {
            List<HasilPanen> hasil = new List<HasilPanen>();

            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"SELECT id, tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by,
                                          alokasi_kompos_kg, alokasi_pakan_kg, alokasi_poc_kg, alokasi_ecoenzyme_kg,
                                          penyebab_loss, harga_per_kg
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

        public HasilPanen? GetById(int id)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"SELECT id, tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by,
                                          alokasi_kompos_kg, alokasi_pakan_kg, alokasi_poc_kg, alokasi_ecoenzyme_kg,
                                          penyebab_loss, harga_per_kg
                                   FROM hasil_panen
                                   WHERE id = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return BacaBaris(reader);
        }

        public int Insert(HasilPanen h)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"INSERT INTO hasil_panen
                                       (tanggal, komoditas, lokasi, berat_panen, food_loss_kg, penyebab_loss, harga_per_kg, created_by)
                                   VALUES (@tgl, @kom, @lok, @panen, @loss, @penyebab, @harga, @by)
                                   RETURNING id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("tgl", NpgsqlDbType.Date, h.Tanggal.Date);
            cmd.Parameters.AddWithValue("kom", h.Komoditas?.Nama ?? throw new InvalidOperationException("Komoditas wajib diisi."));
            cmd.Parameters.AddWithValue("lok", h.Lokasi);
            cmd.Parameters.AddWithValue("panen", h.BeratPanen);
            cmd.Parameters.AddWithValue("loss", h.FoodLossKg);
            cmd.Parameters.AddWithValue("penyebab", h.PenyebabLoss);
            cmd.Parameters.AddWithValue("harga", h.HargaPerKg);
            if (h.CreatedBy == null)
            {
                cmd.Parameters.AddWithValue("by", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("by", h.CreatedBy.Value);
            }
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(HasilPanen h)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"UPDATE hasil_panen
                                   SET tanggal = @tgl,
                                       komoditas = @kom,
                                       lokasi = @lok,
                                       berat_panen = @panen,
                                       food_loss_kg = @loss,
                                       penyebab_loss = @penyebab,
                                       harga_per_kg = @harga,
                                       alokasi_kompos_kg    = CASE WHEN alokasi_kompos_kg + alokasi_pakan_kg + alokasi_poc_kg + alokasi_ecoenzyme_kg > @loss THEN 0 ELSE alokasi_kompos_kg END,
                                       alokasi_pakan_kg     = CASE WHEN alokasi_kompos_kg + alokasi_pakan_kg + alokasi_poc_kg + alokasi_ecoenzyme_kg > @loss THEN 0 ELSE alokasi_pakan_kg END,
                                       alokasi_poc_kg       = CASE WHEN alokasi_kompos_kg + alokasi_pakan_kg + alokasi_poc_kg + alokasi_ecoenzyme_kg > @loss THEN 0 ELSE alokasi_poc_kg END,
                                       alokasi_ecoenzyme_kg = CASE WHEN alokasi_kompos_kg + alokasi_pakan_kg + alokasi_poc_kg + alokasi_ecoenzyme_kg > @loss THEN 0 ELSE alokasi_ecoenzyme_kg END
                                   WHERE id = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("tgl", NpgsqlDbType.Date, h.Tanggal.Date);
            cmd.Parameters.AddWithValue("kom", h.Komoditas?.Nama ?? throw new InvalidOperationException("Komoditas wajib diisi."));
            cmd.Parameters.AddWithValue("lok", h.Lokasi);
            cmd.Parameters.AddWithValue("panen", h.BeratPanen);
            cmd.Parameters.AddWithValue("loss", h.FoodLossKg);
            cmd.Parameters.AddWithValue("penyebab", h.PenyebabLoss);
            cmd.Parameters.AddWithValue("harga", h.HargaPerKg);
            cmd.Parameters.AddWithValue("id", h.Id);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Data hasil panen tidak ditemukan.");
            }
        }

        public void UpdateAlokasi(int id, decimal alokasiKomposKg, decimal alokasiPakanKg,
            decimal alokasiPocKg, decimal alokasiEcoenzymeKg)
        {
            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"UPDATE hasil_panen
                                   SET alokasi_kompos_kg = @kompos,
                                       alokasi_pakan_kg = @pakan,
                                       alokasi_poc_kg = @poc,
                                       alokasi_ecoenzyme_kg = @ecoenzyme
                                   WHERE id = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("kompos", alokasiKomposKg);
            cmd.Parameters.AddWithValue("pakan", alokasiPakanKg);
            cmd.Parameters.AddWithValue("poc", alokasiPocKg);
            cmd.Parameters.AddWithValue("ecoenzyme", alokasiEcoenzymeKg);
            cmd.Parameters.AddWithValue("id", id);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Data hasil panen tidak ditemukan.");
            }
        }

        public void Delete(int id)
        {
            using var conn = _db.CreateConnection();
            conn.Open();

            const string query = "DELETE FROM hasil_panen WHERE id = @id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("id", id);

            if (cmd.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException("Data hasil panen tidak ditemukan.");
            }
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
            List<string> daftar = new List<string>();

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
            Dictionary<string, LaporanPanen> grup = new Dictionary<string, LaporanPanen>();
            List<string> urutan = new List<string>();

            using var conn = _db.CreateConnection();
            conn.Open();
            PastikanKolomAlokasi(conn);

            const string query = @"SELECT id, tanggal, komoditas, lokasi, berat_panen, food_loss_kg, created_by,
                                          alokasi_kompos_kg, alokasi_pakan_kg, alokasi_poc_kg, alokasi_ecoenzyme_kg,
                                          penyebab_loss, harga_per_kg
                                   FROM hasil_panen
                                   WHERE tanggal >= @dari
                                     AND tanggal <= @sampai
                                     AND (@semua OR komoditas = @kom)
                                   ORDER BY komoditas, tanggal, id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("dari", NpgsqlDbType.Date, dari.Date);
            cmd.Parameters.AddWithValue("sampai", NpgsqlDbType.Date, sampai.Date);
            cmd.Parameters.AddWithValue("semua", NpgsqlDbType.Boolean, semuaKomoditas);
            cmd.Parameters.AddWithValue("kom", komoditas);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                HasilPanen h = BacaBaris(reader);
                string namaKomoditas = h.Komoditas?.Nama ?? "";

                if (!grup.ContainsKey(namaKomoditas))
                {
                    grup[namaKomoditas] = new LaporanPanen();
                    urutan.Add(namaKomoditas);
                }

                grup[namaKomoditas].Tambah(h);
            }

            List<LaporanPanen> rekap = new List<LaporanPanen>();
            foreach (string namaKomoditas in urutan)
                rekap.Add(grup[namaKomoditas]);

            return rekap;
        }
    }
}
