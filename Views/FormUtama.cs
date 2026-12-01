namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Jendela induk: semua form lain ditampilkan di dalam PanelUtama.
    /// </summary>
    public partial class FormUtama : Form
    {
        public FormUtama()
        {
            InitializeComponent();
            BukaFormDiPanel(new LoginForm(this));
        }

        /// <summary>Ganti isi panel utama tanpa membuka jendela baru.</summary>
        public void BukaFormDiPanel(Form formAnak)
        {
            Control? lama = null;
            if (PanelUtama.Controls.Count > 0)
            {
                lama = PanelUtama.Controls[0];
            }

            formAnak.TopLevel = false;
            formAnak.WindowState = FormWindowState.Normal;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.MinimumSize = Size.Empty;   // ukuran mengikuti panel
            formAnak.Dock = DockStyle.Fill;

            PanelUtama.Controls.Add(formAnak);
            AcceptButton = formAnak.AcceptButton;
            formAnak.Show();

            if (lama != null)
            {
                lama.Dispose();   // bersihkan form sebelumnya
            }
        }
    }
}
