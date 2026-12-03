using System.Globalization;
using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using FLOSSLOOP.Repositories;

namespace FLOSSLOOP.Controllers
{
    public class HasilPanenController
    {
        private readonly HasilPanenRepository _repo;

        public HasilPanenController()
        {
            _repo = new HasilPanenRepository(DatabaseSettings.LoadFromEnvironment().BuatKoneksi());
        }

        public List<HasilPanen> GetAll(User user)
        {
            if (!user.CanAccess("View_Panen"))
                throw new UnauthorizedAccessException("Anda tidak berhak melihat data hasil panen.");

            return _repo.GetAll();
        }

        /// <summary>Distribusi (kg) = Berat Panen - Food Loss. Bernilai 0 jika input belum valid.</summary>
        public decimal HitungDistribusi(string beratPanenTeks, string foodLossTeks)
        {
            decimal panen;
            decimal loss;
            if (UbahKeAngka(beratPanenTeks, out panen) &&
                UbahKeAngka(foodLossTeks, out loss) &&
                loss >= 0 && loss <= panen)
            {
                return panen - loss;
            }
            return 0;
        }

        public decimal GetHargaAcuan(string komoditas)
        {
            return HasilPanen.HargaAcuan(komoditas);
        }

        public int Simpan(User user, DateTime tanggal, string komoditas, string lokasi,
            string beratPanenTeks, string foodLossTeks, string penyebabLoss = "", string hargaPerKgTeks = "0")
        {
            // Pemilik hanya View_, Pegawai boleh CRUD_ (lihat Models/Users.cs)
            if (!user.CanAccess("CRUD_Panen"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan menyimpan data panen.");

            HasilPanen h = BuatDanValidasi(tanggal, komoditas, lokasi, beratPanenTeks, foodLossTeks, penyebabLoss, hargaPerKgTeks);
            h.CreatedBy = user.Id;
            return _repo.Insert(h);
        }

        public void Ubah(User user, int id, DateTime tanggal, string komoditas, string lokasi,
            string beratPanenTeks, string foodLossTeks, string penyebabLoss = "", string hargaPerKgTeks = "0")
        {
            if (!user.CanAccess("CRUD_Panen"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan mengubah data panen.");
            if (id <= 0)
                throw new ArgumentException("Pilih data hasil panen yang ingin diubah terlebih dahulu.");

            HasilPanen h = BuatDanValidasi(tanggal, komoditas, lokasi, beratPanenTeks, foodLossTeks, penyebabLoss, hargaPerKgTeks);
            h.Id = id;
            _repo.Update(h);
        }

        public void Hapus(User user, int id)
        {
            if (!user.CanAccess("CRUD_Panen"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan menghapus data panen.");
            if (id <= 0)
                throw new ArgumentException("Pilih data hasil panen yang ingin dihapus terlebih dahulu.");

            _repo.Delete(id);
        }

        private static HasilPanen BuatDanValidasi(DateTime tanggal, string komoditas, string lokasi,
            string beratPanenTeks, string foodLossTeks, string penyebabLoss, string hargaPerKgTeks)
        {
            decimal beratPanen;
            if (!UbahKeAngka(beratPanenTeks, out beratPanen))
                throw new ArgumentException("Berat panen harus berupa angka.");
            decimal foodLoss;
            if (!UbahKeAngka(foodLossTeks, out foodLoss))
                throw new ArgumentException("Food loss harus berupa angka.");
            decimal hargaPerKg = 0;
            if (!string.IsNullOrWhiteSpace(hargaPerKgTeks))
            {
                if (!UbahKeRupiah(hargaPerKgTeks, out hargaPerKg))
                    throw new ArgumentException("Harga per kg harus berupa angka.");
                if (hargaPerKg < 0)
                    throw new ArgumentException("Harga per kg tidak boleh negatif.");
            }
            if (string.IsNullOrWhiteSpace(komoditas))
                throw new ArgumentException("Pilih jenis komoditas terlebih dahulu.");
            if (string.IsNullOrWhiteSpace(lokasi))
                throw new ArgumentException("Lokasi/Blok lahan wajib diisi.");

            string penyebab = string.IsNullOrWhiteSpace(penyebabLoss) || penyebabLoss == "Tidak Ada"
                ? ""
                : penyebabLoss.Trim();
            if (foodLoss > 0 && string.IsNullOrEmpty(penyebab))
                throw new ArgumentException("Pilih penyebab food loss terlebih dahulu.");
            if (foodLoss == 0)
                penyebab = "";

            HasilPanen h = new HasilPanen();
            h.Tanggal = tanggal.Date;
            h.Komoditas = Komoditas.DariNama(komoditas);
            h.Lokasi = lokasi.Trim();
            h.BeratPanen = beratPanen;     // property menolak nilai 0 atau negatif
            h.FoodLossKg = foodLoss;       // property menolak nilai negatif
            h.PenyebabLoss = penyebab;
            h.HargaPerKg = hargaPerKg > 0 ? hargaPerKg : HasilPanen.HargaAcuan(komoditas);
            if (h.FoodLossKg > h.BeratPanen)
                throw new ArgumentException("Food loss tidak boleh melebihi berat panen.");

            return h;
        }

        /// <summary>Menerima "60", "60.5" maupun "60,5".</summary>
        private static bool UbahKeAngka(string teks, out decimal hasil)
        {
            string bersih = teks.Trim().Replace(',', '.');
            return decimal.TryParse(bersih, NumberStyles.Number, CultureInfo.InvariantCulture, out hasil);
        }

        /// <summary>Menerima format angka atau Rupiah seperti "12000", "12.000", "12,000", atau "Rp 12.000".</summary>
        private static bool UbahKeRupiah(string teks, out decimal hasil)
        {
            string bersih = teks.Trim().Replace("Rp", "", StringComparison.OrdinalIgnoreCase).Trim();
            if (System.Text.RegularExpressions.Regex.IsMatch(bersih, @"^-?\d{1,3}(\.\d{3})+$"))
                bersih = bersih.Replace(".", "");
            else if (System.Text.RegularExpressions.Regex.IsMatch(bersih, @"^-?\d{1,3}(,\d{3})+$"))
                bersih = bersih.Replace(",", "");
            else
                bersih = bersih.Replace(',', '.');

            return decimal.TryParse(bersih, NumberStyles.Number, CultureInfo.InvariantCulture, out hasil);
        }
    }
}
