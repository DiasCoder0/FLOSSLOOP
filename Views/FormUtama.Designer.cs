namespace FLOSSLOOP.Views
{
    partial class FormUtama
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelGaris = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnPencatatan = new System.Windows.Forms.Button();
            this.btnAlokasi = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnManajemen = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.PanelUtama = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.SuspendLayout();
            //
            // panelSidebar
            //
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.panelGaris);
            this.panelSidebar.Controls.Add(this.btnManajemen);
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
            this.panelSidebar.Visible = false;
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
            this.btnAlokasi.TabIndex = 1;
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
            this.btnLaporan.ForeColor = System.Drawing.Color.Black;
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
            // PanelUtama
            //
            this.PanelUtama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelUtama.Location = new System.Drawing.Point(220, 0);
            this.PanelUtama.Name = "PanelUtama";
            this.PanelUtama.Size = new System.Drawing.Size(840, 640);
            this.PanelUtama.TabIndex = 1;
            //
            // FormUtama
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.PanelUtama);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormUtama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelGaris;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Button btnAlokasi;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Button btnManajemen;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel PanelUtama;
    }
}
