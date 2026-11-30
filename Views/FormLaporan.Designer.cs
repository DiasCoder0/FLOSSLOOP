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
            konten = new Panel();
            dgvRekap = new DataGridView();
            kolNo = new DataGridViewTextBoxColumn();
            kolKomoditas = new DataGridViewTextBoxColumn();
            kolTotalPanen = new DataGridViewTextBoxColumn();
            kolTotalDistribusi = new DataGridViewTextBoxColumn();
            kolTotalFoodLoss = new DataGridViewTextBoxColumn();
            kolPersenSusut = new DataGridViewTextBoxColumn();
            kolJumlahTransaksi = new DataGridViewTextBoxColumn();
            kolBaris = new DataGridViewTextBoxColumn();
            lblTabel = new Label();
            kartu = new Panel();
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
            barisFilter = new FlowLayoutPanel();
            lblDari = new Label();
            dtpDari = new DateTimePicker();
            lblSampai = new Label();
            dtpSampai = new DateTimePicker();
            lblKomoditas = new Label();
            cmbFilterKomoditas = new ComboBox();
            btnTerapkan = new Button();
            btnResetFilter = new Button();
            subJudul = new Label();
            judul = new Label();
            konten.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRekap).BeginInit();
            kartu.SuspendLayout();
            tblKartu.SuspendLayout();
            panelKartu0.SuspendLayout();
            panelKartu1.SuspendLayout();
            panelKartu2.SuspendLayout();
            panelKartu3.SuspendLayout();
            grpFilter.SuspendLayout();
            barisFilter.SuspendLayout();
            SuspendLayout();
            // 
            // konten
            // 
            konten.BackColor = Color.FromArgb(240, 240, 240);
            konten.Controls.Add(dgvRekap);
            konten.Controls.Add(lblTabel);
            konten.Controls.Add(kartu);
            konten.Controls.Add(grpFilter);
            konten.Controls.Add(subJudul);
            konten.Controls.Add(judul);
            konten.Dock = DockStyle.Fill;
            konten.Location = new Point(0, 0);
            konten.Name = "konten";
            konten.Padding = new Padding(24, 20, 24, 20);
            konten.Size = new Size(980, 620);
            konten.TabIndex = 0;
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
            dgvRekap.ColumnHeadersHeight = 36;
            dgvRekap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRekap.Columns.AddRange(new DataGridViewColumn[] { kolNo, kolKomoditas, kolTotalPanen, kolTotalDistribusi, kolTotalFoodLoss, kolPersenSusut, kolJumlahTransaksi, kolBaris });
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
            dgvRekap.Location = new Point(24, 292);
            dgvRekap.MultiSelect = false;
            dgvRekap.Name = "dgvRekap";
            dgvRekap.ReadOnly = true;
            dgvRekap.RowHeadersVisible = false;
            dgvRekap.RowHeadersWidth = 51;
            dgvRekap.RowTemplate.Height = 36;
            dgvRekap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRekap.Size = new Size(932, 308);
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
            kolTotalFoodLoss.MinimumWidth = 110;
            kolTotalFoodLoss.Name = "kolTotalFoodLoss";
            kolTotalFoodLoss.ReadOnly = true;
            // 
            // kolPersenSusut
            // 
            kolPersenSusut.HeaderText = "Susut (%)";
            kolPersenSusut.MinimumWidth = 90;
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
            kolBaris.HeaderText = "";
            kolBaris.MinimumWidth = 140;
            kolBaris.Name = "kolBaris";
            kolBaris.ReadOnly = true;
            // 
            // lblTabel
            // 
            lblTabel.Dock = DockStyle.Top;
            lblTabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTabel.Location = new Point(24, 258);
            lblTabel.Name = "lblTabel";
            lblTabel.Padding = new Padding(0, 0, 0, 6);
            lblTabel.Size = new Size(932, 34);
            lblTabel.TabIndex = 4;
            lblTabel.Text = "Rekap per Komoditas";
            lblTabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // kartu
            // 
            kartu.Controls.Add(tblKartu);
            kartu.Dock = DockStyle.Top;
            kartu.Location = new Point(24, 162);
            kartu.Name = "kartu";
            kartu.Padding = new Padding(0, 4, 0, 12);
            kartu.Size = new Size(932, 96);
            kartu.TabIndex = 3;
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
            tblKartu.Size = new Size(932, 80);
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
            panelKartu0.Size = new Size(227, 80);
            panelKartu0.TabIndex = 0;
            // 
            // lblTotalPanen
            // 
            lblTotalPanen.Dock = DockStyle.Fill;
            lblTotalPanen.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalPanen.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalPanen.Location = new Point(14, 32);
            lblTotalPanen.Name = "lblTotalPanen";
            lblTotalPanen.Size = new Size(197, 36);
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
            lblJudulKartu0.Size = new Size(197, 22);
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
            panelKartu1.Location = new Point(239, 0);
            panelKartu1.Margin = new Padding(6, 0, 6, 0);
            panelKartu1.Name = "panelKartu1";
            panelKartu1.Padding = new Padding(14, 10, 14, 10);
            panelKartu1.Size = new Size(221, 80);
            panelKartu1.TabIndex = 1;
            // 
            // lblTotalDistribusi
            // 
            lblTotalDistribusi.Dock = DockStyle.Fill;
            lblTotalDistribusi.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalDistribusi.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalDistribusi.Location = new Point(14, 32);
            lblTotalDistribusi.Name = "lblTotalDistribusi";
            lblTotalDistribusi.Size = new Size(191, 36);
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
            lblJudulKartu1.Size = new Size(191, 22);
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
            panelKartu2.Location = new Point(472, 0);
            panelKartu2.Margin = new Padding(6, 0, 6, 0);
            panelKartu2.Name = "panelKartu2";
            panelKartu2.Padding = new Padding(14, 10, 14, 10);
            panelKartu2.Size = new Size(221, 80);
            panelKartu2.TabIndex = 2;
            // 
            // lblTotalFoodLoss
            // 
            lblTotalFoodLoss.Dock = DockStyle.Fill;
            lblTotalFoodLoss.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalFoodLoss.ForeColor = Color.FromArgb(46, 125, 50);
            lblTotalFoodLoss.Location = new Point(14, 32);
            lblTotalFoodLoss.Name = "lblTotalFoodLoss";
            lblTotalFoodLoss.Size = new Size(191, 36);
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
            lblJudulKartu2.Size = new Size(191, 22);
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
            panelKartu3.Location = new Point(705, 0);
            panelKartu3.Margin = new Padding(6, 0, 0, 0);
            panelKartu3.Name = "panelKartu3";
            panelKartu3.Padding = new Padding(14, 10, 14, 10);
            panelKartu3.Size = new Size(227, 80);
            panelKartu3.TabIndex = 3;
            // 
            // lblPersenSusut
            // 
            lblPersenSusut.Dock = DockStyle.Fill;
            lblPersenSusut.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPersenSusut.ForeColor = Color.FromArgb(46, 125, 50);
            lblPersenSusut.Location = new Point(14, 32);
            lblPersenSusut.Name = "lblPersenSusut";
            lblPersenSusut.Size = new Size(197, 36);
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
            lblJudulKartu3.Size = new Size(197, 22);
            lblJudulKartu3.TabIndex = 0;
            lblJudulKartu3.Text = "Persentase Susut (%)";
            lblJudulKartu3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpFilter
            // 
            grpFilter.Controls.Add(barisFilter);
            grpFilter.Dock = DockStyle.Top;
            grpFilter.Location = new Point(24, 90);
            grpFilter.Name = "grpFilter";
            grpFilter.Padding = new Padding(10, 8, 10, 8);
            grpFilter.Size = new Size(932, 72);
            grpFilter.TabIndex = 2;
            grpFilter.TabStop = false;
            grpFilter.Text = "Filter Laporan";
            // 
            // barisFilter
            // 
            barisFilter.Controls.Add(lblDari);
            barisFilter.Controls.Add(dtpDari);
            barisFilter.Controls.Add(lblSampai);
            barisFilter.Controls.Add(dtpSampai);
            barisFilter.Controls.Add(lblKomoditas);
            barisFilter.Controls.Add(cmbFilterKomoditas);
            barisFilter.Controls.Add(btnTerapkan);
            barisFilter.Controls.Add(btnResetFilter);
            barisFilter.Dock = DockStyle.Fill;
            barisFilter.Location = new Point(10, 31);
            barisFilter.Name = "barisFilter";
            barisFilter.Size = new Size(912, 33);
            barisFilter.TabIndex = 0;
            barisFilter.WrapContents = false;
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
            lblKomoditas.Location = new Point(406, 0);
            lblKomoditas.Name = "lblKomoditas";
            lblKomoditas.Padding = new Padding(0, 8, 6, 0);
            lblKomoditas.Size = new Size(97, 31);
            lblKomoditas.TabIndex = 4;
            lblKomoditas.Text = "Komoditas";
            // 
            // cmbFilterKomoditas
            // 
            cmbFilterKomoditas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterKomoditas.Location = new Point(509, 3);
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
            btnTerapkan.Location = new Point(675, 3);
            btnTerapkan.Name = "btnTerapkan";
            btnTerapkan.Size = new Size(130, 32);
            btnTerapkan.TabIndex = 6;
            btnTerapkan.Text = "Terapkan Filter";
            btnTerapkan.UseVisualStyleBackColor = false;
            btnTerapkan.Click += BtnTerapkan_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.BackColor = Color.Gainsboro;
            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.Location = new Point(811, 3);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(80, 32);
            btnResetFilter.TabIndex = 7;
            btnResetFilter.Text = "Reset";
            btnResetFilter.UseVisualStyleBackColor = false;
            btnResetFilter.Click += BtnResetFilter_Click;
            // 
            // subJudul
            // 
            subJudul.Dock = DockStyle.Top;
            subJudul.ForeColor = Color.Gray;
            subJudul.Location = new Point(24, 64);
            subJudul.Name = "subJudul";
            subJudul.Size = new Size(932, 26);
            subJudul.TabIndex = 1;
            subJudul.Text = "Rekap total panen, distribusi, dan susut per komoditas";
            subJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // judul
            // 
            judul.Dock = DockStyle.Top;
            judul.Font = new Font("Segoe UI", 16F);
            judul.Location = new Point(24, 20);
            judul.Name = "judul";
            judul.Size = new Size(932, 44);
            judul.TabIndex = 0;
            judul.Text = "Laporan Hasil Panen";
            judul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormLaporan
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(980, 620);
            Controls.Add(konten);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 520);
            Name = "FormLaporan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FLOSSLOOP - Laporan Hasil Panen";
            konten.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRekap).EndInit();
            kartu.ResumeLayout(false);
            tblKartu.ResumeLayout(false);
            panelKartu0.ResumeLayout(false);
            panelKartu1.ResumeLayout(false);
            panelKartu2.ResumeLayout(false);
            panelKartu3.ResumeLayout(false);
            grpFilter.ResumeLayout(false);
            barisFilter.ResumeLayout(false);
            barisFilter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel konten;
        private System.Windows.Forms.Label judul;
        private System.Windows.Forms.Label subJudul;
        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.FlowLayoutPanel barisFilter;
        private System.Windows.Forms.Label lblDari;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.Label lblSampai;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label lblKomoditas;
        private System.Windows.Forms.ComboBox cmbFilterKomoditas;
        private System.Windows.Forms.Button btnTerapkan;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Panel kartu;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn kolPersenSusut;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolJumlahTransaksi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolBaris;
    }
}
