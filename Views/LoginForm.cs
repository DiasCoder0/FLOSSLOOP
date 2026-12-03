using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    public partial class LoginForm : Form
    {
        private readonly LoginController _loginController = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly Color _garisNormal = Color.FromArgb(75, 85, 99);
        private readonly Color _garisFokus = Color.FromArgb(78, 102, 62);
        private readonly Image? _bgImage;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;

            _bgImage = panelKiri.BackgroundImage;
            panelKiri.BackgroundImage = null;
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(panelKiri, true);

            UiHelper.TerapkanRounded(btnLogin, _garisFokus, 8);
            UiHelper.TerapkanRoundedKiri(panelKanan, 28);

            txtEmail.Enter += delegate
            {
                garisEmail.BackColor = _garisFokus;
                garisEmail.Height = 2;
            };
            txtEmail.Leave += delegate
            {
                garisEmail.BackColor = _garisNormal;
                garisEmail.Height = 1;
            };
            txtPassword.Enter += delegate
            {
                garisPassword.BackColor = _garisFokus;
                garisPassword.Height = 2;
            };
            txtPassword.Leave += delegate
            {
                garisPassword.BackColor = _garisNormal;
                garisPassword.Height = 1;
            };

            panelKiri.Paint += panelKiri_Paint;
        }

        public LoginForm(FormUtama formUtama) : this()
        {
            _formUtama = formUtama;
            _loginController = new LoginController();
        }

        // 2. Fungsi ini otomatis jalan saat tombol hijau di desain diklik
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                // Mengambil teks dari desain (txtEmail & txtPassword) lalu dikirim ke database via Controller
                User? user = _loginController.Login(txtEmail.Text, txtPassword.Text);

                if (user != null)
                {
                    MessageBox.Show($"Selamat datang, {user.Nama} ({user.Role})!", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Pindah ke Pencatatan Hasil Panen dan aktifkan sidebar di FormUtama
                    _formUtama.MulaiSesi(user);
                }
                else
                {
                    MessageBox.Show("Email atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal terhubung ke database: {ex.Message}", "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            PusatkanKartu();
        }

        private void LoginForm_Resize(object? sender, EventArgs e)
        {
            PusatkanKartu();
        }

        private void PusatkanKartu()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            int lebarKanan = Math.Max(400, ClientSize.Width / 2);
            panelKanan.SuspendLayout();
            panelKanan.Width = lebarKanan;
            panelKanan.Height = ClientSize.Height;
            panelKanan.Left = Math.Max(0, ClientSize.Width - lebarKanan);
            panelKanan.Top = 0;

            lblBrand.Left = panelKanan.ClientSize.Width - lblBrand.Width - 28;
            lblBrand.Top = 22;

            panelCard.Left = Math.Max(0, (panelKanan.ClientSize.Width - panelCard.Width) / 2);
            panelCard.Top = Math.Max(0, (panelKanan.ClientSize.Height - panelCard.Height) / 2);
            panelKanan.ResumeLayout(true);

            panelKiri.Invalidate();
        }

        /// <summary>Gambar ilustrasi di area kiri secara proporsional (cover) termasuk di balik lengkungan kiri panelKanan.</summary>
        private void panelKiri_Paint(object? sender, PaintEventArgs e)
        {
            Image? img = _bgImage;
            if (img == null || panelKiri.Width <= 0 || panelKiri.Height <= 0) return;

            int targetW = Math.Min(panelKiri.Width, panelKanan.Left + 36);
            int targetH = panelKiri.Height;
            if (targetW <= 0 || targetH <= 0) return;

            float scaleX = (float)targetW / img.Width;
            float scaleY = (float)targetH / img.Height;
            float scale = Math.Max(scaleX, scaleY);

            int drawW = (int)Math.Ceiling(img.Width * scale);
            int drawH = (int)Math.Ceiling(img.Height * scale);
            int drawX = (targetW - drawW) / 2;
            int drawY = (targetH - drawH) / 2;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(img, drawX, drawY, drawW, drawH);
        }
    }
}
