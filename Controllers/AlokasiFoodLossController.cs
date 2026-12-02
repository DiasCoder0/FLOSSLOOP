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

        /// <summary>Hitung preview berat kompos, pakan, dan sisa secara real-time saat pengguna mengetik persentase.</summary>
        public bool HitungPreview(decimal foodLossKg, string persenKomposTeks, string persenPakanTeks,
            out decimal komposKg, out decimal pakanKg, out decimal sisaKg, out decimal totalPersen)
        {
            decimal pKompos;
            decimal pPakan;
            bool okKompos = UbahKeAngka(persenKomposTeks, out pKompos);
            bool okPakan = UbahKeAngka(persenPakanTeks, out pPakan);

            if (okKompos && okPakan)
            {
                totalPersen = pKompos + pPakan;
                if (pKompos >= 0 && pPakan >= 0 && totalPersen <= 100)
                {
                    komposKg = Math.Round(foodLossKg * pKompos / 100m, 2);
                    pakanKg = Math.Round(foodLossKg * pPakan / 100m, 2);
                    if (komposKg + pakanKg > foodLossKg)
                    {
                        pakanKg = Math.Max(0, foodLossKg - komposKg);
                    }
                    sisaKg = Math.Max(0, foodLossKg - komposKg - pakanKg);
                    return true;
                }
            }
            else
            {
                totalPersen = 0;
            }

            komposKg = 0;
            pakanKg = 0;
            sisaKg = foodLossKg;
            return false;
        }

        public void SimpanAlokasi(User user, int panenId, string persenKomposTeks, string persenPakanTeks)
        {
            if (!user.CanAccess("CRUD_Alokasi"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan mengubah alokasi food loss.");
            if (panenId <= 0)
                throw new ArgumentException("Pilih data hasil panen pada tabel terlebih dahulu.");

            decimal persenKompos;
            if (!UbahKeAngka(persenKomposTeks, out persenKompos))
                throw new ArgumentException("Persentase pupuk kompos harus berupa angka.");

            decimal persenPakan;
            if (!UbahKeAngka(persenPakanTeks, out persenPakan))
                throw new ArgumentException("Persentase pakan ternak harus berupa angka.");

            HasilPanen? h = _repo.GetById(panenId);
            if (h == null)
                throw new InvalidOperationException("Data hasil panen tidak ditemukan.");
            if (h.FoodLossKg <= 0)
                throw new ArgumentException("Data panen ini tidak memiliki food loss untuk dialokasikan.");

            h.AturAlokasi(persenKompos, persenPakan);
            _repo.UpdateAlokasi(h.Id, h.AlokasiKomposKg, h.AlokasiPakanKg);
        }

        public void ResetAlokasi(User user, int panenId)
        {
            if (!user.CanAccess("CRUD_Alokasi"))
                throw new UnauthorizedAccessException("Role " + user.Role + " tidak diizinkan mengubah alokasi food loss.");
            if (panenId <= 0)
                throw new ArgumentException("Pilih data hasil panen pada tabel terlebih dahulu.");

            _repo.UpdateAlokasi(panenId, 0m, 0m);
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
