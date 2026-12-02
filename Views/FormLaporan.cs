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
        private readonly User _user = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly LaporanController _controller = null!;

        private readonly Color _hijau = Color.FromArgb(46, 125, 50);

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormLaporan()
        {
            InitializeComponent();
        }

        public FormLaporan(User user, FormUtama formUtama)
        {
            InitializeComponent();
            _user = user;
            _formUtama = formUtama;
            _controller = new LaporanController();
            lblUser.Text = _user.Nama + Environment.NewLine + "(" + _user.Role + ")";
            this.Load += FormLaporan_Load;
        }

        private void btnPencatatan_Click(object? sender, EventArgs e)
        {
            Kembali();
        }

        private void btnAlokasi_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new FormAlokasiFoodLoss(_user, _formUtama));
        }

        private void btnManajemen_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new FormManajemenAkun(_user, _formUtama));
        }

        private void btnKeluar_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new LoginForm(_formUtama));
        }

        /// <summary>Garis hijau saat tombol sidebar mendapat fokus, supaya terlihat saat pakai keyboard.</summary>
        private void TombolSidebar_Enter(object? sender, EventArgs e)
        {
            Button tombol = (Button)sender!;
            tombol.FlatAppearance.BorderSize = 2;
        }

        private void TombolSidebar_Leave(object? sender, EventArgs e)
        {
            Button tombol = (Button)sender!;
            tombol.FlatAppearance.BorderSize = 0;
        }

        private void Kembali()
        {
            _formUtama.BukaFormDiPanel(new FormPencatatan(_user, _formUtama));
        }

        private void FormLaporan_Load(object? sender, EventArgs e)
        {
            AturTanggalAwal();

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

        private void btnTerapkan_Click(object? sender, EventArgs e)
        {
            MuatData();
        }

        /// <summary>Rentang bawaan: 1 Januari tahun ini sampai hari ini.</summary>
        private void AturTanggalAwal()
        {
            dtpDari.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpSampai.Value = DateTime.Today;
        }

        private void btnResetFilter_Click(object? sender, EventArgs e)
        {
            AturTanggalAwal();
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
                string komoditas = "";
                if (!semua)
                {
                    komoditas = cmbFilterKomoditas.Text;
                }

                List<LaporanPanen> rekap = _controller.GetRekap(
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
                        Fmt(r.TotalKompos),
                        Fmt(r.TotalPakan),
                        r.PersenSusut.ToString("F1", CultureInfo.InvariantCulture),
                        r.JumlahTransaksi,
                        BuatBaris(r.TotalPanen, maks));
                }

                lblTotalPanen.Text = Fmt(totalPanen);
                lblTotalDistribusi.Text = Fmt(totalPanen - totalLoss);
                lblTotalFoodLoss.Text = Fmt(totalLoss);
                if (totalLoss > 0)
                {
                    lblTotalFoodLoss.ForeColor = Color.FromArgb(198, 40, 40);
                }
                else
                {
                    lblTotalFoodLoss.ForeColor = _hijau;
                }

                decimal persen = 0;
                if (totalPanen > 0)
                {
                    persen = totalLoss / totalPanen * 100;
                }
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
                BeginInvoke(Kembali);   // setelah Load selesai, baru ganti isi panel
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat laporan dari database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Grafik batang sederhana memakai karakter blok, panjang 12 karakter.</summary>
        private static string BuatBaris(decimal nilai, decimal maks)
        {
            if (maks <= 0) return "";
            int panjang = (int)Math.Round(nilai / maks * 12);
            if (panjang <= 0 && nilai > 0) panjang = 1;
            return new string('█', panjang);
        }

        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }
    }
}
