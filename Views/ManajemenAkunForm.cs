using System.Drawing;
using FLOSSLOOP.Models;
using FLOSSLOOP.Repositories;

namespace FLOSSLOOP.Views
{
    public class ManajemenAkunControl : UserControl
    {
        private readonly User _currentUser;
        private readonly UserRepository _repository = new UserRepository();
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtNama = new TextBox();
        private readonly TextBox _txtEmail = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Label _lblRole = new Label();
        private readonly Button _btnNewEmployee = new Button();
        private int _selectedAccountId;

        public ManajemenAkunControl(User currentUser)
        {
            _currentUser = currentUser;
            Dock = DockStyle.Fill;
            Font = new Font("Segoe UI", 10F);

            BuildUi();
            Load += (_, _) => LoadAccounts();
        }

        private void BuildUi()
        {
            var title = new Label
            {
                Text = _currentUser.Role == "Pemilik"
                    ? "Manajemen Akun - Pemilik"
                    : "Profil Akun Saya - Pegawai",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Padding = new Padding(12, 8, 0, 0)
            };
            Controls.Add(title);

            _grid.Dock = DockStyle.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoGenerateColumns = false;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", Width = 50 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nama", Width = 190 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", Width = 240 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Role", Width = 120 });
            _grid.CellClick += Grid_CellClick;
            Controls.Add(_grid);

            var editor = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 175,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(12),
                AutoSize = false
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddEditorRow(editor, 0, "Nama", _txtNama);
            AddEditorRow(editor, 1, "Email", _txtEmail);
            AddEditorRow(editor, 2, "Password", _txtPassword);
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.PlaceholderText = "Kosongkan jika tidak ingin mengganti password";
            AddEditorRow(editor, 3, "Role", _lblRole);

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            _btnNewEmployee.Text = "Tambah Pegawai";
            _btnNewEmployee.AutoSize = true;
            _btnNewEmployee.Click += (_, _) => PrepareNewEmployee();
            _btnNewEmployee.Visible = _currentUser.Role == "Pemilik";
            actions.Controls.Add(_btnNewEmployee);

            var save = new Button { Text = "Simpan Perubahan", AutoSize = true };
            save.Click += (_, _) => SaveAccount();
            actions.Controls.Add(save);

            editor.Controls.Add(actions, 1, 4);

            Controls.Add(editor);
        }

        private static void AddEditorRow(TableLayoutPanel panel, int row, string labelText, Control control)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.Controls.Add(new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control, 1, row);
        }

        private void LoadAccounts()
        {
            try
            {
                _grid.Rows.Clear();
                foreach (var account in _repository.GetAccounts(_currentUser))
                {
                    int row = _grid.Rows.Add(account.Id, account.Nama, account.Email, account.Role);
                    _grid.Rows[row].Tag = account;
                }

                if (_grid.Rows.Count > 0)
                {
                    _grid.Rows[0].Selected = true;
                    SelectAccount((User)_grid.Rows[0].Tag!);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat akun: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _grid.Rows[e.RowIndex].Tag is User account)
            {
                SelectAccount(account);
            }
        }

        private void SelectAccount(User account)
        {
            _selectedAccountId = account.Id;
            _txtNama.Text = account.Nama;
            _txtEmail.Text = account.Email;
            _txtPassword.Clear();
            _lblRole.Text = account.Role;
        }

        private void PrepareNewEmployee()
        {
            if (_currentUser.Role != "Pemilik")
            {
                throw new UnauthorizedAccessException("Hanya Pemilik yang dapat menambahkan Pegawai.");
            }

            _selectedAccountId = 0;
            _txtNama.Clear();
            _txtEmail.Clear();
            _txtPassword.Clear();
            _lblRole.Text = "Pegawai";
            _txtNama.Focus();
        }

        private void SaveAccount()
        {
            try
            {
                string nama = _txtNama.Text.Trim();
                string email = _txtEmail.Text.Trim();
                string password = _txtPassword.Text;

                if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(email))
                {
                    throw new ArgumentException("Nama dan email wajib diisi.");
                }

                if (_selectedAccountId == 0)
                {
                    if (_currentUser.Role != "Pemilik")
                    {
                        throw new UnauthorizedAccessException("Hanya Pemilik yang dapat menambahkan Pegawai.");
                    }

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        throw new ArgumentException("Password wajib diisi untuk akun baru.");
                    }

                    _repository.AddEmployee(nama, email, password);
                    MessageBox.Show("Akun Pegawai berhasil ditambahkan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _repository.UpdateAccount(_currentUser, _selectedAccountId, nama, email, password);
                    MessageBox.Show("Akun berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadAccounts();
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
                MessageBox.Show($"Gagal menyimpan akun: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
