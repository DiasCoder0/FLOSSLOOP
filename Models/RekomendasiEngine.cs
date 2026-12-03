using System;

namespace FLOSSLOOP.Models
{
    /// <summary>
    /// Mesin rekomendasi berbasis aturan (Rule-Based Decision Support System)
    /// untuk menentukan prioritas penanganan dan saran alokasi food loss.
    /// </summary>
    public static class RekomendasiEngine
    {
        /// <summary>
        /// Menghasilkan rekomendasi tindakan penanganan untuk satu komoditas pada Laporan.
        /// Menggabungkan aturan ambang batas susut, penyebab dominan, dan sisa alokasi.
        /// </summary>
        public static string EvaluasiKomoditas(LaporanPanen r)
        {
            if (r == null) throw new ArgumentNullException(nameof(r));

            if (r.TotalFoodLoss <= 0)
                return "[AMAN] Tidak ada susut. Pertahankan SOP panen.";

            string level = r.PersenSusut >= 15m
                ? "[KRITIS]"
                : (r.PersenSusut >= 10m ? "[PERHATIAN]" : "[AMAN]");

            string penyebab = r.PenyebabDominan;
            string aksi;
            if (penyebab.StartsWith("Hama/Penyakit", StringComparison.OrdinalIgnoreCase))
                aksi = "Perkuat pengendalian hama & cek sanitasi blok.";
            else if (penyebab.StartsWith("Memar Pascapanen", StringComparison.OrdinalIgnoreCase))
                aksi = "Gunakan wadah bersekat/bantalan & perbaiki teknik angkut.";
            else if (penyebab.StartsWith("Sortasi/Ukuran", StringComparison.OrdinalIgnoreCase))
                aksi = "Evaluasi pemupukan & salurkan grade B ke olahan.";
            else if (penyebab.StartsWith("Penyimpanan/Busuk", StringComparison.OrdinalIgnoreCase))
                aksi = "Percepat rotasi stok, cek ventilasi & suhu gudang.";
            else if (penyebab.StartsWith("Telat Distribusi", StringComparison.OrdinalIgnoreCase))
                aksi = "Jadwalkan angkut lebih awal & tambah mitra serapan cepat.";
            else
                aksi = "Pantau tren susut dan catat penyebab di setiap panen.";

            if (r.TotalSisaFoodLoss > 0)
                aksi += $" Alokasikan sisa {r.TotalSisaFoodLoss:F1} kg.";

            return $"{level} {aksi}";
        }

        /// <summary>
        /// Memberikan saran rasio Kompos, Pakan, POC, dan Ecoenzyme (%) berdasarkan penyebab food loss dan kategori komoditas.
        /// </summary>
        public static (decimal PersenKompos, decimal PersenPakan, decimal PersenPoc, decimal PersenEcoenzyme, string Alasan) SaranAlokasi(HasilPanen h)
        {
            if (h == null) throw new ArgumentNullException(nameof(h));

            string penyebab = h.PenyebabLoss.Trim();
            if (penyebab.Equals("Hama/Penyakit", StringComparison.OrdinalIgnoreCase) ||
                penyebab.Equals("Penyimpanan/Busuk", StringComparison.OrdinalIgnoreCase))
            {
                return (100m, 0m, 0m, 0m, "Bahan terindikasi hama/busuk tidak aman untuk pakan; olah 100% jadi kompos.");
            }

            if (h.Komoditas != null)
            {
                var (pKompos, pPakan, pPoc, pEco) = h.Komoditas.RekomendasiAlokasi();
                return (pKompos, pPakan, pPoc, pEco,
                    $"Kategori {h.Komoditas.Kategori} ({h.Komoditas.Nama}): {pKompos:F0}% Kompos, {pPakan:F0}% Pakan, {pPoc:F0}% POC, {pEco:F0}% Ecoenzyme.");
            }

            return (50m, 20m, 20m, 10m, "Komposisi standar: 50% Kompos, 20% Pakan, 20% POC, 10% Ecoenzyme.");
        }
    }
}
