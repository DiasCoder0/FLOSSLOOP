namespace FLOSSLOOP.Views
{
    partial class FormManajemenAkun
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelGaris = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnPencatatan = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.lblManajemen = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnKeluar = new System.Windows.Forms.Button();

            this.panelKonten = new System.Windows.Forms.Panel();
            this.lblJudul = new System.Windows.Forms.Label();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.tblEditor = new System.Windows.Forms.TableLayoutPanel();
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblRoleValue = new System.Windows.Forms.Label();
            this.flpAksi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTambahPegawai = new System.Windows.Forms.Button();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.lblDaftar = new System.Windows.Forms.Label();
            this.dgvAkun = new System.Windows.Forms.DataGridView();
            this.kolId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolRole = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelSidebar.SuspendLayout();
            this.panelKonten.SuspendLayout();
            this.grpEditor.SuspendLayout();
            this.tblEditor.SuspendLayout();
            this.flpAksi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAkun)).BeginInit();
            this.SuspendLayout();

            //
            // panelSidebar
            //
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.panelGaris);
            this.panelSidebar.Controls.Add(this.lblManajemen);
            this.panelSidebar.Controls.Add(this.btnLaporan);
            this.panelSidebar.Controls.Add(this.btnPencatatan);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Controls.Add(this.lblUser);
            this.panelSidebar.Controls.Add(this.btnKeluar);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 640);
            this.panelSidebar.TabIndex = 0;

            //
            // panelGaris
            //
            this.panelGaris.BackColor = System.Drawing.Color.Silver;
            this.panelGaris.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelGaris.Location = new System.Drawing.Point(219, 0);
            this.panelGaris.Name = "panelGaris";
            this.panelGaris.Size = new System.Drawing.Size(1, 640);
            this.panelGaris.TabIndex = 6;

            //
            // lblLogo
            //
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblLogo.Size = new System.Drawing.Size(219, 60);
            this.lblLogo.TabIndex = 5;
            this.lblLogo.Text = "FLOSSLOOP";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // btnPencatatan
            //
            this.btnPencatatan.BackColor = System.Drawing.Color.White;
            this.btnPencatatan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPencatatan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPencatatan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnPencatatan.FlatAppearance.BorderSize = 0;
            this.btnPencatatan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPencatatan.ForeColor = System.Drawing.Color.Black;
            this.btnPencatatan.Location = new System.Drawing.Point(0, 60);
            this.btnPencatatan.Name = "btnPencatatan";
            this.btnPencatatan.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnPencatatan.Size = new System.Drawing.Size(219, 64);
            this.btnPencatatan.TabIndex = 0;
            this.btnPencatatan.Text = "Pencatatan\nHasil Panen";
            this.btnPencatatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPencatatan.UseVisualStyleBackColor = false;
            this.btnPencatatan.Click += new System.EventHandler(this.btnPencatatan_Click);
            this.btnPencatatan.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnPencatatan.Leave += new System.EventHandler(this.TombolSidebar_Leave);

            //
            // btnLaporan
            //
            this.btnLaporan.BackColor = System.Drawing.Color.White;
            this.btnLaporan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLaporan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLaporan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnLaporan.FlatAppearance.BorderSize = 0;
            this.btnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLaporan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnLaporan.Location = new System.Drawing.Point(0, 124);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLaporan.Size = new System.Drawing.Size(219, 64);
            this.btnLaporan.TabIndex = 1;
            this.btnLaporan.Text = "Laporan Hasil Panen";
            this.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);
            this.btnLaporan.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnLaporan.Leave += new System.EventHandler(this.TombolSidebar_Leave);

            //
            // lblManajemen
            //
            this.lblManajemen.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblManajemen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblManajemen.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblManajemen.Location = new System.Drawing.Point(0, 188);
            this.lblManajemen.Name = "lblManajemen";
            this.lblManajemen.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblManajemen.Size = new System.Drawing.Size(219, 64);
            this.lblManajemen.TabIndex = 2;
            this.lblManajemen.Text = "Manajemen Akun";
            this.lblManajemen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblUser
            //
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUser.Location = new System.Drawing.Point(0, 540);
            this.lblUser.Name = "lblUser";
            this.lblUser.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblUser.Size = new System.Drawing.Size(219, 52);
            this.lblUser.TabIndex = 4;
            this.lblUser.Text = "Nama User\n(Role)";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // btnKeluar
            //
            this.btnKeluar.BackColor = System.Drawing.Color.White;
            this.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeluar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnKeluar.FlatAppearance.BorderSize = 0;
            this.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeluar.Location = new System.Drawing.Point(0, 592);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnKeluar.Size = new System.Drawing.Size(219, 48);
            this.btnKeluar.TabIndex = 3;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            this.btnKeluar.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnKeluar.Leave += new System.EventHandler(this.TombolSidebar_Leave);

            //
            // panelKonten
            //
            this.panelKonten.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelKonten.Controls.Add(this.dgvAkun);
            this.panelKonten.Controls.Add(this.lblDaftar);
            this.panelKonten.Controls.Add(this.grpEditor);
            this.panelKonten.Controls.Add(this.lblJudul);
            this.panelKonten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKonten.Location = new System.Drawing.Point(220, 0);
            this.panelKonten.Name = "panelKonten";
            this.panelKonten.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.panelKonten.Size = new System.Drawing.Size(840, 640);
            this.panelKonten.TabIndex = 1;

            //
            // lblJudul
            //
            this.lblJudul.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(24, 20);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(792, 42);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Manajemen Akun Pengguna";

            //
            // grpEditor
            //
            this.grpEditor.BackColor = System.Drawing.Color.White;
            this.grpEditor.Controls.Add(this.tblEditor);
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditor.Location = new System.Drawing.Point(24, 62);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Padding = new System.Windows.Forms.Padding(12);
            this.grpEditor.Size = new System.Drawing.Size(792, 215);
            this.grpEditor.TabIndex = 1;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Detail & Kelola Akun";

            //
            // tblEditor
            //
            this.tblEditor.ColumnCount = 2;
            this.tblEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tblEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblEditor.Controls.Add(this.lblNama, 0, 0);
            this.tblEditor.Controls.Add(this.txtNama, 1, 0);
            this.tblEditor.Controls.Add(this.lblEmail, 0, 1);
            this.tblEditor.Controls.Add(this.txtEmail, 1, 1);
            this.tblEditor.Controls.Add(this.lblPassword, 0, 2);
            this.tblEditor.Controls.Add(this.txtPassword, 1, 2);
            this.tblEditor.Controls.Add(this.lblRole, 0, 3);
            this.tblEditor.Controls.Add(this.lblRoleValue, 1, 3);
            this.tblEditor.Controls.Add(this.flpAksi, 1, 4);
            this.tblEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblEditor.Location = new System.Drawing.Point(12, 31);
            this.tblEditor.Name = "tblEditor";
            this.tblEditor.RowCount = 5;
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblEditor.Size = new System.Drawing.Size(768, 172);
            this.tblEditor.TabIndex = 0;

            //
            // lblNama
            //
            this.lblNama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNama.Name = "lblNama";
            this.lblNama.Text = "Nama";
            this.lblNama.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // txtNama
            //
            this.txtNama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNama.Name = "txtNama";
            this.txtNama.TabIndex = 0;

            //
            // lblEmail
            //
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 1;

            //
            // lblPassword
            //
            this.lblPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // txtPassword
            //
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Kosongkan jika tidak ingin mengganti password";
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            //
            // lblRole
            //
            this.lblRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Role";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblRoleValue
            //
            this.lblRoleValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoleValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRoleValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblRoleValue.Name = "lblRoleValue";
            this.lblRoleValue.Text = "-";
            this.lblRoleValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // flpAksi
            //
            this.flpAksi.Controls.Add(this.btnSimpan);
            this.flpAksi.Controls.Add(this.btnTambahPegawai);
            this.flpAksi.Controls.Add(this.btnHapus);
            this.flpAksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAksi.Name = "flpAksi";
            this.flpAksi.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpAksi.TabIndex = 3;

            //
            // btnSimpan
            //
            this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpan.FlatAppearance.BorderSize = 0;
            this.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(150, 34);
            this.btnSimpan.TabIndex = 0;
            this.btnSimpan.Text = "Simpan Perubahan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);

            //
            // btnTambahPegawai
            //
            this.btnTambahPegawai.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.btnTambahPegawai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTambahPegawai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnTambahPegawai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTambahPegawai.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnTambahPegawai.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTambahPegawai.Name = "btnTambahPegawai";
            this.btnTambahPegawai.Size = new System.Drawing.Size(145, 34);
            this.btnTambahPegawai.TabIndex = 1;
            this.btnTambahPegawai.Text = "+ Tambah Pegawai";
            this.btnTambahPegawai.UseVisualStyleBackColor = false;
            this.btnTambahPegawai.Click += new System.EventHandler(this.btnTambahPegawai_Click);

            //
            // btnHapus
            //
            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHapus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(0);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(110, 34);
            this.btnHapus.TabIndex = 2;
            this.btnHapus.Text = "Hapus Akun";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            //
            // lblDaftar
            //
            this.lblDaftar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDaftar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDaftar.Location = new System.Drawing.Point(24, 277);
            this.lblDaftar.Name = "lblDaftar";
            this.lblDaftar.Padding = new System.Windows.Forms.Padding(0, 12, 0, 4);
            this.lblDaftar.Size = new System.Drawing.Size(792, 38);
            this.lblDaftar.TabIndex = 2;
            this.lblDaftar.Text = "Daftar Akun";

            //
            // dgvAkun
            //
            this.dgvAkun.AllowUserToAddRows = false;
            this.dgvAkun.AllowUserToDeleteRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 245);
            this.dgvAkun.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvAkun.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAkun.BackgroundColor = System.Drawing.Color.White;
            this.dgvAkun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAkun.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAkun.ColumnHeadersHeight = 36;
            this.dgvAkun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAkun.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.kolId,
                this.kolNama,
                this.kolEmail,
                this.kolRole
            });
            this.dgvAkun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAkun.EnableHeadersVisualStyles = false;
            this.dgvAkun.Location = new System.Drawing.Point(24, 315);
            this.dgvAkun.MultiSelect = false;
            this.dgvAkun.Name = "dgvAkun";
            this.dgvAkun.ReadOnly = true;
            this.dgvAkun.RowHeadersVisible = false;
            this.dgvAkun.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAkun.Size = new System.Drawing.Size(792, 305);
            this.dgvAkun.TabIndex = 3;
            this.dgvAkun.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAkun_CellClick);

            //
            // Columns
            //
            this.kolId.FillWeight = 35F;
            this.kolId.HeaderText = "ID";
            this.kolId.Name = "kolId";
            this.kolId.ReadOnly = true;

            this.kolNama.FillWeight = 110F;
            this.kolNama.HeaderText = "Nama";
            this.kolNama.Name = "kolNama";
            this.kolNama.ReadOnly = true;

            this.kolEmail.FillWeight = 140F;
            this.kolEmail.HeaderText = "Email";
            this.kolEmail.Name = "kolEmail";
            this.kolEmail.ReadOnly = true;

            this.kolRole.FillWeight = 70F;
            this.kolRole.HeaderText = "Role";
            this.kolRole.Name = "kolRole";
            this.kolRole.ReadOnly = true;

            //
            // FormManajemenAkun
            //
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.panelKonten);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormManajemenAkun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP - Manajemen Akun";

            this.panelSidebar.ResumeLayout(false);
            this.panelKonten.ResumeLayout(false);
            this.grpEditor.ResumeLayout(false);
            this.tblEditor.ResumeLayout(false);
            this.tblEditor.PerformLayout();
            this.flpAksi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAkun)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Label lblManajemen;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel panelKonten;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.TableLayoutPanel tblEditor;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblRoleValue;
        private System.Windows.Forms.FlowLayoutPanel flpAksi;
        private System.Windows.Forms.Button btnTambahPegawai;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Label lblDaftar;
        private System.Windows.Forms.DataGridView dgvAkun;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolId;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolRole;
    }
}
