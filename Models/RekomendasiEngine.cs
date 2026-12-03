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
        /// Memberikan saran rasio Kompos (%) vs Pakan (%) berdasarkan penyebab food loss dan jenis komoditas.
        /// </summary>
        public static (decimal PersenKompos, decimal PersenPakan, string Alasan) SaranAlokasi(HasilPanen h)
        {
            if (h == null) throw new ArgumentNullException(nameof(h));

            string penyebab = h.PenyebabLoss.Trim();
            if (penyebab.Equals("Hama/Penyakit", StringComparison.OrdinalIgnoreCase) ||
                penyebab.Equals("Penyimpanan/Busuk", StringComparison.OrdinalIgnoreCase))
            {
                return (100m, 0m, "Bahan terindikasi hama/busuk tidak aman untuk pakan ternak; olah 100% jadi kompos.");
            }

            string namaKom = (h.Komoditas?.Nama ?? "").Trim();
            string kom = namaKom.ToLowerInvariant();
            string kategori = (h.Komoditas?.Kategori ?? "").Trim().ToLowerInvariant();
            if (kom == "bayam" || kom == "kangkung" || kom == "sawi" || kategori.Contains("daun"))
            {
                return (40m, 60m, $"Sayuran daun ({namaKom}) segar bernilai tinggi untuk pakan ternak (40% kompos, 60% pakan).");
            }

            if (kom == "tomat" || kom == "cabai" || kom == "wortel" || kategori.Contains("buah") || kategori.Contains("umbi"))
            {
                return (70m, 30m, $"Komoditas {namaKom} berkadar air/biji tinggi lebih optimal diolah jadi kompos (70% kompos, 30% pakan).");
            }

            return (60m, 40m, "Komposisi seimbang standar untuk sisa panen layak olah (60% kompos, 40% pakan).");
        }
    }
}
