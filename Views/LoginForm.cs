using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    public partial class LoginForm : Form
    {
        private readonly LoginController _loginController = null!;
        private readonly FormUtama _formUtama = null!;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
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

                    // Pindah ke Pencatatan Hasil Panen di panel utama, bawa data user (untuk pengecekan role)
                    _formUtama.BukaFormDiPanel(new FormPencatatan(user, _formUtama));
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
            panelCard.Left = Math.Max(0, (ClientSize.Width - panelCard.Width) / 2);
            panelCard.Top = Math.Max(0, (ClientSize.Height - panelCard.Height) / 2);
        }
    }
}
