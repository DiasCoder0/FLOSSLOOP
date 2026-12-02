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
        private readonly Color _garisNormal = Color.FromArgb(203, 213, 225);
        private readonly Color _garisFokus = Color.FromArgb(62, 102, 42);

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;

            UiHelper.TerapkanRounded(btnLogin, _garisFokus, 10);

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
            panelKanan.Width = Math.Max(380, ClientSize.Width / 2);
            panelKanan.Height = ClientSize.Height;
            panelKanan.BringToFront();

            panelCard.Left = Math.Max(0, (panelKanan.ClientSize.Width - panelCard.Width) / 2);
            panelCard.Top = Math.Max(0, (panelKanan.ClientSize.Height - panelCard.Height) / 2);

            int mulaiKanan = panelKanan.Width;
            int lebarKanan = Math.Max(0, ClientSize.Width - mulaiKanan);
            lblWelcome.Left = mulaiKanan + Math.Max(0, (lebarKanan - lblWelcome.Width) / 2);
            lblWelcome.Top = Math.Max(20, (int)(ClientSize.Height * 0.20));

            panelKiri.Invalidate();
        }

        /// <summary>Gambar ilustrasi memenuhi 100% panelKiri secara proporsional; setengah kiri tertutup panel login.</summary>
        private void panelKiri_Paint(object? sender, PaintEventArgs e)
        {
            Image? img = panelKiri.BackgroundImage;
            if (img == null || panelKiri.Width <= 0 || panelKiri.Height <= 0) return;

            float scaleX = (float)panelKiri.Width / img.Width;
            float scaleY = (float)panelKiri.Height / img.Height;
            float scale = Math.Max(scaleX, scaleY);

            int drawW = (int)Math.Ceiling(img.Width * scale);
            int drawH = (int)Math.Ceiling(img.Height * scale);
            int drawX = (panelKiri.Width - drawW) / 2;
            int drawY = (panelKiri.Height - drawH) / 2;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(img, drawX, drawY, drawW, drawH);
        }
    }
}
