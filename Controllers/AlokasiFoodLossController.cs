using System;
using System.Collections.Generic;
using System.Globalization;
using FLOSSLOOP.Database;
using FLOSSLOOP.Models;
using FLOSSLOOP.Repositories;

namespace FLOSSLOOP.Controllers
{
    public class AlokasiFoodLossController
    {
        private readonly HasilPanenRepository _repo;

        public AlokasiFoodLossController()
        {
            _repo = new HasilPanenRepository(DatabaseSettings.LoadFromEnvironment().BuatKoneksi());
        }

        public List<HasilPanen> GetDaftarFoodLoss(User user)
        {
            if (!user.CanAccess("View_Alokasi"))
                throw new UnauthorizedAccessException("Anda tidak berhak melihat data alokasi food loss.");

            List<HasilPanen> semua = _repo.GetAll();
            List<HasilPanen> hasil = new List<HasilPanen>();
            foreach (HasilPanen h in semua)
            {
                if (h.FoodLossKg > 0)
                {
                    hasil.Add(h);
                }
            }
            return hasil;
        }

        /// <summary>Hitung preview berat kompos, pakan, POC, ecoenzyme, dan sisa secara real-time saat pengguna mengetik persentase.</summary>
        public bool HitungPreview(decimal foodLossKg, string persenKomposTeks, string persenPakanTeks,
            string persenPocTeks, string persenEcoenzymeTeks,
            out decimal komposKg, out decimal pakanKg, out decimal pocKg, out decimal ecoenzymeKg,
            out decimal sisaKg, out decimal totalPersen)
        {
            bool okKompos = UbahKeAngka(persenKomposTeks, out decimal pKompos);
            bool okPakan = UbahKeAngka(persenPakanTeks, out decimal pPakan);
            bool okPoc = UbahKeAngka(persenPocTeks, out decimal pPoc);
            bool okEcoenzyme = UbahKeAngka(persenEcoenzymeTeks, out decimal pEcoenzyme);

            if (okKompos && okPakan && okPoc && okEcoenzyme)
            {
                totalPersen = pKompos + pPakan + pPoc + pEcoenzyme;
                if (pKompos >= 0 && pPakan >= 0 && pPoc >= 0 && pEcoenzyme >= 0 && totalPersen <= 100)
                {
                    decimal sisa = foodLossKg;
                    komposKg = HitungBagianTerbatas(foodLossKg, pKompos, ref sisa);
                    pakanKg = HitungBagianTerbatas(foodLossKg, pPakan, ref sisa);
                    pocKg = HitungBagianTerbatas(foodLossKg, pPoc, ref sisa);
                    ecoenzymeKg = HitungBagianTerbatas(foodLossKg, pEcoenzyme, ref sisa);
                    sisaKg = Math.Max(0, sisa);
                    return true;
                }
            }
            else
            {
                totalPersen = 0;
            }

            komposKg = 0;
            pakanKg = 0;
            pocKg = 0;
            ecoenzymeKg = 0;
            sisaKg = foodLossKg;
            return false;
        }

        public void SimpanAlokasi(User user, int panenId, string persenKomposTeks, string persenPakanTeks,
            string persenPocTeks, string persenEcoenzymeTeks)
        {
            if (!user.CanAccess("CRUD_Alokasi"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan mengubah alokasi food loss.");
            if (panenId <= 0)
                throw new ArgumentException("Pilih data hasil panen pada tabel terlebih dahulu.");

            if (!UbahKeAngka(persenKomposTeks, out decimal persenKompos))
                throw new ArgumentException("Persentase pupuk kompos harus berupa angka.");
            if (!UbahKeAngka(persenPakanTeks, out decimal persenPakan))
                throw new ArgumentException("Persentase pakan ternak harus berupa angka.");
            if (!UbahKeAngka(persenPocTeks, out decimal persenPoc))
                throw new ArgumentException("Persentase pupuk organik cair harus berupa angka.");
            if (!UbahKeAngka(persenEcoenzymeTeks, out decimal persenEcoenzyme))
                throw new ArgumentException("Persentase ecoenzyme harus berupa angka.");

            HasilPanen? h = _repo.GetById(panenId);
            if (h == null)
                throw new InvalidOperationException("Data hasil panen tidak ditemukan.");
            if (h.FoodLossKg <= 0)
                throw new ArgumentException("Data panen ini tidak memiliki food loss untuk dialokasikan.");

            h.AturAlokasi(persenKompos, persenPakan, persenPoc, persenEcoenzyme);
            _repo.UpdateAlokasi(h.Id, h.AlokasiKomposKg, h.AlokasiPakanKg, h.AlokasiPocKg, h.AlokasiEcoenzymeKg);
        }

        public void ResetAlokasi(User user, int panenId)
        {
            if (!user.CanAccess("CRUD_Alokasi"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan mengubah alokasi food loss.");
            if (panenId <= 0)
                throw new ArgumentException("Pilih data hasil panen pada tabel terlebih dahulu.");

            _repo.UpdateAlokasi(panenId, 0m, 0m, 0m, 0m);
        }

        public (decimal PersenKompos, decimal PersenPakan, decimal PersenPoc, decimal PersenEcoenzyme, string Alasan) GetSaranAlokasi(HasilPanen h)
        {
            return RekomendasiEngine.SaranAlokasi(h);
        }

        private static decimal HitungBagianTerbatas(decimal foodLossKg, decimal persen, ref decimal sisa)
        {
            decimal hasil = Math.Round(foodLossKg * persen / 100m, 2);
            if (hasil > sisa)
            {
                hasil = Math.Max(0, sisa);
            }
            sisa -= hasil;
            return hasil;
        }

        /// <summary>Menerima "60", "60.5", "60,5", serta string kosong sebagai 0.</summary>
        private static bool UbahKeAngka(string teks, out decimal hasil)
        {
            string bersih = teks.Trim().Replace(',', '.');
            if (string.IsNullOrEmpty(bersih))
            {
                hasil = 0;
                return true;
            }
            return decimal.TryParse(bersih, NumberStyles.Number, CultureInfo.InvariantCulture, out hasil);
        }
    }
}
