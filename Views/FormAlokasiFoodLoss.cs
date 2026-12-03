using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Form alokasi food loss menjadi pupuk kompos dan pakan ternak.
    /// UI ada di FormAlokasiFoodLoss.Designer.cs (bisa dibuka di mode [Design]).
    /// </summary>
    public partial class FormAlokasiFoodLoss : Form
    {
        private readonly User _user = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly AlokasiFoodLossController _controller = null!;
        private readonly bool _bisaEdit;
        private HasilPanen? _selectedPanen;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormAlokasiFoodLoss()
        {
            InitializeComponent();
        }

        public FormAlokasiFoodLoss(User user, FormUtama formUtama)
        {
            InitializeComponent();
            _user = user;
            _formUtama = formUtama;
            _controller = new AlokasiFoodLossController();
            _bisaEdit = user.CanAccess("CRUD_Alokasi");

            btnResetAlokasi.BackColor = Color.White;
            btnResetAlokasi.ForeColor = Color.FromArgb(51, 65, 85);
            UiHelper.TerapkanPill(btnSimpanAlokasi, Color.FromArgb(46, 125, 50));
            UiHelper.TerapkanPill(btnResetAlokasi, Color.FromArgb(148, 163, 184));
            UiHelper.TerapkanPill(btnSaran, Color.FromArgb(30, 64, 175));
            UiHelper.TerapkanGayaTabelFlat(dgvAlokasi);

            TerapkanHakAkses();

            this.Load += FormAlokasiFoodLoss_Load;
        }

        private void FormAlokasiFoodLoss_Load(object? sender, EventArgs e)
        {
            MuatData();
        }

        private void TerapkanHakAkses()
        {
            if (_bisaEdit)
            {
                grpAlokasi.Text = "Kalkulasi Alokasi Food Loss";
                return;
            }

            grpAlokasi.Text = "Kalkulasi Alokasi Food Loss (hanya lihat - role " + _user.Role + ")";
            txtPersenKompos.ReadOnly = true;
            txtPersenPakan.ReadOnly = true;
            txtPersenPoc.ReadOnly = true;
            txtPersenEcoenzyme.ReadOnly = true;
            btnSimpanAlokasi.Enabled = false;
            btnResetAlokasi.Enabled = false;
            btnSaran.Enabled = false;
        }

        // =====================================================
        //  LOGIKA ALOKASI FOOD LOSS
        // =====================================================
        private void MuatData(int pilihId = 0)
        {
            try
            {
                List<HasilPanen> daftar = _controller.GetDaftarFoodLoss(_user);

                dgvAlokasi.Rows.Clear();
                decimal totalLoss = 0;
                decimal totalKompos = 0;
                decimal totalPakan = 0;
                decimal totalPoc = 0;
                decimal totalEcoenzyme = 0;
                int no = 1;
                int barisDipilih = 0;

                foreach (HasilPanen h in daftar)
                {
                    totalLoss += h.FoodLossKg;
                    totalKompos += h.AlokasiKomposKg;
                    totalPakan += h.AlokasiPakanKg;
                    totalPoc += h.AlokasiPocKg;
                    totalEcoenzyme += h.AlokasiEcoenzymeKg;

                    string status;
                    if (!h.SudahDialokasi)
                    {
                        status = "Belum Dialokasi";
                    }
                    else if (h.SisaFoodLossKg == 0)
                    {
                        status = "Selesai (100%)";
                    }
                    else
                    {
                        status = "Sebagian";
                    }

                    int idx = dgvAlokasi.Rows.Add(
                        no++,
                        h.Tanggal.ToString("dd/MM/yyyy"),
                        h.Komoditas?.Nama ?? "",
                        h.Lokasi,
                        Fmt(h.FoodLossKg),
                        Fmt(h.AlokasiKomposKg),
                        Fmt(h.AlokasiPakanKg),
                        Fmt(h.AlokasiPocKg),
                        Fmt(h.AlokasiEcoenzymeKg),
                        Fmt(h.SisaFoodLossKg),
                        status);
                    dgvAlokasi.Rows[idx].Tag = h;

                    if (pilihId > 0 && h.Id == pilihId)
                    {
                        barisDipilih = idx;
                    }
                }

                lblTotalFoodLoss.Text = Fmt(totalLoss);
                lblTotalKompos.Text = Fmt(totalKompos);
                lblTotalPakan.Text = Fmt(totalPakan);
                lblTotalPoc.Text = Fmt(totalPoc);
                lblTotalEcoenzyme.Text = Fmt(totalEcoenzyme);

                if (dgvAlokasi.Rows.Count > 0)
                {
                    dgvAlokasi.Rows[barisDipilih].Selected = true;
                    PilihBaris((HasilPanen)dgvAlokasi.Rows[barisDipilih].Tag!);
                }
                else
                {
                    _selectedPanen = null;
                    lblInfoPanen.Text = "Belum ada data panen yang memiliki food loss (> 0 kg).";
                    txtPersenKompos.Text = "0";
                    txtPersenPakan.Text = "0";
                    txtPersenPoc.Text = "0";
                    txtPersenEcoenzyme.Text = "0";
                    PerbaruiPreview();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat data food loss: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAlokasi_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAlokasi.Rows[e.RowIndex].Tag != null)
            {
                HasilPanen h = (HasilPanen)dgvAlokasi.Rows[e.RowIndex].Tag!;
                PilihBaris(h);
            }
        }

        private void PilihBaris(HasilPanen h)
        {
            _selectedPanen = h;
            string kategori = h.Komoditas?.Kategori ?? "-";
            lblInfoPanen.Text = $"{h.Komoditas?.Nama} ({kategori}) - {h.Lokasi} ({h.Tanggal:dd/MM/yyyy}) | Food Loss: {Fmt(h.FoodLossKg)} kg";
            var saran = RekomendasiEngine.SaranAlokasi(h);
            lblSaranAlokasi.Text = $"Saran Rule-Based: {saran.Alasan}";
            txtPersenKompos.Text = h.PersenKompos.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenPakan.Text = h.PersenPakan.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenPoc.Text = h.PersenPoc.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenEcoenzyme.Text = h.PersenEcoenzyme.ToString("F1", CultureInfo.InvariantCulture);
            PerbaruiPreview();
        }

        private void btnSaran_Click(object? sender, EventArgs e)
        {
            if (_selectedPanen == null)
            {
                MessageBox.Show("Pilih data hasil panen pada tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var saran = RekomendasiEngine.SaranAlokasi(_selectedPanen);
            txtPersenKompos.Text = saran.PersenKompos.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenPakan.Text = saran.PersenPakan.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenPoc.Text = saran.PersenPoc.ToString("F1", CultureInfo.InvariantCulture);
            txtPersenEcoenzyme.Text = saran.PersenEcoenzyme.ToString("F1", CultureInfo.InvariantCulture);
        }

        private void InputPersen_TextChanged(object? sender, EventArgs e)
        {
            PerbaruiPreview();
        }

        private void PerbaruiPreview()
        {
            decimal foodLoss = _selectedPanen != null ? _selectedPanen.FoodLossKg : 0m;

            bool valid = _controller.HitungPreview(
                foodLoss,
                txtPersenKompos.Text,
                txtPersenPakan.Text,
                txtPersenPoc.Text,
                txtPersenEcoenzyme.Text,
                out decimal komposKg,
                out decimal pakanKg,
                out decimal pocKg,
                out decimal ecoenzymeKg,
                out decimal sisaKg,
                out decimal totalPersen);

            txtKomposKg.Text = Fmt(komposKg);
            txtPakanKg.Text = Fmt(pakanKg);
            txtPocKg.Text = Fmt(pocKg);
            txtEcoenzymeKg.Text = Fmt(ecoenzymeKg);
            txtSisaKg.Text = Fmt(sisaKg);

            if (!valid || totalPersen > 100)
            {
                lblStatusPersen.BackColor = Color.FromArgb(254, 226, 226);
                lblStatusPersen.ForeColor = Color.FromArgb(185, 28, 28);
                lblStatusPersen.Text = totalPersen > 100
                    ? $"{totalPersen.ToString("F1", CultureInfo.InvariantCulture)}% (melebihi 100%!)"
                    : "Input harus angka >= 0";
            }
            else
            {
                lblStatusPersen.BackColor = Color.FromArgb(232, 245, 233);
                lblStatusPersen.ForeColor = Color.FromArgb(46, 125, 50);
                lblStatusPersen.Text = $"{totalPersen.ToString("F1", CultureInfo.InvariantCulture)}%";
            }
        }

        private void btnSimpanAlokasi_Click(object? sender, EventArgs e)
        {
            if (_selectedPanen == null)
            {
                MessageBox.Show("Pilih data hasil panen pada tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idDipilih = _selectedPanen.Id;

            try
            {
                _controller.SimpanAlokasi(_user, idDipilih, txtPersenKompos.Text, txtPersenPakan.Text,
                    txtPersenPoc.Text, txtPersenEcoenzyme.Text);
                MessageBox.Show("Alokasi food loss berhasil disimpan.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatData(idDipilih);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal menyimpan alokasi: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetAlokasi_Click(object? sender, EventArgs e)
        {
            if (_selectedPanen == null)
            {
                MessageBox.Show("Pilih data hasil panen pada tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Reset seluruh alokasi (kompos, pakan, POC, dan ecoenzyme) untuk '{_selectedPanen.Komoditas?.Nama}' ({_selectedPanen.Tanggal:dd/MM/yyyy}) ke 0%?",
                "Konfirmasi Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            int idDipilih = _selectedPanen.Id;

            try
            {
                _controller.ResetAlokasi(_user, idDipilih);
                MessageBox.Show("Alokasi berhasil di-reset ke 0%.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatData(idDipilih);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mereset alokasi: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }
    }
}
