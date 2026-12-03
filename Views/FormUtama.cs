using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Jendela induk: menyimpan sidebar gelap tunggal, top bar putih, dan menukar form konten di dalam PanelUtama.
    /// </summary>
    public partial class FormUtama : Form
    {
        private User? _user;
        private readonly Color _sidebarBg = Color.FromArgb(38, 46, 53);
        private readonly Color _sidebarAktifBg = Color.FromArgb(31, 38, 44);
        private readonly Color _aksenHijau = Color.FromArgb(46, 204, 113);
        private readonly Color _teksMenu = Color.FromArgb(154, 165, 175);
        private readonly Color _teksTerkunci = Color.FromArgb(95, 106, 116);
        private readonly Color _aksenKeluar = Color.FromArgb(224, 90, 43);

        public FormUtama()
        {
            InitializeComponent();
            UiHelper.TerapkanPill(btnKeluar, _aksenKeluar);
            TampilkanLogin();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED: render panel dalam satu frame tanpa flicker
                return cp;
            }
        }

        /// <summary>Mulai sesi user setelah login berhasil dan tampilkan sidebar + top bar.</summary>
        public void MulaiSesi(User user)
        {
            _user = user;
            SuspendLayout();
            try
            {
                PerbaruiInfoUser();
                TerapkanHakAksesSidebar();
                panelSidebar.Visible = true;
                panelTopBar.Visible = true;
                BukaPencatatan();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        /// <summary>Perbarui nama & role user di sidebar dan top bar.</summary>
        public void PerbaruiInfoUser()
        {
            if (_user == null) return;
            lblUserNama.Text = _user.Nama;
            lblUserRole.Text = _user.Role;
            lblRingkasRole.Text = _user.Nama + "  •  " + _user.Role;
        }

        public void BukaPencatatan()
        {
            if (_user == null) return;
            lblHalamanAktif.Text = "Pencatatan Hasil Panen";
            TandaiMenuAktif(btnPencatatan);
            BukaFormDiPanel(new FormPencatatan(_user, this));
        }

        public void BukaAlokasi()
        {
            if (_user == null) return;
            lblHalamanAktif.Text = "Alokasi Food Loss";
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
            lblHalamanAktif.Text = "Laporan Hasil Panen";
            TandaiMenuAktif(btnLaporan);
            BukaFormDiPanel(new FormLaporan(_user, this));
        }

        public void BukaManajemenAkun()
        {
            if (_user == null) return;
            lblHalamanAktif.Text = _user.CanAccess("CRUD_User")
                ? "Manajemen Akun Pengguna"
                : "Profil Akun Saya";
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
            Control? lama = PanelUtama.Controls.Count > 0 ? PanelUtama.Controls[0] : null;

            PanelUtama.SuspendLayout();
            try
            {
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
                    PanelUtama.Controls.Remove(lama);
                    lama.Dispose();   // bersihkan form sebelumnya
                }
            }
            finally
            {
                PanelUtama.ResumeLayout(true);
            }
        }

        private void TampilkanLogin()
        {
            SuspendLayout();
            try
            {
                panelSidebar.Visible = false;
                panelTopBar.Visible = false;
                BukaFormDiPanel(new LoginForm(this));
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void TerapkanHakAksesSidebar()
        {
            if (_user == null) return;

            if (_user.CanAccess("View_Laporan"))
            {
                btnLaporan.Text = "Laporan Panen";
            }
            else
            {
                btnLaporan.Text = "Laporan (terkunci)";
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
                menu.BackColor = _sidebarBg;
                menu.ForeColor = _teksMenu;
                menu.Font = new Font("Segoe UI", 10F);
            }

            if (_user != null && !_user.CanAccess("View_Laporan"))
            {
                btnLaporan.ForeColor = _teksTerkunci;
            }

            aktif.BackColor = _sidebarAktifBg;
            aktif.ForeColor = _aksenHijau;
            aktif.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            panelIndikator.Top = aktif.Top;
            panelIndikator.Height = aktif.Height;
            panelIndikator.BringToFront();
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
    }
}
