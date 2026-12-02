using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Jendela induk: menyimpan satu sidebar tunggal dan menukar form konten di dalam PanelUtama.
    /// </summary>
    public partial class FormUtama : Form
    {
        private User? _user;
        private readonly Color _hijau = Color.FromArgb(46, 125, 50);
        private readonly Color _hijauMuda = Color.FromArgb(232, 245, 233);
        private readonly Color _abuTerkunci = Color.FromArgb(71, 85, 105);

        public FormUtama()
        {
            InitializeComponent();
            TampilkanLogin();
        }

        /// <summary>Mulai sesi user setelah login berhasil dan tampilkan sidebar.</summary>
        public void MulaiSesi(User user)
        {
            _user = user;
            PerbaruiInfoUser();
            TerapkanHakAksesSidebar();
            panelSidebar.Visible = true;
            BukaPencatatan();
        }

        /// <summary>Perbarui nama & role user di sidebar (mis. setelah edit profil sendiri).</summary>
        public void PerbaruiInfoUser()
        {
            if (_user == null) return;
            lblUser.Text = _user.Nama + Environment.NewLine + "(" + _user.Role + ")";
        }

        public void BukaPencatatan()
        {
            if (_user == null) return;
            TandaiMenuAktif(btnPencatatan);
            BukaFormDiPanel(new FormPencatatan(_user, this));
        }

        public void BukaAlokasi()
        {
            if (_user == null) return;
            TandaiMenuAktif(btnAlokasi);
            BukaFormDiPanel(new FormAlokasiFoodLoss(_user, this));
        }

        public void BukaLaporan()
        {
            if (_user == null) return;
            if (!_user.CanAccess("View_Laporan"))
            {
                MessageBox.Show("Menu ini terkunci untuk role " + _user.Role + ".", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TandaiMenuAktif(btnLaporan);
            BukaFormDiPanel(new FormLaporan(_user, this));
        }

        public void BukaManajemenAkun()
        {
            if (_user == null) return;
            TandaiMenuAktif(btnManajemen);
            BukaFormDiPanel(new FormManajemenAkun(_user, this));
        }

        public void Keluar()
        {
            _user = null;
            TampilkanLogin();
        }

        /// <summary>Ganti isi panel utama tanpa membuka jendela baru.</summary>
        public void BukaFormDiPanel(Form formAnak)
        {
            Control? lama = null;
            if (PanelUtama.Controls.Count > 0)
            {
                lama = PanelUtama.Controls[0];
            }

            formAnak.TopLevel = false;
            formAnak.WindowState = FormWindowState.Normal;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.MinimumSize = Size.Empty;   // ukuran mengikuti panel
            formAnak.Dock = DockStyle.Fill;

            PanelUtama.Controls.Add(formAnak);
            AcceptButton = formAnak.AcceptButton;
            formAnak.Show();

            if (lama != null)
            {
                lama.Dispose();   // bersihkan form sebelumnya
            }
        }

        private void TampilkanLogin()
        {
            panelSidebar.Visible = false;
            BukaFormDiPanel(new LoginForm(this));
        }

        private void TerapkanHakAksesSidebar()
        {
            if (_user == null) return;

            if (_user.CanAccess("View_Laporan"))
            {
                btnLaporan.Text = "Laporan Hasil Panen";
            }
            else
            {
                btnLaporan.Text = "Laporan Hasil Panen\n(terkunci)";
            }

            btnManajemen.Text = _user.CanAccess("CRUD_User")
                ? "Manajemen Akun"
                : "Profil Akun Saya";
        }

        private void TandaiMenuAktif(Button aktif)
        {
            Button[] semuaMenu = { btnPencatatan, btnAlokasi, btnLaporan, btnManajemen };
            foreach (Button menu in semuaMenu)
            {
                menu.BackColor = Color.White;
                menu.ForeColor = Color.Black;
                menu.Font = new Font("Segoe UI", 10F);
            }

            if (_user != null && !_user.CanAccess("View_Laporan"))
            {
                btnLaporan.ForeColor = _abuTerkunci;
            }

            aktif.BackColor = _hijauMuda;
            aktif.ForeColor = _hijau;
            aktif.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void btnPencatatan_Click(object? sender, EventArgs e)
        {
            BukaPencatatan();
        }

        private void btnAlokasi_Click(object? sender, EventArgs e)
        {
            BukaAlokasi();
        }

        private void btnLaporan_Click(object? sender, EventArgs e)
        {
            BukaLaporan();
        }

        private void btnManajemen_Click(object? sender, EventArgs e)
        {
            BukaManajemenAkun();
        }

        private void btnKeluar_Click(object? sender, EventArgs e)
        {
            Keluar();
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
    }
}
