using System;
using System.Collections.Generic;

namespace FLOSSLOOP.Models
{
    /// <summary>
    /// Abstract base class untuk jenis komoditas hasil panen (Sayur dan Buah).
    /// Menerapkan Abstraction, Inheritance, dan Polymorphism (Overriding & Overloading).
    /// </summary>
    public abstract class Komoditas
    {
        private static readonly HashSet<string> _daftarBuah = new(StringComparer.OrdinalIgnoreCase)
        {
            "Apel", "Jeruk", "Mangga", "Nanas", "Semangka", "Melon", "Pepaya", "Alpukat"
        };

        public string Nama { get; }

        protected Komoditas(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                throw new ArgumentException("Nama komoditas wajib diisi.");

            Nama = nama.Trim();
        }

        // Properti abstrak yang wajib di-override oleh subclass Sayur dan Buah
        public abstract string Kategori { get; }
        public abstract decimal BatasSusutWajarPersen { get; }

        /// <summary>Hitung batas susut wajar (kg) berdasarkan berat panen dan aturan kategori.</summary>
        public decimal HitungBatasSusutWajarKg(decimal beratPanenKg)
        {
            if (beratPanenKg <= 0) return 0m;
            return Math.Round(beratPanenKg * BatasSusutWajarPersen / 100m, 2);
        }

        /// <summary>Overloading 1: cek apakah persentase susut masih dalam batas wajar.</summary>
        public bool ApakahSusutWajar(decimal persenSusut)
        {
            return persenSusut >= 0 && persenSusut <= BatasSusutWajarPersen;
        }

        /// <summary>Overloading 2: cek apakah food loss (kg) masih dalam batas wajar dari berat panen.</summary>
        public bool ApakahSusutWajar(decimal beratPanenKg, decimal foodLossKg)
        {
            if (beratPanenKg <= 0 || foodLossKg < 0) return false;
            return foodLossKg <= HitungBatasSusutWajarKg(beratPanenKg);
        }

        /// <summary>Overriding: tiap subclass menentukan rekomendasi rasio alokasi kompos, pakan, POC, dan ecoenzyme (%).</summary>
        public abstract (decimal PersenKompos, decimal PersenPakan, decimal PersenPoc, decimal PersenEcoenzyme) RekomendasiAlokasi();

        /// <summary>Overloading: hitung rekomendasi berat kompos, pakan, POC, dan ecoenzyme (kg) dari total food loss.</summary>
        public (decimal KomposKg, decimal PakanKg, decimal PocKg, decimal EcoenzymeKg) RekomendasiAlokasi(decimal foodLossKg)
        {
            if (foodLossKg <= 0) return (0m, 0m, 0m, 0m);

            var (persenKompos, persenPakan, persenPoc, persenEcoenzyme) = RekomendasiAlokasi();
            return (
                Math.Round(foodLossKg * persenKompos / 100m, 2),
                Math.Round(foodLossKg * persenPakan / 100m, 2),
                Math.Round(foodLossKg * persenPoc / 100m, 2),
                Math.Round(foodLossKg * persenEcoenzyme / 100m, 2)
            );
        }

        public override string ToString()
        {
            return Nama;
        }

        /// <summary>Factory method untuk mengubah nama komoditas menjadi objek Sayur atau Buah.</summary>
        public static Komoditas DariNama(string nama)
        {
            if (string.IsNullOrWhiteSpace(nama))
                throw new ArgumentException("Nama komoditas wajib diisi.");

            string bersih = nama.Trim();
            if (_daftarBuah.Contains(bersih))
            {
                return new Buah(bersih);
            }

            return new Sayur(bersih);
        }
    }

    public class Sayur : Komoditas
    {
        public Sayur(string nama) : base(nama) { }

        public override string Kategori => "Sayur";

        public override decimal BatasSusutWajarPersen => 12m;

        public override (decimal PersenKompos, decimal PersenPakan, decimal PersenPoc, decimal PersenEcoenzyme) RekomendasiAlokasi()
        {
            return (50m, 20m, 20m, 10m);
        }
    }

    public class Buah : Komoditas
    {
        public Buah(string nama) : base(nama) { }

        public override string Kategori => "Buah";

        public override decimal BatasSusutWajarPersen => 15m;

        public override (decimal PersenKompos, decimal PersenPakan, decimal PersenPoc, decimal PersenEcoenzyme) RekomendasiAlokasi()
        {
            return (30m, 25m, 15m, 30m);
        }
    }
}
