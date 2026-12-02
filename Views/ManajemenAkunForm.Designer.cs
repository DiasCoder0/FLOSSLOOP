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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManajemenAkun));
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelGaris = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnPencatatan = new System.Windows.Forms.Button();
            this.btnAlokasi = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.lblManajemen = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnKeluar = new System.Windows.Forms.Button();

            this.panelKonten = new System.Windows.Forms.Panel();
            this.panelBanner = new System.Windows.Forms.Panel();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblSubJudul = new System.Windows.Forms.Label();

            this.panelRingkasan = new System.Windows.Forms.Panel();
            this.tblKartu = new System.Windows.Forms.TableLayoutPanel();
            this.panelKartu0 = new System.Windows.Forms.Panel();
            this.lblJudulKartu0 = new System.Windows.Forms.Label();
            this.lblNilaiKartu0 = new System.Windows.Forms.Label();
            this.panelKartu1 = new System.Windows.Forms.Panel();
            this.lblJudulKartu1 = new System.Windows.Forms.Label();
            this.lblNilaiKartu1 = new System.Windows.Forms.Label();
            this.panelKartu2 = new System.Windows.Forms.Panel();
            this.lblJudulKartu2 = new System.Windows.Forms.Label();
            this.lblNilaiKartu2 = new System.Windows.Forms.Label();

            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.tblEditor = new System.Windows.Forms.TableLayoutPanel();
            this.fieldNama = new System.Windows.Forms.Panel();
            this.lblNama = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.fieldEmail = new System.Windows.Forms.Panel();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.fieldPassword = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.fieldRole = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblRoleValue = new System.Windows.Forms.Label();
            this.flpAksi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnTambahPegawai = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();

            this.lblDaftar = new System.Windows.Forms.Label();
            this.dgvAkun = new System.Windows.Forms.DataGridView();
            this.kolId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolRole = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelSidebar.SuspendLayout();
            this.panelKonten.SuspendLayout();
            this.panelRingkasan.SuspendLayout();
            this.tblKartu.SuspendLayout();
            this.panelKartu0.SuspendLayout();
            this.panelKartu1.SuspendLayout();
            this.panelKartu2.SuspendLayout();
            this.grpEditor.SuspendLayout();
            this.tblEditor.SuspendLayout();
            this.fieldNama.SuspendLayout();
            this.fieldEmail.SuspendLayout();
            this.fieldPassword.SuspendLayout();
            this.fieldRole.SuspendLayout();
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
            this.panelSidebar.Controls.Add(this.btnAlokasi);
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
            // btnAlokasi
            //
            this.btnAlokasi.BackColor = System.Drawing.Color.White;
            this.btnAlokasi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAlokasi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnAlokasi.FlatAppearance.BorderSize = 0;
            this.btnAlokasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlokasi.ForeColor = System.Drawing.Color.Black;
            this.btnAlokasi.Location = new System.Drawing.Point(0, 124);
            this.btnAlokasi.Name = "btnAlokasi";
            this.btnAlokasi.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnAlokasi.Size = new System.Drawing.Size(219, 64);
            this.btnAlokasi.TabIndex = 7;
            this.btnAlokasi.Text = "Alokasi\nFood Loss";
            this.btnAlokasi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlokasi.UseVisualStyleBackColor = false;
            this.btnAlokasi.Click += new System.EventHandler(this.btnAlokasi_Click);
            this.btnAlokasi.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnAlokasi.Leave += new System.EventHandler(this.TombolSidebar_Leave);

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
            this.panelKonten.Controls.Add(this.panelRingkasan);
            this.panelKonten.Controls.Add(this.lblSubJudul);
            this.panelKonten.Controls.Add(this.lblJudul);
            this.panelKonten.Controls.Add(this.panelBanner);
            this.panelKonten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKonten.Location = new System.Drawing.Point(220, 0);
            this.panelKonten.Name = "panelKonten";
            this.panelKonten.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.panelKonten.Size = new System.Drawing.Size(840, 640);
            this.panelKonten.TabIndex = 1;

            //
            // panelBanner
            //
            this.panelBanner.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelBanner.BackgroundImage");
            this.panelBanner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBanner.Location = new System.Drawing.Point(24, 20);
            this.panelBanner.Name = "panelBanner";
            this.panelBanner.Size = new System.Drawing.Size(792, 72);
            this.panelBanner.TabIndex = 0;

            //
            // lblJudul
            //
            this.lblJudul.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(24, 92);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblJudul.Size = new System.Drawing.Size(792, 38);
            this.lblJudul.TabIndex = 1;
            this.lblJudul.Text = "Manajemen Akun Pengguna";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblSubJudul
            //
            this.lblSubJudul.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubJudul.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubJudul.Location = new System.Drawing.Point(24, 130);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(792, 24);
            this.lblSubJudul.TabIndex = 2;
            this.lblSubJudul.Text = "Kelola akun Pemilik dan Pegawai yang dapat mengakses aplikasi FLOSSLOOP";

            //
            // panelRingkasan
            //
            this.panelRingkasan.Controls.Add(this.tblKartu);
            this.panelRingkasan.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRingkasan.Location = new System.Drawing.Point(24, 154);
            this.panelRingkasan.Name = "panelRingkasan";
            this.panelRingkasan.Padding = new System.Windows.Forms.Padding(0, 6, 0, 10);
            this.panelRingkasan.Size = new System.Drawing.Size(792, 86);
            this.panelRingkasan.TabIndex = 3;

            //
            // tblKartu
            //
            this.tblKartu.ColumnCount = 3;
            this.tblKartu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblKartu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblKartu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblKartu.Controls.Add(this.panelKartu0, 0, 0);
            this.tblKartu.Controls.Add(this.panelKartu1, 1, 0);
            this.tblKartu.Controls.Add(this.panelKartu2, 2, 0);
            this.tblKartu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKartu.Location = new System.Drawing.Point(0, 6);
            this.tblKartu.Name = "tblKartu";
            this.tblKartu.RowCount = 1;
            this.tblKartu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKartu.Size = new System.Drawing.Size(792, 70);
            this.tblKartu.TabIndex = 0;

            //
            // panelKartu0
            //
            this.panelKartu0.BackColor = System.Drawing.Color.White;
            this.panelKartu0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKartu0.Controls.Add(this.lblNilaiKartu0);
            this.panelKartu0.Controls.Add(this.lblJudulKartu0);
            this.panelKartu0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKartu0.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelKartu0.Name = "panelKartu0";
            this.panelKartu0.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            this.lblJudulKartu0.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudulKartu0.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJudulKartu0.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblJudulKartu0.Name = "lblJudulKartu0";
            this.lblJudulKartu0.Size = new System.Drawing.Size(230, 18);
            this.lblJudulKartu0.Text = "Total Akun Terdaftar";

            this.lblNilaiKartu0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNilaiKartu0.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNilaiKartu0.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblNilaiKartu0.Name = "lblNilaiKartu0";
            this.lblNilaiKartu0.Text = "0";
            this.lblNilaiKartu0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // panelKartu1
            //
            this.panelKartu1.BackColor = System.Drawing.Color.White;
            this.panelKartu1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKartu1.Controls.Add(this.lblNilaiKartu1);
            this.panelKartu1.Controls.Add(this.lblJudulKartu1);
            this.panelKartu1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKartu1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.panelKartu1.Name = "panelKartu1";
            this.panelKartu1.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            this.lblJudulKartu1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudulKartu1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJudulKartu1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblJudulKartu1.Name = "lblJudulKartu1";
            this.lblJudulKartu1.Size = new System.Drawing.Size(230, 18);
            this.lblJudulKartu1.Text = "Akun Pemilik";

            this.lblNilaiKartu1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNilaiKartu1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNilaiKartu1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblNilaiKartu1.Name = "lblNilaiKartu1";
            this.lblNilaiKartu1.Text = "0";
            this.lblNilaiKartu1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // panelKartu2
            //
            this.panelKartu2.BackColor = System.Drawing.Color.White;
            this.panelKartu2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKartu2.Controls.Add(this.lblNilaiKartu2);
            this.panelKartu2.Controls.Add(this.lblJudulKartu2);
            this.panelKartu2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKartu2.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelKartu2.Name = "panelKartu2";
            this.panelKartu2.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

            this.lblJudulKartu2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudulKartu2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblJudulKartu2.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblJudulKartu2.Name = "lblJudulKartu2";
            this.lblJudulKartu2.Size = new System.Drawing.Size(230, 18);
            this.lblJudulKartu2.Text = "Akun Pegawai";

            this.lblNilaiKartu2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNilaiKartu2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNilaiKartu2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblNilaiKartu2.Name = "lblNilaiKartu2";
            this.lblNilaiKartu2.Text = "0";
            this.lblNilaiKartu2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // grpEditor
            //
            this.grpEditor.BackColor = System.Drawing.Color.White;
            this.grpEditor.Controls.Add(this.tblEditor);
            this.grpEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEditor.Location = new System.Drawing.Point(24, 240);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.grpEditor.Size = new System.Drawing.Size(792, 196);
            this.grpEditor.TabIndex = 4;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Detail & Kelola Akun";

            //
            // tblEditor
            //
            this.tblEditor.ColumnCount = 2;
            this.tblEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblEditor.Controls.Add(this.fieldNama, 0, 0);
            this.tblEditor.Controls.Add(this.fieldEmail, 1, 0);
            this.tblEditor.Controls.Add(this.fieldPassword, 0, 1);
            this.tblEditor.Controls.Add(this.fieldRole, 1, 1);
            this.tblEditor.Controls.Add(this.flpAksi, 0, 2);
            this.tblEditor.SetColumnSpan(this.flpAksi, 2);
            this.tblEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblEditor.Location = new System.Drawing.Point(12, 27);
            this.tblEditor.Name = "tblEditor";
            this.tblEditor.RowCount = 3;
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tblEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblEditor.Size = new System.Drawing.Size(768, 159);
            this.tblEditor.TabIndex = 0;

            //
            // fieldNama
            //
            this.fieldNama.Controls.Add(this.txtNama);
            this.fieldNama.Controls.Add(this.lblNama);
            this.fieldNama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldNama.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.fieldNama.Name = "fieldNama";

            this.lblNama.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNama.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(370, 20);
            this.lblNama.Text = "Nama Lengkap";

            this.txtNama.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNama.Name = "txtNama";
            this.txtNama.TabIndex = 0;

            //
            // fieldEmail
            //
            this.fieldEmail.Controls.Add(this.txtEmail);
            this.fieldEmail.Controls.Add(this.lblEmail);
            this.fieldEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldEmail.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.fieldEmail.Name = "fieldEmail";

            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(370, 20);
            this.lblEmail.Text = "Alamat Email";

            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 1;

            //
            // fieldPassword
            //
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Controls.Add(this.lblPassword);
            this.fieldPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPassword.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.fieldPassword.Name = "fieldPassword";

            this.lblPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(370, 20);
            this.lblPassword.Text = "Password (kosongkan jika tidak diganti)";

            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Masukkan password baru...";
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            //
            // fieldRole
            //
            this.fieldRole.Controls.Add(this.lblRoleValue);
            this.fieldRole.Controls.Add(this.lblRole);
            this.fieldRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldRole.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.fieldRole.Name = "fieldRole";

            this.lblRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(370, 20);
            this.lblRole.Text = "Role Akun";

            this.lblRoleValue.AutoSize = false;
            this.lblRoleValue.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblRoleValue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRoleValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblRoleValue.Height = 28;
            this.lblRoleValue.Name = "lblRoleValue";
            this.lblRoleValue.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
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
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(155, 34);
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
            this.btnTambahPegawai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTambahPegawai.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnTambahPegawai.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnTambahPegawai.Name = "btnTambahPegawai";
            this.btnTambahPegawai.Size = new System.Drawing.Size(150, 34);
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
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(0);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(115, 34);
            this.btnHapus.TabIndex = 2;
            this.btnHapus.Text = "Hapus Akun";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);

            //
            // lblDaftar
            //
            this.lblDaftar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDaftar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDaftar.Location = new System.Drawing.Point(24, 436);
            this.lblDaftar.Name = "lblDaftar";
            this.lblDaftar.Padding = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblDaftar.Size = new System.Drawing.Size(792, 34);
            this.lblDaftar.TabIndex = 5;
            this.lblDaftar.Text = "Daftar Akun";

            //
            // dgvAkun
            //
            this.dgvAkun.AllowUserToAddRows = false;
            this.dgvAkun.AllowUserToDeleteRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 247);
            this.dgvAkun.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvAkun.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAkun.BackgroundColor = System.Drawing.Color.White;
            this.dgvAkun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAkun.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAkun.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAkun.ColumnHeadersHeight = 36;
            this.dgvAkun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAkun.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.kolId,
                this.kolNama,
                this.kolEmail,
                this.kolRole
            });
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.dgvAkun.DefaultCellStyle = cellStyle;
            this.dgvAkun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAkun.EnableHeadersVisualStyles = false;
            this.dgvAkun.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvAkun.Location = new System.Drawing.Point(24, 470);
            this.dgvAkun.MultiSelect = false;
            this.dgvAkun.Name = "dgvAkun";
            this.dgvAkun.ReadOnly = true;
            this.dgvAkun.RowHeadersVisible = false;
            this.dgvAkun.RowTemplate.Height = 36;
            this.dgvAkun.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAkun.Size = new System.Drawing.Size(792, 150);
            this.dgvAkun.TabIndex = 6;
            this.dgvAkun.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAkun_CellClick);

            //
            // Columns
            //
            this.kolId.FillWeight = 30F;
            this.kolId.HeaderText = "ID";
            this.kolId.Name = "kolId";
            this.kolId.ReadOnly = true;

            this.kolNama.FillWeight = 115F;
            this.kolNama.HeaderText = "Nama";
            this.kolNama.Name = "kolNama";
            this.kolNama.ReadOnly = true;

            this.kolEmail.FillWeight = 145F;
            this.kolEmail.HeaderText = "Email";
            this.kolEmail.Name = "kolEmail";
            this.kolEmail.ReadOnly = true;

            this.kolRole.FillWeight = 65F;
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
            this.panelRingkasan.ResumeLayout(false);
            this.tblKartu.ResumeLayout(false);
            this.panelKartu0.ResumeLayout(false);
            this.panelKartu1.ResumeLayout(false);
            this.panelKartu2.ResumeLayout(false);
            this.grpEditor.ResumeLayout(false);
            this.tblEditor.ResumeLayout(false);
            this.fieldNama.ResumeLayout(false);
            this.fieldNama.PerformLayout();
            this.fieldEmail.ResumeLayout(false);
            this.fieldEmail.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.fieldRole.ResumeLayout(false);
            this.flpAksi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAkun)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Button btnAlokasi;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Label lblManajemen;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel panelKonten;
        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSubJudul;
        private System.Windows.Forms.Panel panelRingkasan;
        private System.Windows.Forms.TableLayoutPanel tblKartu;
        private System.Windows.Forms.Panel panelKartu0;
        private System.Windows.Forms.Label lblJudulKartu0;
        private System.Windows.Forms.Label lblNilaiKartu0;
        private System.Windows.Forms.Panel panelKartu1;
        private System.Windows.Forms.Label lblJudulKartu1;
        private System.Windows.Forms.Label lblNilaiKartu1;
        private System.Windows.Forms.Panel panelKartu2;
        private System.Windows.Forms.Label lblJudulKartu2;
        private System.Windows.Forms.Label lblNilaiKartu2;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.TableLayoutPanel tblEditor;
        private System.Windows.Forms.Panel fieldNama;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Panel fieldEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel fieldPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel fieldRole;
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
