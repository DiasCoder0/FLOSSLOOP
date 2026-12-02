namespace FLOSSLOOP.Views
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.panelKiri = new System.Windows.Forms.Panel();
            this.panelKanan = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.garisEmail = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.garisPassword = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();

            this.panelKanan.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            //
            // panelKiri (background penuh di belakang)
            //
            this.panelKiri.BackColor = System.Drawing.Color.FromArgb(148, 173, 146);
            this.panelKiri.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelKiri.BackgroundImage");
            this.panelKiri.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelKiri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKiri.Location = new System.Drawing.Point(0, 0);
            this.panelKiri.Margin = new System.Windows.Forms.Padding(0);
            this.panelKiri.Name = "panelKiri";
            this.panelKiri.Size = new System.Drawing.Size(1280, 720);
            this.panelKiri.TabIndex = 1;

            //
            // panelKanan (panel login putih 50% kanan dengan sudut kiri membulat di layer depan)
            //
            this.panelKanan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelKanan.BackColor = System.Drawing.Color.White;
            this.panelKanan.Controls.Add(this.lblBrand);
            this.panelKanan.Controls.Add(this.panelCard);
            this.panelKanan.Location = new System.Drawing.Point(640, 0);
            this.panelKanan.Margin = new System.Windows.Forms.Padding(0);
            this.panelKanan.Name = "panelKanan";
            this.panelKanan.Size = new System.Drawing.Size(640, 720);
            this.panelKanan.TabIndex = 0;

            //
            // lblBrand
            //
            this.lblBrand.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(78, 102, 62);
            this.lblBrand.Location = new System.Drawing.Point(510, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(102, 28);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "FlossLoop";

            //
            // panelCard
            //
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Controls.Add(this.btnLogin);
            this.panelCard.Controls.Add(this.garisPassword);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.garisEmail);
            this.panelCard.Controls.Add(this.txtEmail);
            this.panelCard.Controls.Add(this.lblEmail);
            this.panelCard.Controls.Add(this.lblJudul);
            this.panelCard.Location = new System.Drawing.Point(140, 190);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(360, 340);
            this.panelCard.TabIndex = 0;

            //
            // lblJudul
            //
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.Black;
            this.lblJudul.Location = new System.Drawing.Point(20, 10);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(320, 48);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Login";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmail.Location = new System.Drawing.Point(20, 84);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(48, 19);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email";

            //
            // txtEmail
            //
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtEmail.Location = new System.Drawing.Point(20, 112);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 24);
            this.txtEmail.TabIndex = 2;

            //
            // garisEmail
            //
            this.garisEmail.BackColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.garisEmail.Location = new System.Drawing.Point(20, 140);
            this.garisEmail.Name = "garisEmail";
            this.garisEmail.Size = new System.Drawing.Size(320, 1);
            this.garisEmail.TabIndex = 3;

            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPassword.Location = new System.Drawing.Point(20, 168);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(76, 19);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";

            //
            // txtPassword
            //
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPassword.Location = new System.Drawing.Point(20, 196);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(320, 24);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;

            //
            // garisPassword
            //
            this.garisPassword.BackColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.garisPassword.Location = new System.Drawing.Point(20, 224);
            this.garisPassword.Name = "garisPassword";
            this.garisPassword.Size = new System.Drawing.Size(320, 1);
            this.garisPassword.TabIndex = 6;

            //
            // btnLogin
            //
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(78, 102, 62);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(90, 272);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(180, 42);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            //
            // LoginForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelKanan);
            this.Controls.Add(this.panelKiri);
            this.DoubleBuffered = true;
            this.Name = "LoginForm";
            this.Text = "FLOSSLOOP - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Resize += new System.EventHandler(this.LoginForm_Resize);

            this.panelKanan.ResumeLayout(false);
            this.panelKanan.PerformLayout();
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelKiri;
        private System.Windows.Forms.Panel panelKanan;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel garisEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel garisPassword;
        private System.Windows.Forms.Button btnLogin;
    }
}
