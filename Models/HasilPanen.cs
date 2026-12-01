namespace FLOSSLOOP.Models
{
    public class HasilPanen
    {
        // Enkapsulasi: berat hanya bisa diubah lewat property yang memvalidasi nilainya
        private decimal beratPanen;
        private decimal foodLossKg;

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
    }
}
