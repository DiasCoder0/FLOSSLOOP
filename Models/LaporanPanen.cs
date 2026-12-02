using System;
using System.Collections.Generic;

namespace FLOSSLOOP.Models
{
    /// <summary>
    /// Satu baris rekap laporan hasil panen untuk satu komoditas.
    /// Relasi Aggregation: LaporanPanen memuat kumpulan objek HasilPanen,
    /// tetapi HasilPanen tetap bisa hidup sendiri tanpa laporan.
    /// </summary>
    public class LaporanPanen
    {
        private readonly List<HasilPanen> _data = new List<HasilPanen>();
        private decimal _totalPanen;
        private decimal _totalFoodLoss;
        private decimal _totalKompos;
        private decimal _totalPakan;

        public string Komoditas { get; private set; } = "";

        // Akumulasi dari objek-objek HasilPanen yang ditambahkan lewat Tambah()
        public decimal TotalPanen
        {
            get { return _totalPanen; }
        }
        public decimal TotalFoodLoss
        {
            get { return _totalFoodLoss; }
        }
        public decimal TotalKompos
        {
            get { return _totalKompos; }
        }
        public decimal TotalPakan
        {
            get { return _totalPakan; }
        }
        public decimal TotalSisaFoodLoss
        {
            get
            {
                decimal sisa = _totalFoodLoss - _totalKompos - _totalPakan;
                return sisa < 0 ? 0 : sisa;
            }
        }

        // Dihitung otomatis, tidak disimpan di database
        public decimal TotalDistribusi
        {
            get { return _totalPanen - _totalFoodLoss; }
        }

        // Persentase susut (food loss) terhadap total panen
        public decimal PersenSusut
        {
            get
            {
                if (_totalPanen <= 0)
                    return 0;
                return _totalFoodLoss / _totalPanen * 100;
            }
        }

        // Banyaknya transaksi HasilPanen yang membentuk rekap ini
        public int JumlahTransaksi
        {
            get { return _data.Count; }
        }

        /// <summary>
        /// Tambah satu transaksi HasilPanen ke dalam rekap ini.
        /// Total dan persentase langsung ikut terhitung dari objek tersebut.
        /// </summary>
        public void Tambah(HasilPanen h)
        {
            if (h == null)
                throw new ArgumentNullException(nameof(h));

            if (_data.Count == 0)
            {
                Komoditas = h.Komoditas;
            }
            else if (Komoditas != h.Komoditas)
            {
                throw new ArgumentException(
                    "Rekap " + Komoditas + " tidak bisa menerima komoditas " + h.Komoditas + ".");
            }

            _data.Add(h);
            _totalPanen += h.BeratPanen;
            _totalFoodLoss += h.FoodLossKg;
            _totalKompos += h.AlokasiKomposKg;
            _totalPakan += h.AlokasiPakanKg;
        }
    }
}
