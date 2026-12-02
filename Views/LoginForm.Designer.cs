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
            this.tblSplit = new System.Windows.Forms.TableLayoutPanel();
            this.panelKiri = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelKanan = new System.Windows.Forms.Panel();
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblSubJudul = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.garisEmail = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.garisPassword = new System.Windows.Forms.Panel();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();

            this.tblSplit.SuspendLayout();
            this.panelKiri.SuspendLayout();
            this.panelKanan.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();

            //
            // tblSplit
            //
            this.tblSplit.ColumnCount = 2;
            this.tblSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSplit.Controls.Add(this.panelKanan, 0, 0);
            this.tblSplit.Controls.Add(this.panelKiri, 1, 0);
            this.tblSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSplit.Location = new System.Drawing.Point(0, 0);
            this.tblSplit.Margin = new System.Windows.Forms.Padding(0);
            this.tblSplit.Name = "tblSplit";
            this.tblSplit.Padding = new System.Windows.Forms.Padding(0);
            this.tblSplit.RowCount = 1;
            this.tblSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSplit.Size = new System.Drawing.Size(1060, 640);
            this.tblSplit.TabIndex = 0;

            //
            // panelKiri
            //
            this.panelKiri.BackColor = System.Drawing.Color.FromArgb(199, 217, 169);
            this.panelKiri.BackgroundImage = (System.Drawing.Image)resources.GetObject("panelKiri.BackgroundImage");
            this.panelKiri.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelKiri.Controls.Add(this.lblWelcome);
            this.panelKiri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKiri.Location = new System.Drawing.Point(530, 0);
            this.panelKiri.Margin = new System.Windows.Forms.Padding(0);
            this.panelKiri.Name = "panelKiri";
            this.panelKiri.Size = new System.Drawing.Size(530, 640);
            this.panelKiri.TabIndex = 1;

            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Regular);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(42, 74, 34);
            this.lblWelcome.Location = new System.Drawing.Point(130, 125);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(270, 38);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "W E L C O M E";

            //
            // panelKanan
            //
            this.panelKanan.BackColor = System.Drawing.Color.White;
            this.panelKanan.Controls.Add(this.panelCard);
            this.panelKanan.Controls.Add(this.lblFooter);
            this.panelKanan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKanan.Location = new System.Drawing.Point(0, 0);
            this.panelKanan.Margin = new System.Windows.Forms.Padding(0);
            this.panelKanan.Name = "panelKanan";
            this.panelKanan.Size = new System.Drawing.Size(530, 640);
            this.panelKanan.TabIndex = 0;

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
            this.panelCard.Controls.Add(this.lblSubJudul);
            this.panelCard.Controls.Add(this.lblJudul);
            this.panelCard.Location = new System.Drawing.Point(85, 110);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(360, 400);
            this.panelCard.TabIndex = 0;

            //
            // lblJudul
            //
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblJudul.Location = new System.Drawing.Point(20, 16);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(320, 44);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Login";
            this.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // lblSubJudul
            //
            this.lblSubJudul.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubJudul.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubJudul.Location = new System.Drawing.Point(20, 62);
            this.lblSubJudul.Name = "lblSubJudul";
            this.lblSubJudul.Size = new System.Drawing.Size(320, 24);
            this.lblSubJudul.TabIndex = 1;
            this.lblSubJudul.Text = "Masuk ke akun FLOSSLOOP Anda";
            this.lblSubJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblEmail.Location = new System.Drawing.Point(20, 112);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 17);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email";

            //
            // txtEmail
            //
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtEmail.Location = new System.Drawing.Point(20, 138);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 24);
            this.txtEmail.TabIndex = 3;

            //
            // garisEmail
            //
            this.garisEmail.BackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.garisEmail.Location = new System.Drawing.Point(20, 166);
            this.garisEmail.Name = "garisEmail";
            this.garisEmail.Size = new System.Drawing.Size(320, 1);
            this.garisEmail.TabIndex = 4;

            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPassword.Location = new System.Drawing.Point(20, 196);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(65, 17);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";

            //
            // txtPassword
            //
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPassword.Location = new System.Drawing.Point(20, 222);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(320, 24);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.UseSystemPasswordChar = true;

            //
            // garisPassword
            //
            this.garisPassword.BackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.garisPassword.Location = new System.Drawing.Point(20, 250);
            this.garisPassword.Name = "garisPassword";
            this.garisPassword.Size = new System.Drawing.Size(320, 1);
            this.garisPassword.TabIndex = 7;

            //
            // btnLogin
            //
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(62, 102, 42);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(20, 296);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(320, 44);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            //
            // lblFooter
            //
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblFooter.Location = new System.Drawing.Point(0, 600);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(530, 40);
            this.lblFooter.TabIndex = 1;
            this.lblFooter.Text = "FLOSSLOOP  •  Food Loss Optimization & Sustainability Loop";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // LoginForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.tblSplit);
            this.DoubleBuffered = true;
            this.Name = "LoginForm";
            this.Text = "FLOSSLOOP - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.Resize += new System.EventHandler(this.LoginForm_Resize);

            this.tblSplit.ResumeLayout(false);
            this.panelKiri.ResumeLayout(false);
            this.panelKiri.PerformLayout();
            this.panelKanan.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblSplit;
        private System.Windows.Forms.Panel panelKiri;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelKanan;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblSubJudul;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel garisEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Panel garisPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblFooter;
    }
}
