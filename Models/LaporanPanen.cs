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
        private decimal _totalRugiRp;
        private decimal _totalNilaiSelamatRp;

        public string Komoditas { get; private set; } = "";
        public IReadOnlyList<HasilPanen> Data => _data.AsReadOnly();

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

        public decimal TotalTerselamatkan
        {
            get { return _totalKompos + _totalPakan; }
        }

        public decimal PersenTerselamatkan
        {
            get
            {
                if (_totalFoodLoss <= 0)
                    return 0;
                return Math.Round(TotalTerselamatkan / _totalFoodLoss * 100m, 1);
            }
        }

        public decimal TotalRugiRp
        {
            get { return _totalRugiRp; }
        }

        public decimal TotalNilaiSelamatRp
        {
            get { return _totalNilaiSelamatRp; }
        }

        public string PenyebabDominan
        {
            get
            {
                var hitung = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (HasilPanen h in _data)
                {
                    if (h.FoodLossKg <= 0 || string.IsNullOrWhiteSpace(h.PenyebabLoss)) continue;
                    string p = h.PenyebabLoss.Trim();
                    hitung[p] = hitung.GetValueOrDefault(p) + 1;
                }
                if (hitung.Count == 0) return "-";
                string terbaik = "-";
                int maks = 0;
                foreach (KeyValuePair<string, int> kv in hitung)
                {
                    if (kv.Value > maks)
                    {
                        maks = kv.Value;
                        terbaik = kv.Key;
                    }
                }
                return $"{terbaik} ({maks}x)";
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
            _totalRugiRp += h.EstimasiRugiRp;
            _totalNilaiSelamatRp += h.NilaiTerselamatkanRp;
        }
    }
}
