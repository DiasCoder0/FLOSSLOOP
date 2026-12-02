using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Form manajemen akun pengguna (Pemilik: CRUD semua akun, Pegawai: ubah profil sendiri).
    /// UI ada di ManajemenAkunForm.Designer.cs (bisa dibuka di mode [Design]).
    /// </summary>
    public partial class FormManajemenAkun : Form
    {
        private readonly User _user = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly UserController _controller = null!;
        private readonly bool _bisaKelolaSemua;
        private int _selectedAccountId;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormManajemenAkun()
        {
            InitializeComponent();
        }

        public FormManajemenAkun(User user, FormUtama formUtama)
        {
            InitializeComponent();
            _user = user;
            _formUtama = formUtama;
            _controller = new UserController();
            _bisaKelolaSemua = user.CanAccess("CRUD_User");

            TerapkanHakAkses();

            this.Load += FormManajemenAkun_Load;
        }

        private void FormManajemenAkun_Load(object? sender, EventArgs e)
        {
            MuatAkun();
        }

        private void TerapkanHakAkses()
        {
            PerbaruiLabelUser();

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

            if (_bisaKelolaSemua)
            {
                lblManajemen.Text = "Manajemen Akun";
                lblJudul.Text = "Manajemen Akun Pengguna";
                lblSubJudul.Text = "Kelola akun Pemilik dan Pegawai yang dapat mengakses aplikasi FLOSSLOOP";
                grpEditor.Text = "Detail & Kelola Akun";
                lblDaftar.Text = "Daftar Akun Terdaftar";
                btnTambahPegawai.Visible = true;
                btnHapus.Visible = true;
            }
            else
            {
                lblManajemen.Text = "Profil Akun Saya";
                lblJudul.Text = "Profil Akun Saya";
                lblSubJudul.Text = "Perbarui nama, alamat email, atau password akun Anda";
                grpEditor.Text = "Ubah Profil Saya";
                lblDaftar.Text = "Informasi Akun Anda";
                btnTambahPegawai.Visible = false;
                btnHapus.Visible = false;
            }
        }

        private void PerbaruiLabelUser()
        {
            lblUser.Text = _user.Nama + Environment.NewLine + "(" + _user.Role + ")";
        }

        // =====================================================
        //  NAVIGASI SIDEBAR
        // =====================================================
        private void btnPencatatan_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new FormPencatatan(_user, _formUtama));
        }

        private void btnAlokasi_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new FormAlokasiFoodLoss(_user, _formUtama));
        }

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

        private void btnKeluar_Click(object? sender, EventArgs e)
        {
            _formUtama.BukaFormDiPanel(new LoginForm(_formUtama));
        }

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

        // =====================================================
        //  LOGIKA CRUD AKUN
        // =====================================================
        private void MuatAkun()
        {
            try
            {
                dgvAkun.Rows.Clear();
                List<User> daftar = _controller.GetAccounts(_user);
                foreach (User akun in daftar)
                {
                    int row = dgvAkun.Rows.Add(akun.Id, akun.Nama, akun.Email, akun.Role);
                    dgvAkun.Rows[row].Tag = akun;
                }

                PerbaruiRingkasan(daftar);

                if (dgvAkun.Rows.Count > 0)
                {
                    dgvAkun.Rows[0].Selected = true;
                    PilihAkun((User)dgvAkun.Rows[0].Tag!);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat akun: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAkun_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAkun.Rows[e.RowIndex].Tag is User akun)
            {
                PilihAkun(akun);
            }
        }

        private void PerbaruiRingkasan(List<User> daftar)
        {
            if (_bisaKelolaSemua)
            {
                int jumlahPemilik = 0;
                int jumlahPegawai = 0;
                foreach (User akun in daftar)
                {
                    if (akun.Role == "Pemilik") jumlahPemilik++;
                    else if (akun.Role == "Pegawai") jumlahPegawai++;
                }

                lblJudulKartu0.Text = "Total Akun Terdaftar";
                lblNilaiKartu0.Text = daftar.Count.ToString();
                lblJudulKartu1.Text = "Akun Pemilik";
                lblNilaiKartu1.Text = jumlahPemilik.ToString();
                lblJudulKartu2.Text = "Akun Pegawai";
                lblNilaiKartu2.Text = jumlahPegawai.ToString();
            }
            else
            {
                lblJudulKartu0.Text = "Akun Aktif";
                lblNilaiKartu0.Text = _user.Nama;
                lblJudulKartu1.Text = "Role Anda";
                lblNilaiKartu1.Text = _user.Role;
                lblJudulKartu2.Text = "Hak Akses";
                lblNilaiKartu2.Text = "Pencatatan & Profil";
            }
        }

        private void PilihAkun(User akun)
        {
            _selectedAccountId = akun.Id;
            txtNama.Text = akun.Nama;
            txtEmail.Text = akun.Email;
            txtPassword.Clear();
            AturBadgeRole(akun.Role);
            btnHapus.Enabled = _bisaKelolaSemua && akun.Id != _user.Id;
        }

        private void AturBadgeRole(string role)
        {
            lblRoleValue.Text = role;
            if (role == "Pemilik")
            {
                lblRoleValue.BackColor = Color.FromArgb(232, 245, 233);
                lblRoleValue.ForeColor = Color.FromArgb(46, 125, 50);
            }
            else
            {
                lblRoleValue.BackColor = Color.FromArgb(224, 242, 254);
                lblRoleValue.ForeColor = Color.FromArgb(3, 105, 161);
            }
        }

        private void btnTambahPegawai_Click(object? sender, EventArgs e)
        {
            if (!_bisaKelolaSemua)
            {
                MessageBox.Show("Hanya Pemilik yang dapat menambahkan Pegawai.", "Akses Ditolak",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedAccountId = 0;
            txtNama.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            AturBadgeRole("Pegawai (akun baru)");
            btnHapus.Enabled = false;
            txtNama.Focus();
        }

        private void btnSimpan_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedAccountId == 0)
                {
                    _controller.TambahPegawai(_user, txtNama.Text, txtEmail.Text, txtPassword.Text);
                    MessageBox.Show("Akun Pegawai berhasil ditambahkan.", "Berhasil",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _controller.UbahAkun(_user, _selectedAccountId, txtNama.Text, txtEmail.Text, txtPassword.Text);
                    PerbaruiLabelUser();
                    MessageBox.Show("Akun berhasil diperbarui.", "Berhasil",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MuatAkun();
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
                MessageBox.Show($"Gagal menyimpan akun: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHapus_Click(object? sender, EventArgs e)
        {
            if (_selectedAccountId <= 0)
            {
                MessageBox.Show("Pilih akun yang ingin dihapus terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Yakin ingin menghapus akun '{txtNama.Text}' ({txtEmail.Text})?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _controller.HapusAkun(_user, _selectedAccountId);
                MessageBox.Show("Akun berhasil dihapus.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatAkun();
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
                MessageBox.Show($"Gagal menghapus akun: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
