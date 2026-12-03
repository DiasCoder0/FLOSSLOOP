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
            this.fieldPenyebab = new System.Windows.Forms.Panel();
            this.lblPenyebab = new System.Windows.Forms.Label();
            this.cmbPenyebab = new System.Windows.Forms.ComboBox();
            this.fieldHarga = new System.Windows.Forms.Panel();
            this.lblHarga = new System.Windows.Forms.Label();
            this.txtHargaPerKg = new System.Windows.Forms.TextBox();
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
            this.kolSusut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolPenyebab = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolRugi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelKonten.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.tblInput.SuspendLayout();
            this.fieldTanggal.SuspendLayout();
            this.fieldKomoditas.SuspendLayout();
            this.fieldLokasi.SuspendLayout();
            this.fieldBerat.SuspendLayout();
            this.fieldFoodLoss.SuspendLayout();
            this.fieldDistribusi.SuspendLayout();
            this.fieldPenyebab.SuspendLayout();
            this.fieldHarga.SuspendLayout();
            this.panelTombol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanen)).BeginInit();
            this.SuspendLayout();
            // 
            // panelKonten
            // 
            this.panelKonten.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.panelKonten.Controls.Add(this.dgvPanen);
            this.panelKonten.Controls.Add(this.lblData);
            this.panelKonten.Controls.Add(this.grpInput);
            this.panelKonten.Controls.Add(this.lblJudul);
            this.panelKonten.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKonten.Location = new System.Drawing.Point(0, 0);
            this.panelKonten.Name = "panelKonten";
            this.panelKonten.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.panelKonten.Size = new System.Drawing.Size(840, 640);
            this.panelKonten.TabIndex = 1;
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
            this.grpInput.BackColor = System.Drawing.Color.White;
            this.grpInput.Controls.Add(this.tblInput);
            this.grpInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpInput.Height = 224;
            this.grpInput.Location = new System.Drawing.Point(24, 64);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.grpInput.Size = new System.Drawing.Size(792, 224);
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
            this.tblInput.Controls.Add(this.fieldPenyebab, 2, 1);
            this.tblInput.Controls.Add(this.fieldHarga, 3, 1);
            this.tblInput.Controls.Add(this.panelTombol, 0, 2);
            this.tblInput.SetColumnSpan(this.panelTombol, 4);
            this.tblInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblInput.Location = new System.Drawing.Point(10, 29);
            this.tblInput.Name = "tblInput";
            this.tblInput.RowCount = 3;
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tblInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblInput.Size = new System.Drawing.Size(772, 187);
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
            this.cmbKomoditas.Items.AddRange(new object[] { "Bayam", "Kangkung", "Tomat", "Cabai", "Wortel", "Sawi", "Apel", "Jeruk", "Mangga", "Nanas" });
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
            // fieldPenyebab
            // 
            this.fieldPenyebab.Controls.Add(this.cmbPenyebab);
            this.fieldPenyebab.Controls.Add(this.lblPenyebab);
            this.fieldPenyebab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldPenyebab.Location = new System.Drawing.Point(389, 69);
            this.fieldPenyebab.Name = "fieldPenyebab";
            this.fieldPenyebab.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldPenyebab.Size = new System.Drawing.Size(187, 60);
            this.fieldPenyebab.TabIndex = 6;
            // 
            // lblPenyebab
            // 
            this.lblPenyebab.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPenyebab.Height = 26;
            this.lblPenyebab.Location = new System.Drawing.Point(0, 0);
            this.lblPenyebab.Name = "lblPenyebab";
            this.lblPenyebab.Size = new System.Drawing.Size(173, 26);
            this.lblPenyebab.TabIndex = 0;
            this.lblPenyebab.Text = "Penyebab Food Loss";
            this.lblPenyebab.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbPenyebab
            // 
            this.cmbPenyebab.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbPenyebab.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPenyebab.Items.AddRange(new object[] { "Tidak Ada", "Hama/Penyakit", "Memar Pascapanen", "Sortasi/Ukuran", "Penyimpanan/Busuk", "Telat Distribusi", "Lainnya" });
            this.cmbPenyebab.Location = new System.Drawing.Point(0, 26);
            this.cmbPenyebab.Name = "cmbPenyebab";
            this.cmbPenyebab.Size = new System.Drawing.Size(173, 28);
            this.cmbPenyebab.TabIndex = 1;
            // 
            // fieldHarga
            // 
            this.fieldHarga.Controls.Add(this.txtHargaPerKg);
            this.fieldHarga.Controls.Add(this.lblHarga);
            this.fieldHarga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fieldHarga.Location = new System.Drawing.Point(582, 69);
            this.fieldHarga.Name = "fieldHarga";
            this.fieldHarga.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.fieldHarga.Size = new System.Drawing.Size(187, 60);
            this.fieldHarga.TabIndex = 7;
            // 
            // lblHarga
            // 
            this.lblHarga.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHarga.Height = 26;
            this.lblHarga.Location = new System.Drawing.Point(0, 0);
            this.lblHarga.Name = "lblHarga";
            this.lblHarga.Size = new System.Drawing.Size(173, 26);
            this.lblHarga.TabIndex = 0;
            this.lblHarga.Text = "Harga Jual/kg (Rp)";
            this.lblHarga.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtHargaPerKg
            // 
            this.txtHargaPerKg.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtHargaPerKg.Location = new System.Drawing.Point(0, 26);
            this.txtHargaPerKg.Name = "txtHargaPerKg";
            this.txtHargaPerKg.Size = new System.Drawing.Size(173, 27);
            this.txtHargaPerKg.TabIndex = 1;
            // 
            // panelTombol
            // 
            this.panelTombol.Controls.Add(this.btnSimpan);
            this.panelTombol.Controls.Add(this.btnHapus);
            this.panelTombol.Controls.Add(this.btnReset);
            this.panelTombol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTombol.Location = new System.Drawing.Point(3, 132);
            this.panelTombol.Name = "panelTombol";
            this.panelTombol.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.panelTombol.Size = new System.Drawing.Size(766, 52);
            this.panelTombol.TabIndex = 8;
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
            this.kolFoodLoss,
            this.kolSusut,
            this.kolPenyebab,
            this.kolRugi});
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
            // kolSusut
            // 
            this.kolSusut.HeaderText = "Susut (%)";
            this.kolSusut.MinimumWidth = 80;
            this.kolSusut.Name = "SusutPersen";
            // 
            // kolPenyebab
            // 
            this.kolPenyebab.HeaderText = "Penyebab Loss";
            this.kolPenyebab.MinimumWidth = 130;
            this.kolPenyebab.Name = "PenyebabLoss";
            // 
            // kolRugi
            // 
            this.kolRugi.HeaderText = "Est. Rugi (Rp)";
            this.kolRugi.MinimumWidth = 110;
            this.kolRugi.Name = "EstimasiRugiRp";
            // 
            // FormPencatatan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1056, 668);
            this.Controls.Add(this.panelKonten);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(680, 560);
            this.Name = "FormPencatatan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP - Pencatatan Hasil Panen";
            this.panelKonten.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.tblInput.ResumeLayout(false);
            this.fieldTanggal.ResumeLayout(false);
            this.fieldKomoditas.ResumeLayout(false);
            this.fieldLokasi.ResumeLayout(false);
            this.fieldBerat.ResumeLayout(false);
            this.fieldFoodLoss.ResumeLayout(false);
            this.fieldDistribusi.ResumeLayout(false);
            this.fieldPenyebab.ResumeLayout(false);
            this.fieldHarga.ResumeLayout(false);
            this.panelTombol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPanen)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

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
        private System.Windows.Forms.Panel fieldPenyebab;
        private System.Windows.Forms.Label lblPenyebab;
        private System.Windows.Forms.ComboBox cmbPenyebab;
        private System.Windows.Forms.Panel fieldHarga;
        private System.Windows.Forms.Label lblHarga;
        private System.Windows.Forms.TextBox txtHargaPerKg;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn kolSusut;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPenyebab;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolRugi;
    }
}
