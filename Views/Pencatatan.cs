using System.Globalization;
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
        private readonly User _user = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly HasilPanenController _controller = null!;
        private readonly bool _bisaEdit;
        private int _selectedId = 0;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormPencatatan()
        {
            InitializeComponent();
        }

        public FormPencatatan(User user, FormUtama formUtama)
        {
            InitializeComponent();
            _user = user;
            _formUtama = formUtama;
            _controller = new HasilPanenController();

            // Pegawai: CRUD_ -> boleh simpan. Pemilik: hanya View_ -> read-only.
            _bisaEdit = user.CanAccess("CRUD_Panen");

            TerapkanHakAkses();

            this.Load += FormPencatatan_Load;
        }

        private void FormPencatatan_Load(object? sender, EventArgs e)
        {
            MuatData();
        }

        private void TerapkanHakAkses()
        {
            lblUser.Text = _user.Nama + Environment.NewLine + "(" + _user.Role + ")";

            if (_user.CanAccess("View_Laporan"))
            {
                btnLaporan.Text = "Laporan Hasil Panen";
                btnLaporan.ForeColor = Color.Black;
            }
            else
            {
                btnLaporan.Text = "Laporan Hasil Panen\n(terkunci)";
                btnLaporan.ForeColor = Color.FromArgb(71, 85, 105);
            }

            btnManajemen.Text = _user.CanAccess("CRUD_User")
                ? "Manajemen Akun"
                : "Profil Akun Saya";

            if (_bisaEdit)
            {
                grpInput.Text = "Input Hasil Panen";
                btnHapus.Enabled = false;
                return;
            }

            grpInput.Text = "Input Hasil Panen (hanya lihat - role " + _user.Role + ")";
            dtpTanggal.Enabled = false;
            cmbKomoditas.Enabled = false;
            txtLokasi.ReadOnly = true;
            txtBeratPanen.ReadOnly = true;
            txtFoodLossKg.ReadOnly = true;
            btnSimpan.Enabled = false;
            btnHapus.Enabled = false;
            btnReset.Enabled = false;
        }

        // =====================================================
        //  EVENT
        // =====================================================
        private void btnLaporan_Click(object? sender, EventArgs e)
        {
            if (!_user.CanAccess("View_Laporan"))
            {
                MessageBox.Show("Menu ini terkunci untuk role " + _user.Role + ".", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _formUtama.BukaFormDiPanel(new FormLaporan(_user, _formUtama));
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

        private void InputBerat_TextChanged(object? sender, EventArgs e)
        {
            txtBeratDistribusi.Text = Fmt(_controller.HitungDistribusi(txtBeratPanen.Text, txtFoodLossKg.Text));
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            bool modeEdit = _selectedId > 0;
            int idDiubah = _selectedId;

            try
            {
                // validasi bisnis + simpan/ubah ke PostgreSQL ada di Controller
                if (modeEdit)
                {
                    _controller.Ubah(_user, idDiubah, dtpTanggal.Value, cmbKomoditas.Text, txtLokasi.Text,
                        txtBeratPanen.Text, txtFoodLossKg.Text);
                }
                else
                {
                    _controller.Simpan(_user, dtpTanggal.Value, cmbKomoditas.Text, txtLokasi.Text,
                        txtBeratPanen.Text, txtFoodLossKg.Text);
                }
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
            ResetForm();

            // Sorot baris yang baru ditambah atau diubah
            if (dgvPanen.Rows.Count > 0)
            {
                int targetIndex = dgvPanen.Rows.Count - 1;
                if (modeEdit)
                {
                    for (int i = 0; i < dgvPanen.Rows.Count; i++)
                    {
                        if (dgvPanen.Rows[i].Tag is HasilPanen item && item.Id == idDiubah)
                        {
                            targetIndex = i;
                            break;
                        }
                    }
                }
                dgvPanen.Rows[targetIndex].Selected = true;
                dgvPanen.FirstDisplayedScrollingRowIndex = targetIndex;
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            if (_selectedId <= 0)
            {
                MessageBox.Show("Pilih data hasil panen yang ingin dihapus terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus data panen '{cmbKomoditas.Text}' tanggal {dtpTanggal.Value:dd/MM/yyyy}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _controller.Hapus(_user, _selectedId);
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
                MessageBox.Show($"Gagal menghapus dari database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MuatData();
            ResetForm();
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ResetForm();
        }

        private void dgvPanen_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !_bisaEdit)
            {
                return;
            }

            if (dgvPanen.Rows[e.RowIndex].Tag is HasilPanen h)
            {
                _selectedId = h.Id;
                dtpTanggal.Value = h.Tanggal;
                if (!cmbKomoditas.Items.Contains(h.Komoditas))
                {
                    cmbKomoditas.Items.Add(h.Komoditas);
                }
                cmbKomoditas.SelectedItem = h.Komoditas;
                txtLokasi.Text = h.Lokasi;
                txtBeratPanen.Text = Fmt(h.BeratPanen);
                txtFoodLossKg.Text = Fmt(h.FoodLossKg);
                txtBeratDistribusi.Text = Fmt(h.BeratDistribusi);

                grpInput.Text = "Edit Hasil Panen (ID #" + h.Id + ")";
                btnSimpan.Text = "Update";
                btnReset.Text = "Batal";
                btnHapus.Enabled = true;
            }
        }

        // =====================================================
        //  TAMPILAN
        // =====================================================

        /// <summary>Ambil data dari database lalu tampilkan di tabel.</summary>
        private void MuatData()
        {
            try
            {
                List<HasilPanen> data = _controller.GetAll(_user);

                dgvPanen.Rows.Clear();
                int no = 1;
                foreach (HasilPanen h in data)
                {
                    int idx = dgvPanen.Rows.Add(
                        no++,
                        h.Tanggal.ToString("dd/MM/yyyy"),
                        h.Komoditas,
                        h.Lokasi,
                        Fmt(h.BeratPanen),
                        Fmt(h.BeratDistribusi),
                        Fmt(h.FoodLossKg));
                    dgvPanen.Rows[idx].Tag = h;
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

        private void ResetForm()
        {
            _selectedId = 0;
            if (_bisaEdit)
            {
                grpInput.Text = "Input Hasil Panen";
            }
            btnSimpan.Text = "Simpan";
            btnReset.Text = "Reset";
            btnHapus.Enabled = false;

            dtpTanggal.Value = DateTime.Today;
            cmbKomoditas.SelectedIndex = 0;
            txtLokasi.Clear();
            txtBeratPanen.Clear();
            txtFoodLossKg.Clear();
            txtBeratDistribusi.Text = "0.0";
            dgvPanen.ClearSelection();
            dtpTanggal.Focus();
        }

        /// <summary>Format 1 angka desimal dengan titik, mis. 10.0 (sama seperti desain).</summary>
        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }
    }
}
