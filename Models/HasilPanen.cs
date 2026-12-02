namespace FLOSSLOOP.Models
{
    public class HasilPanen
    {
        // Enkapsulasi: berat hanya bisa diubah lewat property yang memvalidasi nilainya
        private decimal beratPanen;
        private decimal foodLossKg;
        private decimal alokasiKomposKg;
        private decimal alokasiPakanKg;

        public int Id { get; set; }
        public DateTime Tanggal { get; set; }
        public string Komoditas { get; set; } = "";
        public string Lokasi { get; set; } = "";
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

        public decimal SisaFoodLossKg
        {
            get
            {
                decimal sisa = FoodLossKg - AlokasiKomposKg - AlokasiPakanKg;
                return sisa < 0 ? 0 : sisa;
            }
        }

        public decimal PersenKompos
        {
            get { return FoodLossKg <= 0 ? 0 : Math.Round(AlokasiKomposKg / FoodLossKg * 100m, 1); }
        }

        public decimal PersenPakan
        {
            get { return FoodLossKg <= 0 ? 0 : Math.Round(AlokasiPakanKg / FoodLossKg * 100m, 1); }
        }

        public bool SudahDialokasi
        {
            get { return AlokasiKomposKg > 0 || AlokasiPakanKg > 0; }
        }

        /// <summary>Hitung dan tetapkan berat alokasi kompos dan pakan berdasarkan persentase (total <= 100%).</summary>
        public void AturAlokasi(decimal persenKompos, decimal persenPakan)
        {
            if (persenKompos < 0 || persenKompos > 100)
                throw new ArgumentException("Persentase kompos harus antara 0% sampai 100%.");
            if (persenPakan < 0 || persenPakan > 100)
                throw new ArgumentException("Persentase pakan ternak harus antara 0% sampai 100%.");
            if (persenKompos + persenPakan > 100)
                throw new ArgumentException("Total persentase kompos dan pakan tidak boleh melebihi 100%.");

            decimal kompos = Math.Round(FoodLossKg * persenKompos / 100m, 2);
            decimal pakan = Math.Round(FoodLossKg * persenPakan / 100m, 2);
            if (kompos + pakan > FoodLossKg)
            {
                pakan = Math.Max(0, FoodLossKg - kompos);
            }

            AlokasiKomposKg = kompos;
            AlokasiPakanKg = pakan;
        }
    }
}
