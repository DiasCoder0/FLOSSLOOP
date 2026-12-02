namespace FLOSSLOOP.Views
{
    partial class FormPencatatan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPencatatan));
            this.panelBanner = new System.Windows.Forms.Panel();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelGaris = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblPencatatan = new System.Windows.Forms.Label();
            this.btnAlokasi = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnManajemen = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.panelKonten = new System.Windows.Forms.Panel();
            this.lblJudul = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.tblInput = new System.Windows.Forms.TableLayoutPanel();
            this.fieldTanggal = new System.Windows.Forms.Panel();
            this.lblTanggal = new System.Windows.Forms.Label();
            this.dtpTanggal = new System.Windows.Forms.DateTimePicker();
            this.fieldKomoditas = new System.Windows.Forms.Panel();
            this.lblKomoditasField = new System.Windows.Forms.Label();
            this.cmbKomoditas = new System.Windows.Forms.ComboBox();
            this.fieldLokasi = new System.Windows.Forms.Panel();
            this.lblLokasi = new System.Windows.Forms.Label();
            this.txtLokasi = new System.Windows.Forms.TextBox();
            this.fieldBerat = new System.Windows.Forms.Panel();
            this.lblBerat = new System.Windows.Forms.Label();
            this.txtBeratPanen = new System.Windows.Forms.TextBox();
            this.fieldFoodLoss = new System.Windows.Forms.Panel();
            this.lblFoodLoss = new System.Windows.Forms.Label();
            this.txtFoodLossKg = new System.Windows.Forms.TextBox();
            this.fieldDistribusi = new System.Windows.Forms.Panel();
            this.lblDistribusi = new System.Windows.Forms.Label();
            this.txtBeratDistribusi = new System.Windows.Forms.TextBox();
            this.panelTombol = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblData = new System.Windows.Forms.Label();
            this.dgvPanen = new System.Windows.Forms.DataGridView();
            this.kolNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolTanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolKomoditasGrid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolLokasi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolPanen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolDistribusi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolFoodLoss = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSidebar.SuspendLayout();
            this.panelKonten.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.tblInput.SuspendLayout();
            this.fieldTanggal.SuspendLayout();
            this.fieldKomoditas.SuspendLayout();
            this.fieldLokasi.SuspendLayout();
            this.fieldBerat.SuspendLayout();
            this.fieldFoodLoss.SuspendLayout();
            this.fieldDistribusi.SuspendLayout();
            this.panelTombol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanen)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.panelGaris);
            this.panelSidebar.Controls.Add(this.btnManajemen);
            this.panelSidebar.Controls.Add(this.btnLaporan);
            this.panelSidebar.Controls.Add(this.btnAlokasi);
            this.panelSidebar.Controls.Add(this.lblPencatatan);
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
            this.lblLogo.Height = 60;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblLogo.Size = new System.Drawing.Size(219, 60);
            this.lblLogo.TabIndex = 5;
            this.lblLogo.Text = "FLOSSLOOP";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPencatatan
            // 
            this.lblPencatatan.BackColor = System.Drawing.Color.FromArgb(232, 245, 233);
            this.lblPencatatan.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPencatatan.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblPencatatan.Height = 64;
            this.lblPencatatan.Location = new System.Drawing.Point(0, 60);
            this.lblPencatatan.Name = "lblPencatatan";
            this.lblPencatatan.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblPencatatan.Size = new System.Drawing.Size(219, 64);
            this.lblPencatatan.TabIndex = 2;
            this.lblPencatatan.Text = "Pencatatan\nHasil Panen";
            this.lblPencatatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.btnAlokasi.Height = 64;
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
            this.btnLaporan.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnLaporan.Height = 64;
            this.btnLaporan.Location = new System.Drawing.Point(0, 124);
            this.btnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLaporan.FlatAppearance.BorderSize = 0;
            this.btnLaporan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);
            this.btnLaporan.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnLaporan.Leave += new System.EventHandler(this.TombolSidebar_Leave);
            this.btnLaporan.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLaporan.Size = new System.Drawing.Size(219, 64);
            this.btnLaporan.TabIndex = 0;
            this.btnLaporan.Text = "Laporan Hasil Panen";
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnManajemen
            // 
            this.btnManajemen.BackColor = System.Drawing.Color.White;
            this.btnManajemen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManajemen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManajemen.ForeColor = System.Drawing.Color.Black;
            this.btnManajemen.Height = 64;
            this.btnManajemen.Location = new System.Drawing.Point(0, 188);
            this.btnManajemen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManajemen.FlatAppearance.BorderSize = 0;
            this.btnManajemen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnManajemen.Name = "btnManajemen";
            this.btnManajemen.Click += new System.EventHandler(this.btnManajemen_Click);
            this.btnManajemen.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnManajemen.Leave += new System.EventHandler(this.TombolSidebar_Leave);
            this.btnManajemen.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnManajemen.Size = new System.Drawing.Size(219, 64);
            this.btnManajemen.TabIndex = 3;
            this.btnManajemen.Text = "Manajemen Akun";
            this.btnManajemen.UseVisualStyleBackColor = false;
            this.btnManajemen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUser.Height = 52;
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
            this.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeluar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnKeluar.Location = new System.Drawing.Point(0, 592);
            this.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeluar.FlatAppearance.BorderSize = 0;
            this.btnKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            this.btnKeluar.Enter += new System.EventHandler(this.TombolSidebar_Enter);
            this.btnKeluar.Leave += new System.EventHandler(this.TombolSidebar_Leave);
            this.btnKeluar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnKeluar.Size = new System.Drawing.Size(219, 48);
            this.btnKeluar.TabIndex = 1;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.BackColor = System.Drawing.Color.White;
            this.btnKeluar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelKonten
            // 
            this.panelKonten.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.panelKonten.Controls.Add(this.dgvPanen);
            this.panelKonten.Controls.Add(this.lblData);
            this.panelKonten.Controls.Add(this.grpInput);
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
            this.panelBanner.TabIndex = 7;
            // 
            // lblJudul
            // 
            this.lblJudul.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblJudul.Height = 44;
            this.lblJudul.Location = new System.Drawing.Point(24, 20);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(792, 44);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Pencatatan Hasil Panen";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.tblInput);
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInput.Height = 170;
            this.grpInput.Location = new System.Drawing.Point(24, 64);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.grpInput.Size = new System.Drawing.Size(792, 170);
            this.grpInput.TabIndex = 1;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Input Hasil Panen";
            // 
            // tblInput
            // 
            this.tblInput.ColumnCount = 4;
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblInput.Controls.Add(this.fieldTanggal, 0, 0);
            this.tblInput.Controls.Add(this.fieldKomoditas, 1, 0);
            this.tblInput.Controls.Add(this.fieldLokasi, 2, 0);
            this.tblInput.Controls.Add(this.fieldBerat, 3, 0);
            this.tblInput.Controls.Add(this.fieldFoodLoss, 0, 1);
            this.tblInput.Controls.Add(this.fieldDistribusi, 1, 1);
            this.tblInput.Controls.Add(this.panelTombol, 2, 1);
            this.tblInput.SetColumnSpan(this.panelTombol, 2);
            this.tblInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInput.Location = new System.Drawing.Point(10, 29);
            this.tblInput.Name = "tblInput";
            this.tblInput.RowCount = 2;
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblInput.Size = new System.Drawing.Size(772, 133);
            this.tblInput.TabIndex = 0;
            // 
            // fieldTanggal
            // 
            this.fieldTanggal.Controls.Add(this.dtpTanggal);
            this.fieldTanggal.Controls.Add(this.lblTanggal);
            this.fieldTanggal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldTanggal.Location = new System.Drawing.Point(3, 3);
            this.fieldTanggal.Name = "fieldTanggal";
            this.fieldTanggal.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldTanggal.Size = new System.Drawing.Size(187, 60);
            this.fieldTanggal.TabIndex = 0;
            // 
            // lblTanggal
            // 
            this.lblTanggal.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTanggal.Height = 26;
            this.lblTanggal.Location = new System.Drawing.Point(0, 0);
            this.lblTanggal.Name = "lblTanggal";
            this.lblTanggal.Size = new System.Drawing.Size(173, 26);
            this.lblTanggal.TabIndex = 0;
            this.lblTanggal.Text = "Tanggal Panen";
            this.lblTanggal.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dtpTanggal
            // 
            this.dtpTanggal.CustomFormat = "dd/MM/yyyy";
            this.dtpTanggal.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtpTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTanggal.Location = new System.Drawing.Point(0, 26);
            this.dtpTanggal.Name = "dtpTanggal";
            this.dtpTanggal.Size = new System.Drawing.Size(173, 27);
            this.dtpTanggal.TabIndex = 1;
            // 
            // fieldKomoditas
            // 
            this.fieldKomoditas.Controls.Add(this.cmbKomoditas);
            this.fieldKomoditas.Controls.Add(this.lblKomoditasField);
            this.fieldKomoditas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldKomoditas.Location = new System.Drawing.Point(196, 3);
            this.fieldKomoditas.Name = "fieldKomoditas";
            this.fieldKomoditas.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldKomoditas.Size = new System.Drawing.Size(187, 60);
            this.fieldKomoditas.TabIndex = 1;
            // 
            // lblKomoditasField
            // 
            this.lblKomoditasField.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKomoditasField.Height = 26;
            this.lblKomoditasField.Location = new System.Drawing.Point(0, 0);
            this.lblKomoditasField.Name = "lblKomoditasField";
            this.lblKomoditasField.Size = new System.Drawing.Size(173, 26);
            this.lblKomoditasField.TabIndex = 0;
            this.lblKomoditasField.Text = "Jenis Komoditas";
            this.lblKomoditasField.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbKomoditas
            // 
            this.cmbKomoditas.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbKomoditas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKomoditas.Items.AddRange(new object[] { "Bayam", "Kangkung", "Tomat", "Cabai", "Wortel", "Sawi" });
            this.cmbKomoditas.Location = new System.Drawing.Point(0, 26);
            this.cmbKomoditas.Name = "cmbKomoditas";
            this.cmbKomoditas.Size = new System.Drawing.Size(173, 28);
            this.cmbKomoditas.TabIndex = 1;
            // 
            // fieldLokasi
            // 
            this.fieldLokasi.Controls.Add(this.txtLokasi);
            this.fieldLokasi.Controls.Add(this.lblLokasi);
            this.fieldLokasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldLokasi.Location = new System.Drawing.Point(389, 3);
            this.fieldLokasi.Name = "fieldLokasi";
            this.fieldLokasi.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldLokasi.Size = new System.Drawing.Size(187, 60);
            this.fieldLokasi.TabIndex = 2;
            // 
            // lblLokasi
            // 
            this.lblLokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLokasi.Height = 26;
            this.lblLokasi.Location = new System.Drawing.Point(0, 0);
            this.lblLokasi.Name = "lblLokasi";
            this.lblLokasi.Size = new System.Drawing.Size(173, 26);
            this.lblLokasi.TabIndex = 0;
            this.lblLokasi.Text = "Lokasi/Blok Lahan";
            this.lblLokasi.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtLokasi
            // 
            this.txtLokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtLokasi.Location = new System.Drawing.Point(0, 26);
            this.txtLokasi.Name = "txtLokasi";
            this.txtLokasi.Size = new System.Drawing.Size(173, 27);
            this.txtLokasi.TabIndex = 1;
            // 
            // fieldBerat
            // 
            this.fieldBerat.Controls.Add(this.txtBeratPanen);
            this.fieldBerat.Controls.Add(this.lblBerat);
            this.fieldBerat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldBerat.Location = new System.Drawing.Point(582, 3);
            this.fieldBerat.Name = "fieldBerat";
            this.fieldBerat.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldBerat.Size = new System.Drawing.Size(187, 60);
            this.fieldBerat.TabIndex = 3;
            // 
            // lblBerat
            // 
            this.lblBerat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBerat.Height = 26;
            this.lblBerat.Location = new System.Drawing.Point(0, 0);
            this.lblBerat.Name = "lblBerat";
            this.lblBerat.Size = new System.Drawing.Size(173, 26);
            this.lblBerat.TabIndex = 0;
            this.lblBerat.Text = "Berat Panen (kg)";
            this.lblBerat.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtBeratPanen
            // 
            this.txtBeratPanen.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBeratPanen.Location = new System.Drawing.Point(0, 26);
            this.txtBeratPanen.Name = "txtBeratPanen";
            this.txtBeratPanen.TextChanged += new System.EventHandler(this.InputBerat_TextChanged);
            this.txtBeratPanen.Size = new System.Drawing.Size(173, 27);
            this.txtBeratPanen.TabIndex = 1;
            // 
            // fieldFoodLoss
            // 
            this.fieldFoodLoss.Controls.Add(this.txtFoodLossKg);
            this.fieldFoodLoss.Controls.Add(this.lblFoodLoss);
            this.fieldFoodLoss.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldFoodLoss.Location = new System.Drawing.Point(3, 69);
            this.fieldFoodLoss.Name = "fieldFoodLoss";
            this.fieldFoodLoss.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldFoodLoss.Size = new System.Drawing.Size(187, 61);
            this.fieldFoodLoss.TabIndex = 4;
            // 
            // lblFoodLoss
            // 
            this.lblFoodLoss.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFoodLoss.Height = 26;
            this.lblFoodLoss.Location = new System.Drawing.Point(0, 0);
            this.lblFoodLoss.Name = "lblFoodLoss";
            this.lblFoodLoss.Size = new System.Drawing.Size(173, 26);
            this.lblFoodLoss.TabIndex = 0;
            this.lblFoodLoss.Text = "Food Loss (kg)";
            this.lblFoodLoss.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtFoodLossKg
            // 
            this.txtFoodLossKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFoodLossKg.Location = new System.Drawing.Point(0, 26);
            this.txtFoodLossKg.Name = "txtFoodLossKg";
            this.txtFoodLossKg.TextChanged += new System.EventHandler(this.InputBerat_TextChanged);
            this.txtFoodLossKg.Size = new System.Drawing.Size(173, 27);
            this.txtFoodLossKg.TabIndex = 1;
            // 
            // fieldDistribusi
            // 
            this.fieldDistribusi.Controls.Add(this.txtBeratDistribusi);
            this.fieldDistribusi.Controls.Add(this.lblDistribusi);
            this.fieldDistribusi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldDistribusi.Location = new System.Drawing.Point(196, 69);
            this.fieldDistribusi.Name = "fieldDistribusi";
            this.fieldDistribusi.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldDistribusi.Size = new System.Drawing.Size(187, 61);
            this.fieldDistribusi.TabIndex = 5;
            // 
            // lblDistribusi
            // 
            this.lblDistribusi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDistribusi.Height = 26;
            this.lblDistribusi.Location = new System.Drawing.Point(0, 0);
            this.lblDistribusi.Name = "lblDistribusi";
            this.lblDistribusi.Size = new System.Drawing.Size(173, 26);
            this.lblDistribusi.TabIndex = 0;
            this.lblDistribusi.Text = "Distribusi (kg)";
            this.lblDistribusi.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtBeratDistribusi
            // 
            this.txtBeratDistribusi.BackColor = System.Drawing.Color.Gainsboro;
            this.txtBeratDistribusi.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBeratDistribusi.Location = new System.Drawing.Point(0, 26);
            this.txtBeratDistribusi.Name = "txtBeratDistribusi";
            this.txtBeratDistribusi.ReadOnly = true;
            this.txtBeratDistribusi.Size = new System.Drawing.Size(173, 27);
            this.txtBeratDistribusi.TabIndex = 1;
            this.txtBeratDistribusi.Text = "0.0";
            // 
            // panelTombol
            // 
            this.panelTombol.Controls.Add(this.btnSimpan);
            this.panelTombol.Controls.Add(this.btnHapus);
            this.panelTombol.Controls.Add(this.btnReset);
            this.panelTombol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTombol.Location = new System.Drawing.Point(389, 69);
            this.panelTombol.Name = "panelTombol";
            this.panelTombol.Padding = new System.Windows.Forms.Padding(0, 18, 0, 0);
            this.panelTombol.Size = new System.Drawing.Size(380, 61);
            this.panelTombol.TabIndex = 6;
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSimpan.FlatAppearance.BorderSize = 0;
            this.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.Location = new System.Drawing.Point(0, 18);
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            this.btnSimpan.Size = new System.Drawing.Size(100, 36);
            this.btnSimpan.TabIndex = 0;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHapus.Enabled = false;
            this.btnHapus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHapus.Location = new System.Drawing.Point(108, 18);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(95, 36);
            this.btnHapus.TabIndex = 1;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Gainsboro;
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Location = new System.Drawing.Point(211, 18);
            this.btnReset.Name = "btnReset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnReset.Size = new System.Drawing.Size(100, 36);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // lblData
            // 
            this.lblData.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblData.Height = 40;
            this.lblData.Location = new System.Drawing.Point(24, 234);
            this.lblData.Name = "lblData";
            this.lblData.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblData.Size = new System.Drawing.Size(792, 40);
            this.lblData.TabIndex = 2;
            this.lblData.Text = "Data Hasil Panen";
            this.lblData.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dgvPanen
            // 
            this.dgvPanen.AllowUserToAddRows = false;
            this.dgvPanen.AllowUserToDeleteRows = false;
            this.dgvPanen.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 247, 247);
            this.dgvPanen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPanen.BackgroundColor = System.Drawing.Color.White;
            this.dgvPanen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvPanen.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvPanen.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvPanen.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.White;
            this.dgvPanen.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvPanen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPanen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kolNo,
            this.kolTanggal,
            this.kolKomoditasGrid,
            this.kolLokasi,
            this.kolPanen,
            this.kolDistribusi,
            this.kolFoodLoss});
            this.dgvPanen.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 232, 255);
            this.dgvPanen.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvPanen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPanen.EnableHeadersVisualStyles = false;
            this.dgvPanen.Location = new System.Drawing.Point(24, 274);
            this.dgvPanen.MultiSelect = false;
            this.dgvPanen.Name = "dgvPanen";
            this.dgvPanen.ReadOnly = true;
            this.dgvPanen.RowHeadersVisible = false;
            this.dgvPanen.RowTemplate.Height = 36;
            this.dgvPanen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPanen.Size = new System.Drawing.Size(792, 346);
            this.dgvPanen.TabIndex = 3;
            this.dgvPanen.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPanen_CellClick);
            // 
            // kolNo
            // 
            this.kolNo.HeaderText = "No";
            this.kolNo.MinimumWidth = 40;
            this.kolNo.Name = "No";
            // 
            // kolTanggal
            // 
            this.kolTanggal.HeaderText = "Tanggal";
            this.kolTanggal.MinimumWidth = 100;
            this.kolTanggal.Name = "Tanggal";
            // 
            // kolKomoditasGrid
            // 
            this.kolKomoditasGrid.HeaderText = "Komoditas";
            this.kolKomoditasGrid.MinimumWidth = 120;
            this.kolKomoditasGrid.Name = "Komoditas";
            // 
            // kolLokasi
            // 
            this.kolLokasi.HeaderText = "Lokasi";
            this.kolLokasi.MinimumWidth = 100;
            this.kolLokasi.Name = "Lokasi";
            // 
            // kolPanen
            // 
            this.kolPanen.HeaderText = "Panen (kg)";
            this.kolPanen.MinimumWidth = 90;
            this.kolPanen.Name = "Panen";
            // 
            // kolDistribusi
            // 
            this.kolDistribusi.HeaderText = "Distribusi (kg)";
            this.kolDistribusi.MinimumWidth = 110;
            this.kolDistribusi.Name = "Distribusi";
            // 
            // kolFoodLoss
            // 
            this.kolFoodLoss.HeaderText = "Food Loss (kg)";
            this.kolFoodLoss.MinimumWidth = 110;
            this.kolFoodLoss.Name = "FoodLossKg";
            // 
            // FormPencatatan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.panelKonten);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormPencatatan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP - Pencatatan Hasil Panen";
            this.panelSidebar.ResumeLayout(false);
            this.panelKonten.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.tblInput.ResumeLayout(false);
            this.fieldTanggal.ResumeLayout(false);
            this.fieldKomoditas.ResumeLayout(false);
            this.fieldLokasi.ResumeLayout(false);
            this.fieldBerat.ResumeLayout(false);
            this.fieldFoodLoss.ResumeLayout(false);
            this.fieldDistribusi.ResumeLayout(false);
            this.panelTombol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanen)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblPencatatan;
        private System.Windows.Forms.Button btnAlokasi;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Button btnManajemen;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel panelKonten;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TableLayoutPanel tblInput;
        private System.Windows.Forms.Panel fieldTanggal;
        private System.Windows.Forms.Label lblTanggal;
        private System.Windows.Forms.DateTimePicker dtpTanggal;
        private System.Windows.Forms.Panel fieldKomoditas;
        private System.Windows.Forms.Label lblKomoditasField;
        private System.Windows.Forms.ComboBox cmbKomoditas;
        private System.Windows.Forms.Panel fieldLokasi;
        private System.Windows.Forms.Label lblLokasi;
        private System.Windows.Forms.TextBox txtLokasi;
        private System.Windows.Forms.Panel fieldBerat;
        private System.Windows.Forms.Label lblBerat;
        private System.Windows.Forms.TextBox txtBeratPanen;
        private System.Windows.Forms.Panel fieldFoodLoss;
        private System.Windows.Forms.Label lblFoodLoss;
        private System.Windows.Forms.TextBox txtFoodLossKg;
        private System.Windows.Forms.Panel fieldDistribusi;
        private System.Windows.Forms.Label lblDistribusi;
        private System.Windows.Forms.TextBox txtBeratDistribusi;
        private System.Windows.Forms.FlowLayoutPanel panelTombol;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.DataGridView dgvPanen;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTanggal;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolKomoditasGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolLokasi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPanen;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolDistribusi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolFoodLoss;
    }
}
