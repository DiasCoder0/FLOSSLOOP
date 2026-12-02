namespace FLOSSLOOP.Views
{
    partial class FormAlokasiFoodLoss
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAlokasiFoodLoss));
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelGaris = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnPencatatan = new System.Windows.Forms.Button();
            this.lblAlokasi = new System.Windows.Forms.Label();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnManajemen = new System.Windows.Forms.Button();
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
            this.lblTotalFoodLoss = new System.Windows.Forms.Label();
            this.panelKartu1 = new System.Windows.Forms.Panel();
            this.lblJudulKartu1 = new System.Windows.Forms.Label();
            this.lblTotalKompos = new System.Windows.Forms.Label();
            this.panelKartu2 = new System.Windows.Forms.Panel();
            this.lblJudulKartu2 = new System.Windows.Forms.Label();
            this.lblTotalPakan = new System.Windows.Forms.Label();

            this.grpAlokasi = new System.Windows.Forms.GroupBox();
            this.lblInfoPanen = new System.Windows.Forms.Label();
            this.tblInput = new System.Windows.Forms.TableLayoutPanel();
            this.fieldPersenKompos = new System.Windows.Forms.Panel();
            this.lblPersenKompos = new System.Windows.Forms.Label();
            this.txtPersenKompos = new System.Windows.Forms.TextBox();
            this.fieldPersenPakan = new System.Windows.Forms.Panel();
            this.lblPersenPakan = new System.Windows.Forms.Label();
            this.txtPersenPakan = new System.Windows.Forms.TextBox();
            this.fieldStatusPersen = new System.Windows.Forms.Panel();
            this.lblJudulStatusPersen = new System.Windows.Forms.Label();
            this.lblStatusPersen = new System.Windows.Forms.Label();
            this.fieldKomposKg = new System.Windows.Forms.Panel();
            this.lblKomposKg = new System.Windows.Forms.Label();
            this.txtKomposKg = new System.Windows.Forms.TextBox();
            this.fieldPakanKg = new System.Windows.Forms.Panel();
            this.lblPakanKg = new System.Windows.Forms.Label();
            this.txtPakanKg = new System.Windows.Forms.TextBox();
            this.fieldSisaKg = new System.Windows.Forms.Panel();
            this.lblSisaKg = new System.Windows.Forms.Label();
            this.txtSisaKg = new System.Windows.Forms.TextBox();
            this.flpAksi = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSimpanAlokasi = new System.Windows.Forms.Button();
            this.btnResetAlokasi = new System.Windows.Forms.Button();

            this.lblDaftar = new System.Windows.Forms.Label();
            this.dgvAlokasi = new System.Windows.Forms.DataGridView();
            this.kolNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolTanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolKomoditas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolLokasi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolFoodLoss = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolKompos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolPakan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolSisa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelSidebar.SuspendLayout();
            this.panelKonten.SuspendLayout();
            this.panelRingkasan.SuspendLayout();
            this.tblKartu.SuspendLayout();
            this.panelKartu0.SuspendLayout();
            this.panelKartu1.SuspendLayout();
            this.panelKartu2.SuspendLayout();
            this.grpAlokasi.SuspendLayout();
            this.tblInput.SuspendLayout();
            this.fieldPersenKompos.SuspendLayout();
            this.fieldPersenPakan.SuspendLayout();
            this.fieldStatusPersen.SuspendLayout();
            this.fieldKomposKg.SuspendLayout();
            this.fieldPakanKg.SuspendLayout();
            this.fieldSisaKg.SuspendLayout();
            this.flpAksi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlokasi)).BeginInit();
            this.SuspendLayout();

            //
            // panelSidebar
            //
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.panelGaris);
            this.panelSidebar.Controls.Add(this.btnManajemen);
            this.panelSidebar.Controls.Add(this.btnLaporan);
            this.panelSidebar.Controls.Add(this.lblAlokasi);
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
            this.panelGaris.TabIndex = 7;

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
            this.lblLogo.TabIndex = 6;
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
            // lblAlokasi
            //
            this.lblAlokasi.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblAlokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAlokasi.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblAlokasi.Location = new System.Drawing.Point(0, 124);
            this.lblAlokasi.Name = "lblAlokasi";
            this.lblAlokasi.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblAlokasi.Size = new System.Drawing.Size(219, 64);
            this.lblAlokasi.TabIndex = 1;
            this.lblAlokasi.Text = "Alokasi\nFood Loss";
            this.lblAlokasi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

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
            this.btnLaporan.Location = new System.Drawing.Point(0, 188);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLaporan.Size = new System.Drawing.Size(219, 64);
            this.btnLaporan.TabIndex = 2;
            this.btnLaporan.Text = "Laporan Hasil Panen";
            this.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);
            this.btnLaporan.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnLaporan.Leave += new System.EventHandler(this.TombolSidebar_Leave);

            //
            // btnManajemen
            //
            this.btnManajemen.BackColor = System.Drawing.Color.White;
            this.btnManajemen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManajemen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManajemen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnManajemen.FlatAppearance.BorderSize = 0;
            this.btnManajemen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManajemen.ForeColor = System.Drawing.Color.Black;
            this.btnManajemen.Location = new System.Drawing.Point(0, 252);
            this.btnManajemen.Name = "btnManajemen";
            this.btnManajemen.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnManajemen.Size = new System.Drawing.Size(219, 64);
            this.btnManajemen.TabIndex = 3;
            this.btnManajemen.Text = "Manajemen Akun";
            this.btnManajemen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManajemen.UseVisualStyleBackColor = false;
            this.btnManajemen.Click += new System.EventHandler(this.btnManajemen_Click);
            this.btnManajemen.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnManajemen.Leave += new System.EventHandler(this.TombolSidebar_Leave);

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
            this.lblUser.TabIndex = 5;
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
            this.btnKeluar.TabIndex = 4;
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
            this.panelKonten.Controls.Add(this.dgvAlokasi);
            this.panelKonten.Controls.Add(this.lblDaftar);
            this.panelKonten.Controls.Add(this.grpAlokasi);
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
            this.lblJudul.Text = "Alokasi Food Loss";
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
            this.lblSubJudul.Text = "Hitung dan simpan pembagian sisa produksi (food loss) menjadi pupuk kompos dan pakan ternak";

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
            this.panelKartu0.Controls.Add(this.lblTotalFoodLoss);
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
            this.lblJudulKartu0.Text = "Total Food Loss (kg)";

            this.lblTotalFoodLoss.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalFoodLoss.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalFoodLoss.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblTotalFoodLoss.Name = "lblTotalFoodLoss";
            this.lblTotalFoodLoss.Text = "0.0";
            this.lblTotalFoodLoss.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // panelKartu1
            //
            this.panelKartu1.BackColor = System.Drawing.Color.White;
            this.panelKartu1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKartu1.Controls.Add(this.lblTotalKompos);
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
            this.lblJudulKartu1.Text = "Total Pupuk Kompos (kg)";

            this.lblTotalKompos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalKompos.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalKompos.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblTotalKompos.Name = "lblTotalKompos";
            this.lblTotalKompos.Text = "0.0";
            this.lblTotalKompos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // panelKartu2
            //
            this.panelKartu2.BackColor = System.Drawing.Color.White;
            this.panelKartu2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelKartu2.Controls.Add(this.lblTotalPakan);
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
            this.lblJudulKartu2.Text = "Total Pakan Ternak (kg)";

            this.lblTotalPakan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalPakan.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalPakan.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.lblTotalPakan.Name = "lblTotalPakan";
            this.lblTotalPakan.Text = "0.0";
            this.lblTotalPakan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // grpAlokasi
            //
            this.grpAlokasi.BackColor = System.Drawing.Color.White;
            this.grpAlokasi.Controls.Add(this.tblInput);
            this.grpAlokasi.Controls.Add(this.lblInfoPanen);
            this.grpAlokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAlokasi.Location = new System.Drawing.Point(24, 240);
            this.grpAlokasi.Name = "grpAlokasi";
            this.grpAlokasi.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
            this.grpAlokasi.Size = new System.Drawing.Size(792, 224);
            this.grpAlokasi.TabIndex = 4;
            this.grpAlokasi.TabStop = false;
            this.grpAlokasi.Text = "Kalkulasi Alokasi Food Loss";

            //
            // lblInfoPanen
            //
            this.lblInfoPanen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoPanen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInfoPanen.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblInfoPanen.Name = "lblInfoPanen";
            this.lblInfoPanen.Size = new System.Drawing.Size(768, 26);
            this.lblInfoPanen.Text = "Pilih salah satu baris data panen di bawah untuk menghitung alokasi.";
            this.lblInfoPanen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // tblInput
            //
            this.tblInput.ColumnCount = 3;
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tblInput.Controls.Add(this.fieldPersenKompos, 0, 0);
            this.tblInput.Controls.Add(this.fieldPersenPakan, 1, 0);
            this.tblInput.Controls.Add(this.fieldStatusPersen, 2, 0);
            this.tblInput.Controls.Add(this.fieldKomposKg, 0, 1);
            this.tblInput.Controls.Add(this.fieldPakanKg, 1, 1);
            this.tblInput.Controls.Add(this.fieldSisaKg, 2, 1);
            this.tblInput.Controls.Add(this.flpAksi, 0, 2);
            this.tblInput.SetColumnSpan(this.flpAksi, 3);
            this.tblInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInput.Name = "tblInput";
            this.tblInput.RowCount = 3;
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblInput.TabIndex = 0;

            //
            // fieldPersenKompos
            //
            this.fieldPersenKompos.Controls.Add(this.txtPersenKompos);
            this.fieldPersenKompos.Controls.Add(this.lblPersenKompos);
            this.fieldPersenKompos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPersenKompos.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.fieldPersenKompos.Name = "fieldPersenKompos";

            this.lblPersenKompos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPersenKompos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPersenKompos.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPersenKompos.Name = "lblPersenKompos";
            this.lblPersenKompos.Size = new System.Drawing.Size(240, 22);
            this.lblPersenKompos.Text = "Pupuk Kompos (%)";

            this.txtPersenKompos.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPersenKompos.Name = "txtPersenKompos";
            this.txtPersenKompos.TabIndex = 0;
            this.txtPersenKompos.Text = "0";
            this.txtPersenKompos.TextChanged += new System.EventHandler(this.InputPersen_TextChanged);

            //
            // fieldPersenPakan
            //
            this.fieldPersenPakan.Controls.Add(this.txtPersenPakan);
            this.fieldPersenPakan.Controls.Add(this.lblPersenPakan);
            this.fieldPersenPakan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPersenPakan.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.fieldPersenPakan.Name = "fieldPersenPakan";

            this.lblPersenPakan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPersenPakan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPersenPakan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPersenPakan.Name = "lblPersenPakan";
            this.lblPersenPakan.Size = new System.Drawing.Size(240, 22);
            this.lblPersenPakan.Text = "Pakan Ternak (%)";

            this.txtPersenPakan.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPersenPakan.Name = "txtPersenPakan";
            this.txtPersenPakan.TabIndex = 1;
            this.txtPersenPakan.Text = "0";
            this.txtPersenPakan.TextChanged += new System.EventHandler(this.InputPersen_TextChanged);

            //
            // fieldStatusPersen
            //
            this.fieldStatusPersen.Controls.Add(this.lblStatusPersen);
            this.fieldStatusPersen.Controls.Add(this.lblJudulStatusPersen);
            this.fieldStatusPersen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldStatusPersen.Name = "fieldStatusPersen";

            this.lblJudulStatusPersen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudulStatusPersen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJudulStatusPersen.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblJudulStatusPersen.Name = "lblJudulStatusPersen";
            this.lblJudulStatusPersen.Size = new System.Drawing.Size(240, 22);
            this.lblJudulStatusPersen.Text = "Total Alokasi (maks. 100%)";

            this.lblStatusPersen.AutoSize = false;
            this.lblStatusPersen.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblStatusPersen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatusPersen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatusPersen.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblStatusPersen.Height = 27;
            this.lblStatusPersen.Name = "lblStatusPersen";
            this.lblStatusPersen.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblStatusPersen.Text = "0.0%";
            this.lblStatusPersen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // fieldKomposKg
            //
            this.fieldKomposKg.Controls.Add(this.txtKomposKg);
            this.fieldKomposKg.Controls.Add(this.lblKomposKg);
            this.fieldKomposKg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldKomposKg.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.fieldKomposKg.Name = "fieldKomposKg";

            this.lblKomposKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKomposKg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKomposKg.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblKomposKg.Name = "lblKomposKg";
            this.lblKomposKg.Size = new System.Drawing.Size(240, 22);
            this.lblKomposKg.Text = "Hasil Pupuk Kompos (kg)";

            this.txtKomposKg.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.txtKomposKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtKomposKg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtKomposKg.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.txtKomposKg.Name = "txtKomposKg";
            this.txtKomposKg.ReadOnly = true;
            this.txtKomposKg.TabIndex = 2;
            this.txtKomposKg.Text = "0.0";

            //
            // fieldPakanKg
            //
            this.fieldPakanKg.Controls.Add(this.txtPakanKg);
            this.fieldPakanKg.Controls.Add(this.lblPakanKg);
            this.fieldPakanKg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPakanKg.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.fieldPakanKg.Name = "fieldPakanKg";

            this.lblPakanKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPakanKg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPakanKg.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPakanKg.Name = "lblPakanKg";
            this.lblPakanKg.Size = new System.Drawing.Size(240, 22);
            this.lblPakanKg.Text = "Hasil Pakan Ternak (kg)";

            this.txtPakanKg.BackColor = System.Drawing.Color.FromArgb(224, 242, 254);
            this.txtPakanKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPakanKg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txtPakanKg.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.txtPakanKg.Name = "txtPakanKg";
            this.txtPakanKg.ReadOnly = true;
            this.txtPakanKg.TabIndex = 3;
            this.txtPakanKg.Text = "0.0";

            //
            // fieldSisaKg
            //
            this.fieldSisaKg.Controls.Add(this.txtSisaKg);
            this.fieldSisaKg.Controls.Add(this.lblSisaKg);
            this.fieldSisaKg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldSisaKg.Name = "fieldSisaKg";

            this.lblSisaKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSisaKg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSisaKg.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSisaKg.Name = "lblSisaKg";
            this.lblSisaKg.Size = new System.Drawing.Size(240, 22);
            this.lblSisaKg.Text = "Sisa Limbah (kg)";

            this.txtSisaKg.BackColor = System.Drawing.Color.Gainsboro;
            this.txtSisaKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtSisaKg.Name = "txtSisaKg";
            this.txtSisaKg.ReadOnly = true;
            this.txtSisaKg.TabIndex = 4;
            this.txtSisaKg.Text = "0.0";

            //
            // flpAksi
            //
            this.flpAksi.Controls.Add(this.btnSimpanAlokasi);
            this.flpAksi.Controls.Add(this.btnResetAlokasi);
            this.flpAksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAksi.Name = "flpAksi";
            this.flpAksi.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpAksi.TabIndex = 5;

            //
            // btnSimpanAlokasi
            //
            this.btnSimpanAlokasi.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSimpanAlokasi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpanAlokasi.FlatAppearance.BorderSize = 0;
            this.btnSimpanAlokasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpanAlokasi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSimpanAlokasi.ForeColor = System.Drawing.Color.White;
            this.btnSimpanAlokasi.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSimpanAlokasi.Name = "btnSimpanAlokasi";
            this.btnSimpanAlokasi.Size = new System.Drawing.Size(150, 36);
            this.btnSimpanAlokasi.TabIndex = 0;
            this.btnSimpanAlokasi.Text = "Simpan Alokasi";
            this.btnSimpanAlokasi.UseVisualStyleBackColor = false;
            this.btnSimpanAlokasi.Click += new System.EventHandler(this.btnSimpanAlokasi_Click);

            //
            // btnResetAlokasi
            //
            this.btnResetAlokasi.BackColor = System.Drawing.Color.Gainsboro;
            this.btnResetAlokasi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetAlokasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetAlokasi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnResetAlokasi.Margin = new System.Windows.Forms.Padding(0);
            this.btnResetAlokasi.Name = "btnResetAlokasi";
            this.btnResetAlokasi.Size = new System.Drawing.Size(120, 36);
            this.btnResetAlokasi.TabIndex = 1;
            this.btnResetAlokasi.Text = "Reset ke 0%";
            this.btnResetAlokasi.UseVisualStyleBackColor = false;
            this.btnResetAlokasi.Click += new System.EventHandler(this.btnResetAlokasi_Click);

            //
            // lblDaftar
            //
            this.lblDaftar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDaftar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDaftar.Location = new System.Drawing.Point(24, 464);
            this.lblDaftar.Name = "lblDaftar";
            this.lblDaftar.Padding = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblDaftar.Size = new System.Drawing.Size(792, 34);
            this.lblDaftar.TabIndex = 5;
            this.lblDaftar.Text = "Daftar Data Food Loss";

            //
            // dgvAlokasi
            //
            this.dgvAlokasi.AllowUserToAddRows = false;
            this.dgvAlokasi.AllowUserToDeleteRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 247);
            this.dgvAlokasi.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvAlokasi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlokasi.BackgroundColor = System.Drawing.Color.White;
            this.dgvAlokasi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAlokasi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAlokasi.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAlokasi.ColumnHeadersHeight = 36;
            this.dgvAlokasi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAlokasi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.kolNo,
                this.kolTanggal,
                this.kolKomoditas,
                this.kolLokasi,
                this.kolFoodLoss,
                this.kolKompos,
                this.kolPakan,
                this.kolSisa,
                this.kolStatus
            });
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.dgvAlokasi.DefaultCellStyle = cellStyle;
            this.dgvAlokasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAlokasi.EnableHeadersVisualStyles = false;
            this.dgvAlokasi.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvAlokasi.Location = new System.Drawing.Point(24, 498);
            this.dgvAlokasi.MultiSelect = false;
            this.dgvAlokasi.Name = "dgvAlokasi";
            this.dgvAlokasi.ReadOnly = true;
            this.dgvAlokasi.RowHeadersVisible = false;
            this.dgvAlokasi.RowTemplate.Height = 36;
            this.dgvAlokasi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlokasi.Size = new System.Drawing.Size(792, 122);
            this.dgvAlokasi.TabIndex = 6;
            this.dgvAlokasi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAlokasi_CellClick);

            //
            // Columns
            //
            this.kolNo.FillWeight = 32F;
            this.kolNo.HeaderText = "No";
            this.kolNo.Name = "kolNo";
            this.kolNo.ReadOnly = true;

            this.kolTanggal.FillWeight = 75F;
            this.kolTanggal.HeaderText = "Tanggal";
            this.kolTanggal.Name = "kolTanggal";
            this.kolTanggal.ReadOnly = true;

            this.kolKomoditas.FillWeight = 80F;
            this.kolKomoditas.HeaderText = "Komoditas";
            this.kolKomoditas.Name = "kolKomoditas";
            this.kolKomoditas.ReadOnly = true;

            this.kolLokasi.FillWeight = 75F;
            this.kolLokasi.HeaderText = "Lokasi";
            this.kolLokasi.Name = "kolLokasi";
            this.kolLokasi.ReadOnly = true;

            this.kolFoodLoss.FillWeight = 78F;
            this.kolFoodLoss.HeaderText = "Food Loss (kg)";
            this.kolFoodLoss.Name = "kolFoodLoss";
            this.kolFoodLoss.ReadOnly = true;

            this.kolKompos.FillWeight = 75F;
            this.kolKompos.HeaderText = "Kompos (kg)";
            this.kolKompos.Name = "kolKompos";
            this.kolKompos.ReadOnly = true;

            this.kolPakan.FillWeight = 75F;
            this.kolPakan.HeaderText = "Pakan (kg)";
            this.kolPakan.Name = "kolPakan";
            this.kolPakan.ReadOnly = true;

            this.kolSisa.FillWeight = 70F;
            this.kolSisa.HeaderText = "Sisa (kg)";
            this.kolSisa.Name = "kolSisa";
            this.kolSisa.ReadOnly = true;

            this.kolStatus.FillWeight = 95F;
            this.kolStatus.HeaderText = "Status";
            this.kolStatus.Name = "kolStatus";
            this.kolStatus.ReadOnly = true;

            //
            // FormAlokasiFoodLoss
            //
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.panelKonten);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormAlokasiFoodLoss";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP - Alokasi Food Loss";

            this.panelSidebar.ResumeLayout(false);
            this.panelKonten.ResumeLayout(false);
            this.panelRingkasan.ResumeLayout(false);
            this.tblKartu.ResumeLayout(false);
            this.panelKartu0.ResumeLayout(false);
            this.panelKartu1.ResumeLayout(false);
            this.panelKartu2.ResumeLayout(false);
            this.grpAlokasi.ResumeLayout(false);
            this.tblInput.ResumeLayout(false);
            this.fieldPersenKompos.ResumeLayout(false);
            this.fieldPersenKompos.PerformLayout();
            this.fieldPersenPakan.ResumeLayout(false);
            this.fieldPersenPakan.PerformLayout();
            this.fieldStatusPersen.ResumeLayout(false);
            this.fieldKomposKg.ResumeLayout(false);
            this.fieldKomposKg.PerformLayout();
            this.fieldPakanKg.ResumeLayout(false);
            this.fieldPakanKg.PerformLayout();
            this.fieldSisaKg.ResumeLayout(false);
            this.fieldSisaKg.PerformLayout();
            this.flpAksi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlokasi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Label lblAlokasi;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Button btnManajemen;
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
        private System.Windows.Forms.Label lblTotalFoodLoss;
        private System.Windows.Forms.Panel panelKartu1;
        private System.Windows.Forms.Label lblJudulKartu1;
        private System.Windows.Forms.Label lblTotalKompos;
        private System.Windows.Forms.Panel panelKartu2;
        private System.Windows.Forms.Label lblJudulKartu2;
        private System.Windows.Forms.Label lblTotalPakan;
        private System.Windows.Forms.GroupBox grpAlokasi;
        private System.Windows.Forms.Label lblInfoPanen;
        private System.Windows.Forms.TableLayoutPanel tblInput;
        private System.Windows.Forms.Panel fieldPersenKompos;
        private System.Windows.Forms.Label lblPersenKompos;
        private System.Windows.Forms.TextBox txtPersenKompos;
        private System.Windows.Forms.Panel fieldPersenPakan;
        private System.Windows.Forms.Label lblPersenPakan;
        private System.Windows.Forms.TextBox txtPersenPakan;
        private System.Windows.Forms.Panel fieldStatusPersen;
        private System.Windows.Forms.Label lblJudulStatusPersen;
        private System.Windows.Forms.Label lblStatusPersen;
        private System.Windows.Forms.Panel fieldKomposKg;
        private System.Windows.Forms.Label lblKomposKg;
        private System.Windows.Forms.TextBox txtKomposKg;
        private System.Windows.Forms.Panel fieldPakanKg;
        private System.Windows.Forms.Label lblPakanKg;
        private System.Windows.Forms.TextBox txtPakanKg;
        private System.Windows.Forms.Panel fieldSisaKg;
        private System.Windows.Forms.Label lblSisaKg;
        private System.Windows.Forms.TextBox txtSisaKg;
        private System.Windows.Forms.FlowLayoutPanel flpAksi;
        private System.Windows.Forms.Button btnSimpanAlokasi;
        private System.Windows.Forms.Button btnResetAlokasi;
        private System.Windows.Forms.Label lblDaftar;
        private System.Windows.Forms.DataGridView dgvAlokasi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTanggal;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolKomoditas;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolLokasi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolFoodLoss;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolKompos;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPakan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolSisa;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolStatus;
    }
}
