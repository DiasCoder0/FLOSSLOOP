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
            panelKonten = new Panel();
            dgvRekap = new DataGridView();
            kolNo = new DataGridViewTextBoxColumn();
            kolKomoditas = new DataGridViewTextBoxColumn();
            kolTotalPanen = new DataGridViewTextBoxColumn();
            kolTotalDistribusi = new DataGridViewTextBoxColumn();
            kolTotalFoodLoss = new DataGridViewTextBoxColumn();
            kolTotalKompos = new DataGridViewTextBoxColumn();
            kolTotalPakan = new DataGridViewTextBoxColumn();
            kolTotalPoc = new DataGridViewTextBoxColumn();
            kolTotalEcoenzyme = new DataGridViewTextBoxColumn();
            kolPersenSusut = new DataGridViewTextBoxColumn();
            kolPenyebab = new DataGridViewTextBoxColumn();
            kolRugiRp = new DataGridViewTextBoxColumn();
            kolSelamatRp = new DataGridViewTextBoxColumn();
            kolJumlahTransaksi = new DataGridViewTextBoxColumn();
            kolBaris = new DataGridViewTextBoxColumn();
            kolRekomendasi = new DataGridViewTextBoxColumn();
            lblTabel = new Label();
            panelInsight = new Panel();
            lblInsight = new Label();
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
            panelKartu4 = new Panel();
            lblPersenSelamat = new Label();
            lblJudulKartu4 = new Label();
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
            btnExportCsv = new Button();
            lblSubJudul = new Label();
            lblJudul = new Label();
            panelKonten.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRekap).BeginInit();
            panelInsight.SuspendLayout();
            panelRingkasan.SuspendLayout();
            tblKartu.SuspendLayout();
            panelKartu0.SuspendLayout();
            panelKartu1.SuspendLayout();
            panelKartu2.SuspendLayout();
            panelKartu3.SuspendLayout();
            panelKartu4.SuspendLayout();
            grpFilter.SuspendLayout();
            flpFilter.SuspendLayout();
            SuspendLayout();
            // 
            // panelKonten
            // 
            panelKonten.BackColor = Color.FromArgb(244, 245, 247);
            panelKonten.Controls.Add(dgvRekap);
            panelKonten.Controls.Add(lblTabel);
            panelKonten.Controls.Add(panelInsight);
            panelKonten.Controls.Add(panelRingkasan);
            panelKonten.Controls.Add(grpFilter);
            panelKonten.Controls.Add(lblSubJudul);
            panelKonten.Controls.Add(lblJudul);
            panelKonten.Dock = DockStyle.Fill;
            panelKonten.Location = new Point(0, 0);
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
            dgvRekap.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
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
            dgvRekap.Columns.AddRange(new DataGridViewColumn[] { kolNo, kolKomoditas, kolTotalPanen, kolTotalDistribusi, kolTotalFoodLoss, kolTotalKompos, kolTotalPakan, kolTotalPoc, kolTotalEcoenzyme, kolPersenSusut, kolPenyebab, kolRugiRp, kolSelamatRp, kolJumlahTransaksi, kolBaris, kolRekomendasi });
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
            kolNo.FillWeight = 45F;
            kolNo.HeaderText = "No";
            kolNo.MinimumWidth = 36;
            kolNo.Name = "kolNo";
            kolNo.ReadOnly = true;
            // 
            // kolKomoditas
            // 
            kolKomoditas.HeaderText = "Komoditas";
            kolKomoditas.MinimumWidth = 85;
            kolKomoditas.Name = "kolKomoditas";
            kolKomoditas.ReadOnly = true;
            // 
            // kolTotalPanen
            // 
            kolTotalPanen.HeaderText = "Panen (kg)";
            kolTotalPanen.MinimumWidth = 75;
            kolTotalPanen.Name = "kolTotalPanen";
            kolTotalPanen.ReadOnly = true;
            // 
            // kolTotalDistribusi
            // 
            kolTotalDistribusi.HeaderText = "Distribusi (kg)";
            kolTotalDistribusi.MinimumWidth = 80;
            kolTotalDistribusi.Name = "kolTotalDistribusi";
            kolTotalDistribusi.ReadOnly = true;
            // 
            // kolTotalFoodLoss
            // 
            kolTotalFoodLoss.HeaderText = "Loss (kg)";
            kolTotalFoodLoss.MinimumWidth = 70;
            kolTotalFoodLoss.Name = "kolTotalFoodLoss";
            kolTotalFoodLoss.ReadOnly = true;
            // 
            // kolTotalKompos
            // 
            kolTotalKompos.HeaderText = "Kompos (kg)";
            kolTotalKompos.MinimumWidth = 75;
            kolTotalKompos.Name = "kolTotalKompos";
            kolTotalKompos.ReadOnly = true;
            // 
            // kolTotalPakan
            // 
            kolTotalPakan.HeaderText = "Pakan (kg)";
            kolTotalPakan.MinimumWidth = 70;
            kolTotalPakan.Name = "kolTotalPakan";
            kolTotalPakan.ReadOnly = true;
            // 
            // kolTotalPoc
            // 
            kolTotalPoc.HeaderText = "POC (kg)";
            kolTotalPoc.MinimumWidth = 90;
            kolTotalPoc.Name = "kolTotalPoc";
            kolTotalPoc.ReadOnly = true;
            // 
            // kolTotalEcoenzyme
            // 
            kolTotalEcoenzyme.HeaderText = "Ecoenzyme (kg)";
            kolTotalEcoenzyme.MinimumWidth = 105;
            kolTotalEcoenzyme.Name = "kolTotalEcoenzyme";
            kolTotalEcoenzyme.ReadOnly = true;
            // 
            // kolPersenSusut
            // 
            kolPersenSusut.HeaderText = "Susut (%)";
            kolPersenSusut.MinimumWidth = 65;
            kolPersenSusut.Name = "kolPersenSusut";
            kolPersenSusut.ReadOnly = true;
            // 
            // kolPenyebab
            // 
            kolPenyebab.FillWeight = 120F;
            kolPenyebab.HeaderText = "Penyebab Dominan";
            kolPenyebab.MinimumWidth = 110;
            kolPenyebab.Name = "kolPenyebab";
            kolPenyebab.ReadOnly = true;
            // 
            // kolRugiRp
            // 
            kolRugiRp.HeaderText = "Est. Rugi (Rp)";
            kolRugiRp.MinimumWidth = 90;
            kolRugiRp.Name = "kolRugiRp";
            kolRugiRp.ReadOnly = true;
            // 
            // kolSelamatRp
            // 
            kolSelamatRp.HeaderText = "Nilai Selamat (Rp)";
            kolSelamatRp.MinimumWidth = 95;
            kolSelamatRp.Name = "kolSelamatRp";
            kolSelamatRp.ReadOnly = true;
            // 
            // kolJumlahTransaksi
            // 
            kolJumlahTransaksi.FillWeight = 60F;
            kolJumlahTransaksi.HeaderText = "Jml Panen";
            kolJumlahTransaksi.MinimumWidth = 65;
            kolJumlahTransaksi.Name = "kolJumlahTransaksi";
            kolJumlahTransaksi.ReadOnly = true;
            // 
            // kolBaris
            // 
            kolBaris.FillWeight = 110F;
            kolBaris.HeaderText = "Distribusi vs Loss";
            kolBaris.MinimumWidth = 95;
            kolBaris.Name = "kolBaris";
            kolBaris.ReadOnly = true;
            // 
            // kolRekomendasi
            // 
            kolRekomendasi.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            kolRekomendasi.FillWeight = 220F;
            kolRekomendasi.HeaderText = "Rekomendasi Tindakan";
            kolRekomendasi.MinimumWidth = 180;
            kolRekomendasi.Name = "kolRekomendasi";
            kolRekomendasi.ReadOnly = true;
            // 
            // lblTabel
            // 
            lblTabel.Dock = DockStyle.Top;
            lblTabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTabel.Location = new Point(24, 342);
            lblTabel.Name = "lblTabel";
            lblTabel.Padding = new Padding(0, 0, 0, 6);
            lblTabel.Size = new Size(708, 34);
            lblTabel.TabIndex = 4;
            lblTabel.Text = "Rekap per Komoditas";
            lblTabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // panelInsight
            // 
            panelInsight.BackColor = Color.FromArgb(255, 251, 235);
            panelInsight.BorderStyle = BorderStyle.FixedSingle;
            panelInsight.Controls.Add(lblInsight);
            panelInsight.Dock = DockStyle.Top;
            panelInsight.Location = new Point(24, 298);
            panelInsight.Name = "panelInsight";
            panelInsight.Padding = new Padding(14, 6, 14, 6);
            panelInsight.Size = new Size(708, 56);
            panelInsight.TabIndex = 6;
            // 
            // lblInsight
            // 
            lblInsight.Dock = DockStyle.Fill;
            lblInsight.Font = new Font("Segoe UI", 9.5F);
            lblInsight.ForeColor = Color.FromArgb(146, 64, 14);
            lblInsight.Location = new Point(14, 6);
            lblInsight.Name = "lblInsight";
            lblInsight.Size = new Size(678, 42);
            lblInsight.TabIndex = 0;
            lblInsight.Text = "Memuat ringkasan evaluasi...";
            lblInsight.TextAlign = ContentAlignment.MiddleLeft;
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
            tblKartu.ColumnCount = 5;
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblKartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblKartu.Controls.Add(panelKartu0, 0, 0);
            tblKartu.Controls.Add(panelKartu1, 1, 0);
            tblKartu.Controls.Add(panelKartu2, 2, 0);
            tblKartu.Controls.Add(panelKartu3, 3, 0);
            tblKartu.Controls.Add(panelKartu4, 4, 0);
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
            panelKartu3.Margin = new Padding(6, 0, 6, 0);
            panelKartu3.Name = "panelKartu3";
            panelKartu3.Padding = new Padding(14, 10, 14, 10);
            panelKartu3.Size = new Size(135, 80);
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
            // panelKartu4
            // 
            panelKartu4.BackColor = Color.White;
            panelKartu4.BorderStyle = BorderStyle.FixedSingle;
            panelKartu4.Controls.Add(lblPersenSelamat);
            panelKartu4.Controls.Add(lblJudulKartu4);
            panelKartu4.Dock = DockStyle.Fill;
            panelKartu4.Location = new Point(568, 0);
            panelKartu4.Margin = new Padding(6, 0, 0, 0);
            panelKartu4.Name = "panelKartu4";
            panelKartu4.Padding = new Padding(14, 10, 14, 10);
            panelKartu4.Size = new Size(140, 80);
            panelKartu4.TabIndex = 4;
            // 
            // lblPersenSelamat
            // 
            lblPersenSelamat.Dock = DockStyle.Fill;
            lblPersenSelamat.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPersenSelamat.ForeColor = Color.FromArgb(46, 125, 50);
            lblPersenSelamat.Location = new Point(14, 32);
            lblPersenSelamat.Name = "lblPersenSelamat";
            lblPersenSelamat.Size = new Size(110, 36);
            lblPersenSelamat.TabIndex = 1;
            lblPersenSelamat.Text = "0.0";
            lblPersenSelamat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblJudulKartu4
            // 
            lblJudulKartu4.Dock = DockStyle.Top;
            lblJudulKartu4.Font = new Font("Segoe UI", 9F);
            lblJudulKartu4.ForeColor = Color.Gray;
            lblJudulKartu4.Location = new Point(14, 10);
            lblJudulKartu4.Name = "lblJudulKartu4";
            lblJudulKartu4.Size = new Size(110, 22);
            lblJudulKartu4.TabIndex = 0;
            lblJudulKartu4.Text = "Terselamatkan (%)";
            lblJudulKartu4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpFilter
            // 
            grpFilter.BackColor = Color.White;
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
            flpFilter.Controls.Add(btnExportCsv);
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
            // btnExportCsv
            // 
            btnExportCsv.BackColor = Color.FromArgb(30, 64, 175);
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(494, 39);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(115, 32);
            btnExportCsv.TabIndex = 8;
            btnExportCsv.Text = "Export CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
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
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1056, 668);
            Controls.Add(panelKonten);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(680, 515);
            Name = "FormLaporan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FLOSSLOOP - Laporan Hasil Panen";
            panelKonten.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRekap).EndInit();
            panelInsight.ResumeLayout(false);
            panelRingkasan.ResumeLayout(false);
            tblKartu.ResumeLayout(false);
            panelKartu0.ResumeLayout(false);
            panelKartu1.ResumeLayout(false);
            panelKartu2.ResumeLayout(false);
            panelKartu3.ResumeLayout(false);
            panelKartu4.ResumeLayout(false);
            grpFilter.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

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
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Panel panelInsight;
        private System.Windows.Forms.Label lblInsight;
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
        private System.Windows.Forms.Panel panelKartu4;
        private System.Windows.Forms.Label lblJudulKartu4;
        private System.Windows.Forms.Label lblPersenSelamat;
        private System.Windows.Forms.Label lblTabel;
        private System.Windows.Forms.DataGridView dgvRekap;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolKomoditas;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalPanen;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalDistribusi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalFoodLoss;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalKompos;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalPakan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalPoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolTotalEcoenzyme;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPersenSusut;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPenyebab;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolRugiRp;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolSelamatRp;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolJumlahTransaksi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolBaris;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolRekomendasi;
    }
}
