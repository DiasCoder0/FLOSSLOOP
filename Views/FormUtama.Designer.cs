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
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelUserInfo = new System.Windows.Forms.Panel();
            this.lblUserNama = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.panelGarisUser = new System.Windows.Forms.Panel();
            this.panelIndikator = new System.Windows.Forms.Panel();
            this.btnPencatatan = new System.Windows.Forms.Button();
            this.btnAlokasi = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnManajemen = new System.Windows.Forms.Button();
            this.panelBawah = new System.Windows.Forms.Panel();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.panelGarisTop = new System.Windows.Forms.Panel();
            this.lblHalamanAktif = new System.Windows.Forms.Label();
            this.lblRingkasRole = new System.Windows.Forms.Label();
            this.PanelUtama = new System.Windows.Forms.Panel();

            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelUserInfo.SuspendLayout();
            this.panelBawah.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            this.SuspendLayout();

            //
            // panelSidebar
            //
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.panelSidebar.Controls.Add(this.panelIndikator);
            this.panelSidebar.Controls.Add(this.btnManajemen);
            this.panelSidebar.Controls.Add(this.btnLaporan);
            this.panelSidebar.Controls.Add(this.btnAlokasi);
            this.panelSidebar.Controls.Add(this.btnPencatatan);
            this.panelSidebar.Controls.Add(this.panelUserInfo);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Controls.Add(this.panelBawah);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(224, 720);
            this.panelSidebar.TabIndex = 0;
            this.panelSidebar.Visible = false;

            //
            // panelLogo
            //
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(28, 34, 40);
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(224, 64);
            this.panelLogo.TabIndex = 0;

            //
            // lblLogo
            //
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(224, 64);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "●  FLOSSLOOP";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // panelUserInfo
            //
            this.panelUserInfo.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.panelUserInfo.Controls.Add(this.lblUserRole);
            this.panelUserInfo.Controls.Add(this.lblUserNama);
            this.panelUserInfo.Controls.Add(this.panelGarisUser);
            this.panelUserInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUserInfo.Location = new System.Drawing.Point(0, 64);
            this.panelUserInfo.Name = "panelUserInfo";
            this.panelUserInfo.Padding = new System.Windows.Forms.Padding(16, 18, 16, 16);
            this.panelUserInfo.Size = new System.Drawing.Size(224, 84);
            this.panelUserInfo.TabIndex = 1;

            //
            // lblUserNama
            //
            this.lblUserNama.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUserNama.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblUserNama.ForeColor = System.Drawing.Color.White;
            this.lblUserNama.Location = new System.Drawing.Point(16, 18);
            this.lblUserNama.Name = "lblUserNama";
            this.lblUserNama.Size = new System.Drawing.Size(192, 24);
            this.lblUserNama.TabIndex = 0;
            this.lblUserNama.Text = "Nama User";
            this.lblUserNama.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // lblUserRole
            //
            this.lblUserRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(142, 150, 157);
            this.lblUserRole.Location = new System.Drawing.Point(16, 42);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(192, 20);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Role";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // panelGarisUser
            //
            this.panelGarisUser.BackColor = System.Drawing.Color.FromArgb(52, 62, 71);
            this.panelGarisUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelGarisUser.Location = new System.Drawing.Point(16, 83);
            this.panelGarisUser.Name = "panelGarisUser";
            this.panelGarisUser.Size = new System.Drawing.Size(192, 1);
            this.panelGarisUser.TabIndex = 2;

            //
            // panelIndikator
            //
            this.panelIndikator.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.panelIndikator.Location = new System.Drawing.Point(0, 148);
            this.panelIndikator.Name = "panelIndikator";
            this.panelIndikator.Size = new System.Drawing.Size(4, 54);
            this.panelIndikator.TabIndex = 7;

            //
            // btnPencatatan
            //
            this.btnPencatatan.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.btnPencatatan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPencatatan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPencatatan.FlatAppearance.BorderSize = 0;
            this.btnPencatatan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 57, 66);
            this.btnPencatatan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPencatatan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPencatatan.ForeColor = System.Drawing.Color.FromArgb(154, 165, 175);
            this.btnPencatatan.Location = new System.Drawing.Point(0, 148);
            this.btnPencatatan.Name = "btnPencatatan";
            this.btnPencatatan.Padding = new System.Windows.Forms.Padding(22, 0, 10, 0);
            this.btnPencatatan.Size = new System.Drawing.Size(224, 54);
            this.btnPencatatan.TabIndex = 2;
            this.btnPencatatan.Text = "Pencatatan Panen";
            this.btnPencatatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPencatatan.UseVisualStyleBackColor = false;
            this.btnPencatatan.Click += new System.EventHandler(this.btnPencatatan_Click);

            //
            // btnAlokasi
            //
            this.btnAlokasi.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.btnAlokasi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlokasi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAlokasi.FlatAppearance.BorderSize = 0;
            this.btnAlokasi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 57, 66);
            this.btnAlokasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlokasi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAlokasi.ForeColor = System.Drawing.Color.FromArgb(154, 165, 175);
            this.btnAlokasi.Location = new System.Drawing.Point(0, 202);
            this.btnAlokasi.Name = "btnAlokasi";
            this.btnAlokasi.Padding = new System.Windows.Forms.Padding(22, 0, 10, 0);
            this.btnAlokasi.Size = new System.Drawing.Size(224, 54);
            this.btnAlokasi.TabIndex = 3;
            this.btnAlokasi.Text = "Alokasi Food Loss";
            this.btnAlokasi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlokasi.UseVisualStyleBackColor = false;
            this.btnAlokasi.Click += new System.EventHandler(this.btnAlokasi_Click);

            //
            // btnLaporan
            //
            this.btnLaporan.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.btnLaporan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLaporan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLaporan.FlatAppearance.BorderSize = 0;
            this.btnLaporan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 57, 66);
            this.btnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLaporan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLaporan.ForeColor = System.Drawing.Color.FromArgb(154, 165, 175);
            this.btnLaporan.Location = new System.Drawing.Point(0, 256);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Padding = new System.Windows.Forms.Padding(22, 0, 10, 0);
            this.btnLaporan.Size = new System.Drawing.Size(224, 54);
            this.btnLaporan.TabIndex = 4;
            this.btnLaporan.Text = "Laporan Panen";
            this.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click);

            //
            // btnManajemen
            //
            this.btnManajemen.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.btnManajemen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManajemen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManajemen.FlatAppearance.BorderSize = 0;
            this.btnManajemen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(47, 57, 66);
            this.btnManajemen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManajemen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManajemen.ForeColor = System.Drawing.Color.FromArgb(154, 165, 175);
            this.btnManajemen.Location = new System.Drawing.Point(0, 310);
            this.btnManajemen.Name = "btnManajemen";
            this.btnManajemen.Padding = new System.Windows.Forms.Padding(22, 0, 10, 0);
            this.btnManajemen.Size = new System.Drawing.Size(224, 54);
            this.btnManajemen.TabIndex = 5;
            this.btnManajemen.Text = "Manajemen Akun";
            this.btnManajemen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManajemen.UseVisualStyleBackColor = false;
            this.btnManajemen.Click += new System.EventHandler(this.btnManajemen_Click);

            //
            // panelBawah
            //
            this.panelBawah.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.panelBawah.Controls.Add(this.btnKeluar);
            this.panelBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBawah.Location = new System.Drawing.Point(0, 566);
            this.panelBawah.Name = "panelBawah";
            this.panelBawah.Size = new System.Drawing.Size(224, 74);
            this.panelBawah.TabIndex = 6;

            //
            // btnKeluar
            //
            this.btnKeluar.BackColor = System.Drawing.Color.FromArgb(38, 46, 53);
            this.btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKeluar.FlatAppearance.BorderSize = 0;
            this.btnKeluar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(55, 42, 42);
            this.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKeluar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKeluar.ForeColor = System.Drawing.Color.FromArgb(224, 90, 43);
            this.btnKeluar.Location = new System.Drawing.Point(42, 18);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(140, 36);
            this.btnKeluar.TabIndex = 0;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = false;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);

            //
            // panelTopBar
            //
            this.panelTopBar.BackColor = System.Drawing.Color.White;
            this.panelTopBar.Controls.Add(this.lblHalamanAktif);
            this.panelTopBar.Controls.Add(this.lblRingkasRole);
            this.panelTopBar.Controls.Add(this.panelGarisTop);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(224, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.panelTopBar.Size = new System.Drawing.Size(1056, 52);
            this.panelTopBar.TabIndex = 1;
            this.panelTopBar.Visible = false;

            //
            // lblHalamanAktif
            //
            this.lblHalamanAktif.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHalamanAktif.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHalamanAktif.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHalamanAktif.Location = new System.Drawing.Point(24, 0);
            this.lblHalamanAktif.Name = "lblHalamanAktif";
            this.lblHalamanAktif.Size = new System.Drawing.Size(360, 51);
            this.lblHalamanAktif.TabIndex = 0;
            this.lblHalamanAktif.Text = "Pencatatan Hasil Panen";
            this.lblHalamanAktif.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            //
            // lblRingkasRole
            //
            this.lblRingkasRole.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRingkasRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRingkasRole.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRingkasRole.Location = new System.Drawing.Point(560, 0);
            this.lblRingkasRole.Name = "lblRingkasRole";
            this.lblRingkasRole.Size = new System.Drawing.Size(252, 51);
            this.lblRingkasRole.TabIndex = 1;
            this.lblRingkasRole.Text = "FLOSSLOOP Desktop";
            this.lblRingkasRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // panelGarisTop
            //
            this.panelGarisTop.BackColor = System.Drawing.Color.FromArgb(226, 230, 234);
            this.panelGarisTop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelGarisTop.Location = new System.Drawing.Point(24, 51);
            this.panelGarisTop.Name = "panelGarisTop";
            this.panelGarisTop.Size = new System.Drawing.Size(788, 1);
            this.panelGarisTop.TabIndex = 2;

            //
            // PanelUtama
            //
            this.PanelUtama.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.PanelUtama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelUtama.Location = new System.Drawing.Point(224, 52);
            this.PanelUtama.Name = "PanelUtama";
            this.PanelUtama.Size = new System.Drawing.Size(1056, 668);
            this.PanelUtama.TabIndex = 2;

            //
            // FormUtama
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.PanelUtama);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormUtama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FLOSSLOOP";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelUserInfo.ResumeLayout(false);
            this.panelBawah.ResumeLayout(false);
            this.panelTopBar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel panelUserInfo;
        private System.Windows.Forms.Label lblUserNama;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel panelGarisUser;
        private System.Windows.Forms.Panel panelIndikator;
        private System.Windows.Forms.Button btnPencatatan;
        private System.Windows.Forms.Button btnAlokasi;
        private System.Windows.Forms.Button btnLaporan;
        private System.Windows.Forms.Button btnManajemen;
        private System.Windows.Forms.Panel panelBawah;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Panel panelGarisTop;
        private System.Windows.Forms.Label lblHalamanAktif;
        private System.Windows.Forms.Label lblRingkasRole;
        private System.Windows.Forms.Panel PanelUtama;
    }
}
