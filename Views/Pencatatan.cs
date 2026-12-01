using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Form pencatatan hasil panen.
    /// UI ada di pencatatan.Designer.cs (bisa dibuka di mode [Design]).
    /// </summary>
    public partial class FormPencatatan : Form
    {
        private User _user = null!;
        private readonly HasilPanenController _controller = new HasilPanenController();
        private readonly bool _bisaEdit;

        private readonly Color hijau = Color.FromArgb(46, 125, 50);

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormPencatatan()
        {
            InitializeComponent();
        }

        public FormPencatatan(User user)
        {
            InitializeComponent();
            _user = user;

            // Pegawai: CRUD_ -> boleh simpan. Pemilik: hanya View_ -> read-only.
            _bisaEdit = user.CanAccess("CRUD_Panen");

            TerapkanHakAkses();
            PasangEvent();

            lblUser.Text = _user.Nama + Environment.NewLine + "(" + _user.Role + ")";

            bool laporanBuka = _user.CanAccess("View_Laporan");
            menuLaporan.Text = laporanBuka
                ? "Laporan Hasil Panen"
                : "Laporan Hasil Panen (terkunci)";
            menuLaporan.ForeColor = laporanBuka ? Color.Black : Color.Gray;

            grpInput.Text = _bisaEdit
                ? "Input Hasil Panen"
                : "Input Hasil Panen (hanya lihat - role " + _user.Role + ")";

            Load += FormPencatatan_Load;
        }

        private void FormPencatatan_Load(object? sender, EventArgs e)
        {
            MuatData();
        }

        private void TerapkanHakAkses()
        {
            if (_bisaEdit) return;

            dtpTanggal.Enabled = false;
            cmbKomoditas.Enabled = false;
            txtLokasi.ReadOnly = true;
            txtBeratPanen.ReadOnly = true;
            txtFoodLossKg.ReadOnly = true;
            btnSimpan.Enabled = false;
            btnReset.Enabled = false;
        }

        private void PasangEvent()
        {
            lblKeluar.Click += (s, e) => Close();

            menuManajemen.Click += (s, e) => MessageBox.Show("Menu ini terkunci.", "Informasi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            bool laporanBuka = _user.CanAccess("View_Laporan");
            menuLaporan.Click += (s, e) =>
            {
                if (!laporanBuka)
                {
                    MessageBox.Show("Menu ini terkunci untuk role " + _user.Role + ".", "Informasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                FormLaporan laporan = new FormLaporan(_user);
                laporan.ShowDialog(this);
            };

            txtBeratPanen.TextChanged += HitungDistribusi;
            txtFoodLossKg.TextChanged += HitungDistribusi;
            btnSimpan.Click += BtnSimpan_Click;
            btnReset.Click += (s, e) => ResetForm();
        }

        // =====================================================
        //  LOGIKA
        // =====================================================

        /// <summary>Ambil data dari database lalu tampilkan di tabel.</summary>
        private void MuatData()
        {
            try
            {
                var data = _controller.GetAll(_user);

                dgvPanen.Rows.Clear();
                int no = 1;
                foreach (HasilPanen h in data)
                {
                    dgvPanen.Rows.Add(
                        no++,
                        h.Tanggal.ToString("dd/MM/yyyy"),
                        h.Komoditas,
                        h.Lokasi,
                        Fmt(h.BeratPanen),
                        Fmt(h.BeratDistribusi),
                        Fmt(h.FoodLossKg));
                }
                dgvPanen.ClearSelection();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data dari database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Distribusi (kg) = Berat Panen - Food Loss. Dihitung otomatis.</summary>
        private void HitungDistribusi(object? sender, EventArgs e)
        {
            if (TryParseAngka(txtBeratPanen.Text, out decimal panen) &&
                TryParseAngka(txtFoodLossKg.Text, out decimal loss) &&
                loss >= 0 && loss <= panen)
            {
                txtBeratDistribusi.Text = Fmt(panen - loss);
            }
            else
            {
                txtBeratDistribusi.Text = "0.0";
            }
        }

        private void BtnSimpan_Click(object? sender, EventArgs e)
        {
            if (!TryParseAngka(txtBeratPanen.Text, out decimal panen))
            {
                Peringatan("Berat panen harus berupa angka.", txtBeratPanen);
                return;
            }
            if (!TryParseAngka(txtFoodLossKg.Text, out decimal foodLoss))
            {
                Peringatan("Food loss harus berupa angka.", txtFoodLossKg);
                return;
            }

            var h = new HasilPanen
            {
                Tanggal = dtpTanggal.Value.Date,
                Komoditas = cmbKomoditas.Text,
                Lokasi = txtLokasi.Text,
                BeratPanen = panen,
                FoodLossKg = foodLoss
            };

            try
            {
                _controller.Simpan(_user, h);   // validasi bisnis + insert ke PostgreSQL
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menyimpan ke database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MuatData();

            // Pilih baris terbaru
            if (dgvPanen.Rows.Count > 0)
            {
                int terakhir = dgvPanen.Rows.Count - 1;
                dgvPanen.Rows[terakhir].Selected = true;
                dgvPanen.FirstDisplayedScrollingRowIndex = terakhir;
            }

            ResetForm();
        }

        private void ResetForm()
        {
            dtpTanggal.Value = DateTime.Today;
            cmbKomoditas.SelectedIndex = 0;
            txtLokasi.Clear();
            txtBeratPanen.Clear();
            txtFoodLossKg.Clear();
            txtBeratDistribusi.Text = "0.0";
            dtpTanggal.Focus();
        }

        private void Peringatan(string pesan, Control fokus)
        {
            MessageBox.Show(pesan, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            fokus.Focus();
        }

        /// <summary>Format 1 angka desimal dengan titik, mis. 10.0 (sama seperti desain).</summary>
        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }

        /// <summary>Menerima "60", "60.5" maupun "60,5".</summary>
        private static bool TryParseAngka(string teks, out decimal hasil)
        {
            teks = (teks ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(teks, NumberStyles.Number, CultureInfo.InvariantCulture, out hasil);
        }
    }
}
