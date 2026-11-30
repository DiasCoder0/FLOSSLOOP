using System.Globalization;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Form laporan hasil panen: ringkasan total + tabel rekap per komoditas.
    /// UI ada di FormLaporan.Designer.cs (bisa dibuka di mode [Design]).
    /// </summary>
    public partial class FormLaporan : Form
    {
        private User _user = null!;
        private readonly LaporanController _controller = new LaporanController();

        private readonly Color hijau = Color.FromArgb(46, 125, 50);

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormLaporan()
        {
            InitializeComponent();
        }

        public FormLaporan(User user)
        {
            InitializeComponent();
            _user = user;
            Load += FormLaporan_Load;
        }

        private void FormLaporan_Load(object? sender, EventArgs e)
        {
            try
            {
                cmbFilterKomoditas.Items.Clear();
                cmbFilterKomoditas.Items.Add("Semua");
                foreach (string komoditas in _controller.GetKomoditas(_user))
                    cmbFilterKomoditas.Items.Add(komoditas);
                cmbFilterKomoditas.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat daftar komoditas: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MuatData();
        }

        private void BtnTerapkan_Click(object? sender, EventArgs e)
        {
            MuatData();
        }

        private void BtnResetFilter_Click(object? sender, EventArgs e)
        {
            dtpDari.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpSampai.Value = DateTime.Today;
            cmbFilterKomoditas.SelectedIndex = 0;
            MuatData();
        }

        // =====================================================
        //  LOGIKA
        // =====================================================
        private void MuatData()
        {
            try
            {
                bool semua = cmbFilterKomoditas.SelectedIndex <= 0;
                string komoditas = semua ? "" : cmbFilterKomoditas.Text;

                var rekap = _controller.GetRekap(
                    _user,
                    dtpDari.Value.Date,
                    dtpSampai.Value.Date,
                    semua,
                    komoditas);

                dgvRekap.Rows.Clear();

                decimal totalPanen = 0;
                decimal totalLoss = 0;
                int no = 1;

                // Skala grafik batang: nilai tertinggi dipakai sebagai 100%
                decimal maks = 0;
                foreach (LaporanPanen r in rekap)
                    if (r.TotalPanen > maks) maks = r.TotalPanen;

                foreach (LaporanPanen r in rekap)
                {
                    totalPanen += r.TotalPanen;
                    totalLoss += r.TotalFoodLoss;

                    dgvRekap.Rows.Add(
                        no++,
                        r.Komoditas,
                        Fmt(r.TotalPanen),
                        Fmt(r.TotalDistribusi),
                        Fmt(r.TotalFoodLoss),
                        r.PersenSusut.ToString("F1", CultureInfo.InvariantCulture),
                        r.JumlahTransaksi,
                        BuatBaris(r.TotalPanen, maks));
                }

                lblTotalPanen.Text = Fmt(totalPanen);
                lblTotalDistribusi.Text = Fmt(totalPanen - totalLoss);
                lblTotalFoodLoss.Text = Fmt(totalLoss);
                lblTotalFoodLoss.ForeColor = totalLoss > 0 ? Color.FromArgb(198, 40, 40) : hijau;

                decimal persen = totalPanen > 0 ? totalLoss / totalPanen * 100 : 0;
                lblPersenSusut.Text = persen.ToString("F1", CultureInfo.InvariantCulture);

                dgvRekap.ClearSelection();

                if (rekap.Count == 0)
                {
                    MessageBox.Show("Belum ada data hasil panen untuk direkap.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat laporan dari database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Grafik batang sederhana memakai karakter blok, panjang 20 karakter.</summary>
        private static string BuatBaris(decimal nilai, decimal maks)
        {
            if (maks <= 0) return "";
            int panjang = (int)Math.Round(nilai / maks * 20);
            if (panjang <= 0 && nilai > 0) panjang = 1;
            return new string('█', panjang);
        }

        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }
    }
}
