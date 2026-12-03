namespace FLOSSLOOP.Models
{
    public class HasilPanen
    {
        // Enkapsulasi: berat hanya bisa diubah lewat property yang memvalidasi nilainya
        private decimal beratPanen;
        private decimal foodLossKg;
        private decimal alokasiKomposKg;
        private decimal alokasiPakanKg;
        private decimal alokasiPocKg;
        private decimal alokasiEcoenzymeKg;
        private decimal hargaPerKg;

        public const decimal HargaKomposPerKg = 2000m;
        public const decimal HargaPakanPerKg = 3500m;
        public const decimal HargaPocPerKg = 3000m;
        public const decimal HargaEcoenzymePerKg = 4000m;

        public int Id { get; set; }
        public DateTime Tanggal { get; set; }
        public Komoditas? Komoditas { get; set; }
        public string Lokasi { get; set; } = "";
        public string PenyebabLoss { get; set; } = "";
        public int? CreatedBy { get; set; }

        public decimal BeratPanen
        {
            get { return beratPanen; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Berat panen harus lebih dari 0.");
                }
                beratPanen = value;
            }
        }

        // diinput pengguna, disimpan di database
        public decimal FoodLossKg
        {
            get { return foodLossKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Food loss tidak boleh negatif.");
                }
                foodLossKg = value;
            }
        }

        // Dihitung otomatis, tidak disimpan di database
        public decimal BeratDistribusi
        {
            get { return BeratPanen - FoodLossKg; }
        }

        public decimal AlokasiKomposKg
        {
            get { return alokasiKomposKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Alokasi kompos tidak boleh negatif.");
                }
                alokasiKomposKg = value;
            }
        }

        public decimal AlokasiPakanKg
        {
            get { return alokasiPakanKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Alokasi pakan ternak tidak boleh negatif.");
                }
                alokasiPakanKg = value;
            }
        }

        public decimal AlokasiPocKg
        {
            get { return alokasiPocKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Alokasi pupuk organik cair tidak boleh negatif.");
                }
                alokasiPocKg = value;
            }
        }

        public decimal AlokasiEcoenzymeKg
        {
            get { return alokasiEcoenzymeKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Alokasi ecoenzyme tidak boleh negatif.");
                }
                alokasiEcoenzymeKg = value;
            }
        }

        public decimal SisaFoodLossKg
        {
            get
            {
                decimal sisa = FoodLossKg - AlokasiKomposKg - AlokasiPakanKg - AlokasiPocKg - AlokasiEcoenzymeKg;
                return sisa < 0 ? 0 : sisa;
            }
        }

        public decimal PersenKompos
        {
            get { return HitungPersen(AlokasiKomposKg); }
        }

        public decimal PersenPakan
        {
            get { return HitungPersen(AlokasiPakanKg); }
        }

        public decimal PersenPoc
        {
            get { return HitungPersen(AlokasiPocKg); }
        }

        public decimal PersenEcoenzyme
        {
            get { return HitungPersen(AlokasiEcoenzymeKg); }
        }

        public bool SudahDialokasi
        {
            get { return AlokasiKomposKg > 0 || AlokasiPakanKg > 0 || AlokasiPocKg > 0 || AlokasiEcoenzymeKg > 0; }
        }

        private decimal HitungPersen(decimal bagianKg)
        {
            return FoodLossKg <= 0 ? 0 : Math.Round(bagianKg / FoodLossKg * 100m, 1);
        }

        /// <summary>Overloading: atur alokasi kompos dan pakan saja (POC dan ecoenzyme = 0%).</summary>
        public void AturAlokasi(decimal persenKompos, decimal persenPakan)
        {
            AturAlokasi(persenKompos, persenPakan, 0m, 0m);
        }

        /// <summary>Hitung dan tetapkan berat alokasi kompos, pakan, POC, dan ecoenzyme berdasarkan persentase (total <= 100%).</summary>
        public void AturAlokasi(decimal persenKompos, decimal persenPakan, decimal persenPoc, decimal persenEcoenzyme)
        {
            ValidasiPersen(persenKompos, "pupuk kompos");
            ValidasiPersen(persenPakan, "pakan ternak");
            ValidasiPersen(persenPoc, "pupuk organik cair");
            ValidasiPersen(persenEcoenzyme, "ecoenzyme");

            if (persenKompos + persenPakan + persenPoc + persenEcoenzyme > 100)
                throw new ArgumentException("Total seluruh persentase alokasi tidak boleh melebihi 100%.");

            decimal sisa = FoodLossKg;
            decimal kompos = HitungBagianTerbatas(persenKompos, ref sisa);
            decimal pakan = HitungBagianTerbatas(persenPakan, ref sisa);
            decimal poc = HitungBagianTerbatas(persenPoc, ref sisa);
            decimal ecoenzyme = HitungBagianTerbatas(persenEcoenzyme, ref sisa);

            AlokasiKomposKg = kompos;
            AlokasiPakanKg = pakan;
            AlokasiPocKg = poc;
            AlokasiEcoenzymeKg = ecoenzyme;
        }

        private static void ValidasiPersen(decimal nilai, string namaAlokasi)
        {
            if (nilai < 0 || nilai > 100)
                throw new ArgumentException($"Persentase {namaAlokasi} harus antara 0% sampai 100%.");
        }

        private decimal HitungBagianTerbatas(decimal persen, ref decimal sisa)
        {
            decimal hasil = Math.Round(FoodLossKg * persen / 100m, 2);
            if (hasil > sisa)
            {
                hasil = Math.Max(0, sisa);
            }
            sisa -= hasil;
            return hasil;
        }

        public decimal HargaPerKg
        {
            get { return hargaPerKg; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Harga per kg tidak boleh negatif.");
                }
                hargaPerKg = value;
            }
        }

        public decimal HargaEfektif
        {
            get { return HargaPerKg > 0 ? HargaPerKg : HargaAcuan(Komoditas?.Nama ?? ""); }
        }

        public decimal PersenSusut
        {
            get { return BeratPanen <= 0 ? 0 : Math.Round(FoodLossKg / BeratPanen * 100m, 1); }
        }

        public decimal EstimasiRugiRp
        {
            get { return Math.Round(FoodLossKg * HargaEfektif, 0); }
        }

        public decimal NilaiTerselamatkanRp
        {
            get
            {
                return Math.Round(
                    AlokasiKomposKg * HargaKomposPerKg +
                    AlokasiPakanKg * HargaPakanPerKg +
                    AlokasiPocKg * HargaPocPerKg +
                    AlokasiEcoenzymeKg * HargaEcoenzymePerKg, 0);
            }
        }

        public static decimal HargaAcuan(string komoditas)
        {
            return komoditas.Trim().ToLowerInvariant() switch
            {
                "bayam" => 8000m,
                "kangkung" => 7000m,
                "tomat" => 12000m,
                "cabai" => 35000m,
                "wortel" => 14000m,
                "sawi" => 9000m,
                _ => 10000m
            };
        }
    }
}
