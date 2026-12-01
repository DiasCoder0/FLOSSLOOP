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
            PanelUtama = new Panel();
            SuspendLayout();
            // 
            // PanelUtama
            // 
            PanelUtama.Dock = DockStyle.Fill;
            PanelUtama.Location = new Point(0, 0);
            PanelUtama.Name = "PanelUtama";
            PanelUtama.Size = new Size(1060, 640);
            PanelUtama.TabIndex = 0;
            // 
            // FormUtama
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 640);
            Controls.Add(PanelUtama);
            MinimumSize = new Size(900, 560);
            Name = "FormUtama";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FLOSSLOOP";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelUtama;
    }
}
