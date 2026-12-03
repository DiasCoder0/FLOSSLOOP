using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using FLOSSLOOP.Repositories;

namespace FLOSSLOOP.Controllers
{
    /// <summary>
    /// Controller untuk laporan hasil panen (MVC: bagian yang mengatur akses
    /// dan menyiapkan data sebelum dikirim ke View).
    /// </summary>
    public class LaporanController
    {
        private readonly HasilPanenRepository _repo;

        public LaporanController()
        {
            _repo = new HasilPanenRepository(DatabaseSettings.LoadFromEnvironment().BuatKoneksi());
        }

        /// <summary>
        /// Ambil rekap hasil panen tanpa filter.
        /// </summary>
        public List<LaporanPanen> GetRekap(User user)
        {
            return GetRekap(user, new DateTime(2000, 1, 1), DateTime.Today.AddYears(10), true, "");
        }

        /// <summary>
        /// Ambil daftar komoditas unik untuk mengisi ComboBox filter.
        /// </summary>
        public List<string> GetKomoditas(User user)
        {
            if (!user.CanAccess("View_Laporan"))
                throw new UnauthorizedAccessException(
                    "Role " + user.Role + " tidak berhak melihat laporan hasil panen.");

            return _repo.GetKomoditas();
        }

        /// <summary>
        /// Ambil rekap hasil panen dengan filter rentang tanggal dan jenis komoditas.
        /// Hanya role yang punya izin View_Laporan yang boleh memanggil ini.
        /// </summary>
        public List<LaporanPanen> GetRekap(User user, DateTime dari, DateTime sampai, bool semuaKomoditas, string komoditas)
        {
            if (!user.CanAccess("View_Laporan"))
                throw new UnauthorizedAccessException(
                    "Role " + user.Role + " tidak berhak melihat laporan hasil panen.");

            if (dari > sampai)
                throw new ArgumentException("Tanggal mulai tidak boleh setelah tanggal akhir.");

            return _repo.GetRekap(dari, sampai, semuaKomoditas, komoditas);
        }

        public string GetRekomendasiKomoditas(LaporanPanen rekap)
        {
            return RekomendasiEngine.EvaluasiKomoditas(rekap);
        }
    }
}
