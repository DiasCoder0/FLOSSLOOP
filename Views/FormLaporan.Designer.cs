namespace FLOSSLOOP.Views
{
    partial class FormLaporan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLaporan));
            panelBanner = new Panel();
            panelSidebar = new Panel();
            panelGaris = new Panel();
            btnManajemen = new Button();
            lblLaporan = new Label();
            btnAlokasi = new Button();
            btnPencatatan = new Button();
            lblLogo = new Label();
            lblUser = new Label();
            btnKeluar = new Button();
            panelKonten = new Panel();
            dgvRekap = new DataGridView();
            kolNo = new DataGridViewTextBoxColumn();
            kolKomoditas = new DataGridViewTextBoxColumn();
            kolTotalPanen = new DataGridViewTextBoxColumn();
            kolTotalDistribusi = new DataGridViewTextBoxColumn();
            kolTotalFoodLoss = new DataGridViewTextBoxColumn();
            kolTotalKompos = new DataGridViewTextBoxColumn();
            kolTotalPakan = new DataGridViewTextBoxColumn();
            kolPersenSusut = new DataGridViewTextBoxColumn();
            kolJumlahTransaksi = new DataGridViewTextBoxColumn();
            kolBaris = new DataGridViewTextBoxColumn();
            lblTabel = new Label();
            panelRingkasan = new Panel();
            tblKartu = new TableLayoutPanel();
            panelKartu0 = new Panel();
            lblTotalPanen = new Label();
            lblJudulKartu0 = new Label();
            panelKartu1 = new Panel();
            lblTotalDistribusi = new Label();
            lblJudulKartu1 = new Label();
            panelKartu2 = new Panel();
            lblTotalFoodLoss = new Label();
            lblJudulKartu2 = new Label();
            panelKartu3 = new Panel();
            lblPersenSusut = new Label();
            lblJudulKartu3 = new Label();
            grpFilter = new GroupBox();
            flpFilter = new FlowLayoutPanel();
            lblDari = new Label();
            dtpDari = new DateTimePicker();
            lblSampai = new Label();
            dtpSampai = new DateTimePicker();
            lblKomoditas = new Label();
            cmbFilterKomoditas = new ComboBox();
            btnTerapkan = new Button();
            btnResetFilter = new Button();
            lblSubJudul = new Label();
            lblJudul = new Label();
            panelSidebar.SuspendLayout();
            panelKonten.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRekap).BeginInit();
            panelRingkasan.SuspendLayout();
            tblKartu.SuspendLayout();
            panelKartu0.SuspendLayout();
            panelKartu1.SuspendLayout();
            panelKartu2.SuspendLayout();
            panelKartu3.SuspendLayout();
            grpFilter.SuspendLayout();
            flpFilter.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.White;
            panelSidebar.Controls.Add(panelGaris);
            panelSidebar.Controls.Add(btnManajemen);
            panelSidebar.Controls.Add(lblLaporan);
            panelSidebar.Controls.Add(btnAlokasi);
            panelSidebar.Controls.Add(btnPencatatan);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(lblUser);
            panelSidebar.Controls.Add(btnKeluar);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(198, 589);
            panelSidebar.TabIndex = 0;
            // 
            // panelGaris
            // 
            panelGaris.BackColor = Color.Silver;
            panelGaris.Dock = DockStyle.Right;
            panelGaris.Location = new Point(197, 232);
            panelGaris.Name = "panelGaris";
            panelGaris.Size = new Size(1, 265);
            panelGaris.TabIndex = 6;
            // 
            // btnManajemen
            // 
            btnManajemen.BackColor = Color.White;
            btnManajemen.Cursor = Cursors.Hand;
            btnManajemen.Dock = DockStyle.Top;
            btnManajemen.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 50);
            btnManajemen.FlatAppearance.BorderSize = 0;
            btnManajemen.FlatStyle = FlatStyle.Flat;
            btnManajemen.ForeColor = Color.Black;
            btnManajemen.Location = new Point(0, 173);
            btnManajemen.Name = "btnManajemen";
            btnManajemen.Padding = new Padding(7, 0, 0, 0);
            btnManajemen.Size = new Size(198, 59);
            btnManajemen.TabIndex = 3;
            btnManajemen.Text = "Manajemen Akun";
            btnManajemen.TextAlign = ContentAlignment.MiddleLeft;
            btnManajemen.UseVisualStyleBackColor = false;
            btnManajemen.Click += btnManajemen_Click;
            btnManajemen.Enter += TombolSidebar_Enter;
            btnManajemen.Leave += TombolSidebar_Leave;
            // 
            // lblLaporan
            // 
            lblLaporan.BackColor = Color.FromArgb(232, 245, 233);
            lblLaporan.Dock = DockStyle.Top;
            lblLaporan.ForeColor = Color.FromArgb(46, 125, 50);
            lblLaporan.Location = new Point(0, 114);
            lblLaporan.Name = "lblLaporan";
            lblLaporan.Padding = new Padding(11, 0, 0, 0);
            lblLaporan.Size = new Size(198, 59);
            lblLaporan.TabIndex = 2;
            lblLaporan.Text = "Laporan Hasil Panen";
            lblLaporan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPencatatan
            // 
            btnPencatatan.BackColor = Color.White;
            btnPencatatan.Cursor = Cursors.Hand;
            btnPencatatan.Dock = DockStyle.Top;
            btnPencatatan.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 50);
            btnPencatatan.FlatAppearance.BorderSize = 0;
            btnPencatatan.FlatStyle = FlatStyle.Flat;
            btnPencatatan.ForeColor = Color.Black;
            btnPencatatan.Location = new Point(0, 55);
            btnPencatatan.Name = "btnPencatatan";
            btnPencatatan.Padding = new Padding(7, 0, 0, 0);
            btnPencatatan.Size = new Size(198, 59);
            btnPencatatan.TabIndex = 0;
            btnPencatatan.Text = "Pencatatan\nHasil Panen";
            btnPencatatan.TextAlign = ContentAlignment.MiddleLeft;
            btnPencatatan.UseVisualStyleBackColor = false;
            btnPencatatan.Click += btnPencatatan_Click;
            btnPencatatan.Enter += TombolSidebar_Enter;
            btnPencatatan.Leave += TombolSidebar_Leave;
            // 
            // btnAlokasi
            // 
            btnAlokasi.BackColor = Color.White;
            btnAlokasi.Cursor = Cursors.Hand;
            btnAlokasi.Dock = DockStyle.Top;
            btnAlokasi.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 50);
            btnAlokasi.FlatAppearance.BorderSize = 0;
            btnAlokasi.FlatStyle = FlatStyle.Flat;
            btnAlokasi.ForeColor = Color.Black;
            btnAlokasi.Location = new Point(0, 114);
            btnAlokasi.Name = "btnAlokasi";
            btnAlokasi.Padding = new Padding(7, 0, 0, 0);
            btnAlokasi.Size = new Size(198, 59);
            btnAlokasi.TabIndex = 7;
            btnAlokasi.Text = "Alokasi\nFood Loss";
            btnAlokasi.TextAlign = ContentAlignment.MiddleLeft;
            btnAlokasi.UseVisualStyleBackColor = false;
            btnAlokasi.Click += btnAlokasi_Click;
            btnAlokasi.Enter += TombolSidebar_Enter;
            btnAlokasi.Leave += TombolSidebar_Leave;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(46, 125, 50);
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(11, 0, 0, 0);
            lblLogo.Size = new Size(198, 55);
            lblLogo.TabIndex = 5;
            lblLogo.Text = "FLOSSLOOP";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            lblUser.Dock = DockStyle.Bottom;
            lblUser.Font = new Font("Segoe UI", 9F);
            lblUser.ForeColor = Color.FromArgb(71, 85, 105);
            lblUser.Location = new Point(0, 497);
            lblUser.Name = "lblUser";
            lblUser.Padding = new Padding(11, 0, 0, 0);
            lblUser.Size = new Size(198, 48);
            lblUser.TabIndex = 4;
            lblUser.Text = "Nama User\n(Role)";
            lblUser.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnKeluar
            // 
            btnKeluar.BackColor = Color.White;
            btnKeluar.Cursor = Cursors.Hand;
            btnKeluar.Dock = DockStyle.Bottom;
            btnKeluar.FlatAppearance.BorderColor = Color.FromArgb(46, 125, 50);
            btnKeluar.FlatAppearance.BorderSize = 0;
            btnKeluar.FlatStyle = FlatStyle.Flat;
            btnKeluar.Location = new Point(0, 545);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Padding = new Padding(11, 0, 0, 0);
            btnKeluar.Size = new Size(198, 44);
            btnKeluar.TabIndex = 1;
            btnKeluar.Text = "Keluar";
            btnKeluar.TextAlign = ContentAlignment.MiddleLeft;
            btnKeluar.UseVisualStyleBackColor = false;
            btnKeluar.Click += btnKeluar_Click;
            btnKeluar.Enter += TombolSidebar_Enter;
            btnKeluar.Leave += TombolSidebar_Leave;
            // 
            // panelKonten
            // 
            panelKonten.BackColor = Color.FromArgb(240, 240, 240);
            panelKonten.Controls.Add(dgvRekap);
            panelKonten.Controls.Add(lblTabel);
            panelKonten.Controls.Add(panelRingkasan);
            panelKonten.Controls.Add(grpFilter);
            panelKonten.Controls.Add(lblSubJudul);
            panelKonten.Controls.Add(lblJudul);
            panelKonten.Controls.Add(panelBanner);
            panelKonten.Dock = DockStyle.Fill;
            panelKonten.Location = new Point(198, 0);
            panelKonten.Name = "panelKonten";
            panelKonten.Padding = new Padding(24, 20, 24, 20);
            panelKonten.Size = new Size(756, 589);
            panelKonten.TabIndex = 1;
            // 
            // dgvRekap
            // 
            dgvRekap.AllowUserToAddRows = false;
            dgvRekap.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 247, 247);
            dgvRekap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRekap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRekap.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRekap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRekap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRekap.Columns.AddRange(new DataGridViewColumn[] { kolNo, kolKomoditas, kolTotalPanen, kolTotalDistribusi, kolTotalFoodLoss, kolTotalKompos, kolTotalPakan, kolPersenSusut, kolJumlahTransaksi, kolBaris });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 232, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRekap.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRekap.Dock = DockStyle.Fill;
            dgvRekap.EnableHeadersVisualStyles = false;
            dgvRekap.Location = new Point(24, 332);
            dgvRekap.MultiSelect = false;
            dgvRekap.Name = "dgvRekap";
            dgvRekap.ReadOnly = true;
            dgvRekap.RowHeadersVisible = false;
            dgvRekap.RowHeadersWidth = 51;
            dgvRekap.RowTemplate.Height = 36;
            dgvRekap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRekap.Size = new Size(708, 237);
            dgvRekap.TabIndex = 5;
            // 
            // kolNo
            // 
            kolNo.HeaderText = "No";
            kolNo.MinimumWidth = 40;
            kolNo.Name = "kolNo";
            kolNo.ReadOnly = true;
            // 
            // kolKomoditas
            // 
            kolKomoditas.HeaderText = "Komoditas";
            kolKomoditas.MinimumWidth = 120;
            kolKomoditas.Name = "kolKomoditas";
            kolKomoditas.ReadOnly = true;
            // 
            // kolTotalPanen
            // 
            kolTotalPanen.HeaderText = "Total Panen (kg)";
            kolTotalPanen.MinimumWidth = 110;
            kolTotalPanen.Name = "kolTotalPanen";
            kolTotalPanen.ReadOnly = true;
            // 
            // kolTotalDistribusi
            // 
            kolTotalDistribusi.HeaderText = "Distribusi (kg)";
            kolTotalDistribusi.MinimumWidth = 110;
            kolTotalDistribusi.Name = "kolTotalDistribusi";
            kolTotalDistribusi.ReadOnly = true;
            // 
            // kolTotalFoodLoss
            // 
            kolTotalFoodLoss.HeaderText = "Food Loss (kg)";
            kolTotalFoodLoss.MinimumWidth = 100;
            kolTotalFoodLoss.Name = "kolTotalFoodLoss";
            kolTotalFoodLoss.ReadOnly = true;
            // 
            // kolTotalKompos
            // 
            kolTotalKompos.HeaderText = "Kompos (kg)";
            kolTotalKompos.MinimumWidth = 95;
            kolTotalKompos.Name = "kolTotalKompos";
            kolTotalKompos.ReadOnly = true;
            // 
            // kolTotalPakan
            // 
            kolTotalPakan.HeaderText = "Pakan (kg)";
            kolTotalPakan.MinimumWidth = 95;
            kolTotalPakan.Name = "kolTotalPakan";
            kolTotalPakan.ReadOnly = true;
            // 
            // kolPersenSusut
            // 
            kolPersenSusut.HeaderText = "Susut (%)";
            kolPersenSusut.MinimumWidth = 85;
            kolPersenSusut.Name = "kolPersenSusut";
            kolPersenSusut.ReadOnly = true;
            // 
            // kolJumlahTransaksi
            // 
            kolJumlahTransaksi.HeaderText = "Transaksi";
            kolJumlahTransaksi.MinimumWidth = 80;
            kolJumlahTransaksi.Name = "kolJumlahTransaksi";
            kolJumlahTransaksi.ReadOnly = true;
            // 
            // kolBaris
            // 
            kolBaris.FillWeight = 140F;
            kolBaris.HeaderText = "";
            kolBaris.MinimumWidth = 150;
            kolBaris.Name = "kolBaris";
            kolBaris.ReadOnly = true;
            // 
            // lblTabel
            // 
            lblTabel.Dock = DockStyle.Top;
            lblTabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTabel.Location = new Point(24, 298);
            lblTabel.Name = "lblTabel";
            lblTabel.Padding = new Padding(0, 0, 0, 6);
            lblTabel.Size = new Size(708, 34);
            lblTabel.TabIndex = 4;
            lblTabel.Text = "Rekap per Komoditas";
            lblTabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // panelRingkasan
            // 
            panelRingkasan.Controls.Add(tblKartu);
            panelRingkasan.Dock = DockStyle.Top;
            panelRingkasan.Location = new Point(24, 202);
            panelRingkasan.Name = "panelRingkasan";
            panelRingkasan.Padding = new Padding(0, 4, 0, 12);
            panelRingkasan.Size = new Size(708, 96);
            panelRingkasan.TabIndex = 3;
            // 
            // tblKartu
            // 
            tblKartu.ColumnCount = 4;
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartu.Controls.Add(panelKartu0, 0, 0);
            tblKartu.Controls.Add(panelKartu1, 1, 0);
            tblKartu.Controls.Add(panelKartu2, 2, 0);
            tblKartu.Controls.Add(panelKartu3, 3, 0);
            tblKartu.Dock = DockStyle.Fill;
            tblKartu.Location = new Point(0, 4);
            tblKartu.Name = "tblKartu";
            tblKartu.RowCount = 1;
            tblKartu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKartu.Size = new Size(708, 80);
            tblKartu.TabIndex = 0;
            // 
            // panelKartu0
            // 
            panelKartu0.BackColor = Color.White;
            panelKartu0.BorderStyle = BorderStyle.FixedSingle;
            panelKartu0.Controls.Add(lblTotalPanen);
            panelKartu0.Controls.Add(lblJudulKartu0);
            panelKartu0.Dock = DockStyle.Fill;
            panelKartu0.Location = new Point(0, 0);
            panelKartu0.Margin = new Padding(0, 0, 6, 0);
            panelKartu0.Name = "panelKartu0";
            panelKartu0.Padding = new Padding(14, 10, 14, 10);
            panelKartu0.Size = new Size(171, 80);
            panelKartu0.TabIndex = 0;
            // 
            // lblTotalPanen
            // 
            lblTotalPanen.Dock = DockStyle.Fill;
            lblTotalPanen.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalPanen.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalPanen.Location = new Point(14, 32);
            lblTotalPanen.Name = "lblTotalPanen";
            lblTotalPanen.Size = new Size(141, 36);
            lblTotalPanen.TabIndex = 1;
            lblTotalPanen.Text = "0.0";
            lblTotalPanen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJudulKartu0
            // 
            lblJudulKartu0.Dock = DockStyle.Top;
            lblJudulKartu0.Font = new Font("Segoe UI", 9F);
            lblJudulKartu0.ForeColor = Color.Gray;
            lblJudulKartu0.Location = new Point(14, 10);
            lblJudulKartu0.Name = "lblJudulKartu0";
            lblJudulKartu0.Size = new Size(141, 22);
            lblJudulKartu0.TabIndex = 0;
            lblJudulKartu0.Text = "Total Panen (kg)";
            lblJudulKartu0.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelKartu1
            // 
            panelKartu1.BackColor = Color.White;
            panelKartu1.BorderStyle = BorderStyle.FixedSingle;
            panelKartu1.Controls.Add(lblTotalDistribusi);
            panelKartu1.Controls.Add(lblJudulKartu1);
            panelKartu1.Dock = DockStyle.Fill;
            panelKartu1.Location = new Point(183, 0);
            panelKartu1.Margin = new Padding(6, 0, 6, 0);
            panelKartu1.Name = "panelKartu1";
            panelKartu1.Padding = new Padding(14, 10, 14, 10);
            panelKartu1.Size = new Size(165, 80);
            panelKartu1.TabIndex = 1;
            // 
            // lblTotalDistribusi
            // 
            lblTotalDistribusi.Dock = DockStyle.Fill;
            lblTotalDistribusi.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalDistribusi.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalDistribusi.Location = new Point(14, 32);
            lblTotalDistribusi.Name = "lblTotalDistribusi";
            lblTotalDistribusi.Size = new Size(135, 36);
            lblTotalDistribusi.TabIndex = 1;
            lblTotalDistribusi.Text = "0.0";
            lblTotalDistribusi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJudulKartu1
            // 
            lblJudulKartu1.Dock = DockStyle.Top;
            lblJudulKartu1.Font = new Font("Segoe UI", 9F);
            lblJudulKartu1.ForeColor = Color.Gray;
            lblJudulKartu1.Location = new Point(14, 10);
            lblJudulKartu1.Name = "lblJudulKartu1";
            lblJudulKartu1.Size = new Size(135, 22);
            lblJudulKartu1.TabIndex = 0;
            lblJudulKartu1.Text = "Total Distribusi (kg)";
            lblJudulKartu1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelKartu2
            // 
            panelKartu2.BackColor = Color.White;
            panelKartu2.BorderStyle = BorderStyle.FixedSingle;
            panelKartu2.Controls.Add(lblTotalFoodLoss);
            panelKartu2.Controls.Add(lblJudulKartu2);
            panelKartu2.Dock = DockStyle.Fill;
            panelKartu2.Location = new Point(360, 0);
            panelKartu2.Margin = new Padding(6, 0, 6, 0);
            panelKartu2.Name = "panelKartu2";
            panelKartu2.Padding = new Padding(14, 10, 14, 10);
            panelKartu2.Size = new Size(165, 80);
            panelKartu2.TabIndex = 2;
            // 
            // lblTotalFoodLoss
            // 
            lblTotalFoodLoss.Dock = DockStyle.Fill;
            lblTotalFoodLoss.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalFoodLoss.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalFoodLoss.Location = new Point(14, 32);
            lblTotalFoodLoss.Name = "lblTotalFoodLoss";
            lblTotalFoodLoss.Size = new Size(135, 36);
            lblTotalFoodLoss.TabIndex = 1;
            lblTotalFoodLoss.Text = "0.0";
            lblTotalFoodLoss.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJudulKartu2
            // 
            lblJudulKartu2.Dock = DockStyle.Top;
            lblJudulKartu2.Font = new Font("Segoe UI", 9F);
            lblJudulKartu2.ForeColor = Color.Gray;
            lblJudulKartu2.Location = new Point(14, 10);
            lblJudulKartu2.Name = "lblJudulKartu2";
            lblJudulKartu2.Size = new Size(135, 22);
            lblJudulKartu2.TabIndex = 0;
            lblJudulKartu2.Text = "Total Food Loss (kg)";
            lblJudulKartu2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelKartu3
            // 
            panelKartu3.BackColor = Color.White;
            panelKartu3.BorderStyle = BorderStyle.FixedSingle;
            panelKartu3.Controls.Add(lblPersenSusut);
            panelKartu3.Controls.Add(lblJudulKartu3);
            panelKartu3.Dock = DockStyle.Fill;
            panelKartu3.Location = new Point(537, 0);
            panelKartu3.Margin = new Padding(6, 0, 0, 0);
            panelKartu3.Name = "panelKartu3";
            panelKartu3.Padding = new Padding(14, 10, 14, 10);
            panelKartu3.Size = new Size(171, 80);
            panelKartu3.TabIndex = 3;
            // 
            // lblPersenSusut
            // 
            lblPersenSusut.Dock = DockStyle.Fill;
            lblPersenSusut.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPersenSusut.ForeColor = Color.FromArgb(46, 125, 50);
            lblPersenSusut.Location = new Point(14, 32);
            lblPersenSusut.Name = "lblPersenSusut";
            lblPersenSusut.Size = new Size(141, 36);
            lblPersenSusut.TabIndex = 1;
            lblPersenSusut.Text = "0.0";
            lblPersenSusut.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJudulKartu3
            // 
            lblJudulKartu3.Dock = DockStyle.Top;
            lblJudulKartu3.Font = new Font("Segoe UI", 9F);
            lblJudulKartu3.ForeColor = Color.Gray;
            lblJudulKartu3.Location = new Point(14, 10);
            lblJudulKartu3.Name = "lblJudulKartu3";
            lblJudulKartu3.Size = new Size(141, 22);
            lblJudulKartu3.TabIndex = 0;
            lblJudulKartu3.Text = "Persentase Susut (%)";
            lblJudulKartu3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpFilter
            // 
            grpFilter.Controls.Add(flpFilter);
            grpFilter.Dock = DockStyle.Top;
            grpFilter.Location = new Point(24, 90);
            grpFilter.Name = "grpFilter";
            grpFilter.Padding = new Padding(10, 8, 10, 8);
            grpFilter.Size = new Size(708, 112);
            grpFilter.TabIndex = 2;
            grpFilter.TabStop = false;
            grpFilter.Text = "Filter Laporan";
            // 
            // flpFilter
            // 
            flpFilter.Controls.Add(lblDari);
            flpFilter.Controls.Add(dtpDari);
            flpFilter.Controls.Add(lblSampai);
            flpFilter.Controls.Add(dtpSampai);
            flpFilter.Controls.Add(lblKomoditas);
            flpFilter.Controls.Add(cmbFilterKomoditas);
            flpFilter.Controls.Add(btnTerapkan);
            flpFilter.Controls.Add(btnResetFilter);
            flpFilter.Dock = DockStyle.Fill;
            flpFilter.Location = new Point(10, 31);
            flpFilter.Name = "flpFilter";
            flpFilter.Size = new Size(688, 73);
            flpFilter.TabIndex = 0;
            // 
            // lblDari
            // 
            lblDari.AutoSize = true;
            lblDari.Location = new Point(3, 0);
            lblDari.Name = "lblDari";
            lblDari.Padding = new Padding(0, 8, 6, 0);
            lblDari.Size = new Size(47, 31);
            lblDari.TabIndex = 0;
            lblDari.Text = "Dari";
            // 
            // dtpDari
            // 
            dtpDari.CustomFormat = "dd/MM/yyyy";
            dtpDari.Format = DateTimePickerFormat.Custom;
            dtpDari.Location = new Point(56, 3);
            dtpDari.Name = "dtpDari";
            dtpDari.Size = new Size(130, 30);
            dtpDari.TabIndex = 1;
            dtpDari.Value = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // lblSampai
            // 
            lblSampai.AutoSize = true;
            lblSampai.Location = new Point(192, 0);
            lblSampai.Name = "lblSampai";
            lblSampai.Padding = new Padding(0, 8, 6, 0);
            lblSampai.Size = new Size(72, 31);
            lblSampai.TabIndex = 2;
            lblSampai.Text = "Sampai";
            // 
            // dtpSampai
            // 
            dtpSampai.CustomFormat = "dd/MM/yyyy";
            flpFilter.SetFlowBreak(dtpSampai, true);
            dtpSampai.Format = DateTimePickerFormat.Custom;
            dtpSampai.Location = new Point(270, 3);
            dtpSampai.Name = "dtpSampai";
            dtpSampai.Size = new Size(130, 30);
            dtpSampai.TabIndex = 3;
            dtpSampai.Value = new DateTime(2026, 11, 30, 0, 0, 0, 0);
            // 
            // lblKomoditas
            // 
            lblKomoditas.AutoSize = true;
            lblKomoditas.Location = new Point(3, 36);
            lblKomoditas.Name = "lblKomoditas";
            lblKomoditas.Padding = new Padding(0, 8, 6, 0);
            lblKomoditas.Size = new Size(97, 31);
            lblKomoditas.TabIndex = 4;
            lblKomoditas.Text = "Komoditas";
            // 
            // cmbFilterKomoditas
            // 
            cmbFilterKomoditas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterKomoditas.Location = new Point(106, 39);
            cmbFilterKomoditas.Name = "cmbFilterKomoditas";
            cmbFilterKomoditas.Size = new Size(160, 31);
            cmbFilterKomoditas.TabIndex = 5;
            // 
            // btnTerapkan
            // 
            btnTerapkan.BackColor = Color.FromArgb(46, 125, 50);
            btnTerapkan.FlatAppearance.BorderSize = 0;
            btnTerapkan.FlatStyle = FlatStyle.Flat;
            btnTerapkan.ForeColor = Color.White;
            btnTerapkan.Location = new Point(272, 39);
            btnTerapkan.Name = "btnTerapkan";
            btnTerapkan.Size = new Size(130, 32);
            btnTerapkan.TabIndex = 6;
            btnTerapkan.Text = "Terapkan Filter";
            btnTerapkan.UseVisualStyleBackColor = false;
            btnTerapkan.Click += btnTerapkan_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.BackColor = Color.Gainsboro;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Location = new Point(408, 39);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(80, 32);
            btnResetFilter.TabIndex = 7;
            btnResetFilter.Text = "Reset";
            btnResetFilter.UseVisualStyleBackColor = false;
            btnResetFilter.Click += btnResetFilter_Click;
            // 
            // lblSubJudul
            // 
            lblSubJudul.Dock = DockStyle.Top;
            lblSubJudul.ForeColor = Color.Gray;
            lblSubJudul.Location = new Point(24, 64);
            lblSubJudul.Name = "lblSubJudul";
            lblSubJudul.Size = new Size(708, 26);
            lblSubJudul.TabIndex = 1;
            lblSubJudul.Text = "Rekap total panen, distribusi, dan susut per komoditas";
            lblSubJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelBanner
            // 
            panelBanner.BackgroundImage = (Image)resources.GetObject("panelBanner.BackgroundImage");
            panelBanner.BackgroundImageLayout = ImageLayout.Center;
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(24, 20);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(708, 66);
            panelBanner.TabIndex = 7;
            // 
            // lblJudul
            // 
            lblJudul.Dock = DockStyle.Top;
            lblJudul.Font = new Font("Segoe UI", 16F);
            lblJudul.Location = new Point(24, 20);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(708, 44);
            lblJudul.TabIndex = 6;
            lblJudul.Text = "Laporan Hasil Panen";
            lblJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormLaporan
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(954, 589);
            Controls.Add(panelKonten);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(810, 515);
            Name = "FormLaporan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FLOSSLOOP - Laporan Hasil Panen";
            panelSidebar.ResumeLayout(false);
            panelKonten.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRekap).EndInit();
            panelRingkasan.ResumeLayout(false);
            tblKartu.ResumeLayout(false);
            panelKartu0.ResumeLayout(false);
            panelKartu1.ResumeLayout(false);
            panelKartu2.ResumeLayout(false);
            panelKartu3.ResumeLayout(false);
            grpFilter.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Button btnAlokasi;
        private System.Windows.Forms.Label lblLaporan;
        private System.Windows.Forms.Button btnManajemen;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel panelKonten;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSubJudul;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.FlowLayoutPanel flpFilter;
        private System.Windows.Forms.Label lblDari;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.Label lblSampai;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label lblKomoditas;
        private System.Windows.Forms.ComboBox cmbFilterKomoditas;
        private System.Windows.Forms.Button btnTerapkan;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Panel panelRingkasan;
        private System.Windows.Forms.TableLayoutPanel tblKartu;
        private System.Windows.Forms.Panel panelKartu0;
        private System.Windows.Forms.Label lblJudulKartu0;
        private System.Windows.Forms.Label lblTotalPanen;
        private System.Windows.Forms.Panel panelKartu1;
        private System.Windows.Forms.Label lblJudulKartu1;
        private System.Windows.Forms.Label lblTotalDistribusi;
        private System.Windows.Forms.Panel panelKartu2;
        private System.Windows.Forms.Label lblJudulKartu2;
        private System.Windows.Forms.Label lblTotalFoodLoss;
        private System.Windows.Forms.Panel panelKartu3;
        private System.Windows.Forms.Label lblJudulKartu3;
        private System.Windows.Forms.Label lblPersenSusut;
        private System.Windows.Forms.Label lblTabel;
        private System.Windows.Forms.DataGridView dgvRekap;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolKomoditas;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalPanen;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalDistribusi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalFoodLoss;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalKompos;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalPakan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPersenSusut;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolJumlahTransaksi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolBaris;
    }
}
