using System.Globalization;
using System.Text;
using System.Windows.Forms;
using FLOSSLOOP.Controllers;
using FLOSSLOOP.Models;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Form laporan hasil panen: ringkasan total + tabel rekap per komoditas.
    /// UI ada di FormLaporan.Designer.cs (bisa dibuka di mode [Design]).
    /// </summary>
    public partial class FormLaporan : Form
    {
        private readonly User _user = null!;
        private readonly FormUtama _formUtama = null!;
        private readonly LaporanController _controller = null!;

        private readonly Color _hijau = Color.FromArgb(46, 125, 50);
        private readonly Color _merah = Color.FromArgb(198, 40, 40);
        private readonly Color _kuning = Color.FromArgb(180, 83, 9);
        private List<LaporanPanen> _rekapTerakhir = new List<LaporanPanen>();
        private decimal _maksPanen = 0;

        // Constructor untuk WinForms Designer (mode [Design] butuh tanpa parameter).
        public FormLaporan()
        {
            InitializeComponent();
        }

        public FormLaporan(User user, FormUtama formUtama)
        {
            InitializeComponent();
            _user = user;
            _formUtama = formUtama;
            _controller = new LaporanController();

            btnResetFilter.BackColor = Color.White;
            btnResetFilter.ForeColor = Color.FromArgb(51, 65, 85);
            UiHelper.TerapkanPill(btnTerapkan, Color.FromArgb(46, 125, 50));
            UiHelper.TerapkanPill(btnResetFilter, Color.FromArgb(148, 163, 184));
            UiHelper.TerapkanPill(btnExportCsv, Color.FromArgb(30, 64, 175));
            UiHelper.TerapkanGayaTabelFlat(dgvRekap);
            dgvRekap.CellPainting += dgvRekap_CellPainting;

            this.Load += FormLaporan_Load;
        }

        private void Kembali()
        {
            _formUtama.BukaPencatatan();
        }

        private void FormLaporan_Load(object? sender, EventArgs e)
        {
            AturTanggalAwal();

            try
            {
                cmbFilterKomoditas.Items.Clear();
                cmbFilterKomoditas.Items.Add("Semua");
                foreach (string komoditas in _controller.GetKomoditas(_user))
                    cmbFilterKomoditas.Items.Add(komoditas);
                cmbFilterKomoditas.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat daftar komoditas: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MuatData();
        }

        private void btnTerapkan_Click(object? sender, EventArgs e)
        {
            MuatData();
        }

        /// <summary>Rentang bawaan: 1 Januari tahun ini sampai hari ini.</summary>
        private void AturTanggalAwal()
        {
            dtpDari.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpSampai.Value = DateTime.Today;
        }

        private void btnResetFilter_Click(object? sender, EventArgs e)
        {
            AturTanggalAwal();
            cmbFilterKomoditas.SelectedIndex = 0;
            MuatData();
        }

        // =====================================================
        //  LOGIKA
        // =====================================================
        private void MuatData()
        {
            try
            {
                bool semua = cmbFilterKomoditas.SelectedIndex <= 0;
                string komoditas = "";
                if (!semua)
                {
                    komoditas = cmbFilterKomoditas.Text;
                }

                List<LaporanPanen> rekap = _controller.GetRekap(
                    _user,
                    dtpDari.Value.Date,
                    dtpSampai.Value.Date,
                    semua,
                    komoditas);

                _rekapTerakhir = rekap;
                dgvRekap.Rows.Clear();

                decimal totalPanen = 0;
                decimal totalLoss = 0;
                decimal totalKompos = 0;
                decimal totalPakan = 0;
                decimal totalRugiRp = 0;
                decimal totalSelamatRp = 0;
                int no = 1;

                // Skala grafik batang: nilai tertinggi dipakai sebagai 100%
                decimal maks = 0;
                foreach (LaporanPanen r in rekap)
                    if (r.TotalPanen > maks) maks = r.TotalPanen;
                _maksPanen = maks;

                foreach (LaporanPanen r in rekap)
                {
                    totalPanen += r.TotalPanen;
                    totalLoss += r.TotalFoodLoss;
                    totalKompos += r.TotalKompos;
                    totalPakan += r.TotalPakan;
                    totalRugiRp += r.TotalRugiRp;
                    totalSelamatRp += r.TotalNilaiSelamatRp;

                    int idx = dgvRekap.Rows.Add(
                        no++,
                        r.Komoditas,
                        Fmt(r.TotalPanen),
                        Fmt(r.TotalDistribusi),
                        Fmt(r.TotalFoodLoss),
                        Fmt(r.TotalKompos),
                        Fmt(r.TotalPakan),
                        Fmt(r.TotalSisaFoodLoss),
                        r.PersenSusut.ToString("F1", CultureInfo.InvariantCulture),
                        r.PenyebabDominan,
                        FmtRp(r.TotalRugiRp),
                        FmtRp(r.TotalNilaiSelamatRp),
                        r.JumlahTransaksi,
                        "");

                    DataGridViewRow row = dgvRekap.Rows[idx];
                    row.Tag = r;

                    DataGridViewCell selSusut = row.Cells[kolPersenSusut.Index];
                    if (r.PersenSusut >= 15m)
                    {
                        selSusut.Style.ForeColor = _merah;
                        selSusut.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                    else if (r.PersenSusut >= 10m)
                    {
                        selSusut.Style.ForeColor = _kuning;
                        selSusut.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                    else
                    {
                        selSusut.Style.ForeColor = _hijau;
                    }

                    if (r.TotalSisaFoodLoss > 0)
                    {
                        row.Cells[kolSisa.Index].Style.ForeColor = _kuning;
                        row.Cells[kolSisa.Index].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    }
                }

                lblTotalPanen.Text = Fmt(totalPanen);
                lblTotalDistribusi.Text = Fmt(totalPanen - totalLoss);
                lblTotalFoodLoss.Text = Fmt(totalLoss);
                lblTotalFoodLoss.ForeColor = totalLoss > 0 ? _merah : _hijau;

                decimal persenSusut = totalPanen > 0 ? totalLoss / totalPanen * 100m : 0m;
                lblPersenSusut.Text = persenSusut.ToString("F1", CultureInfo.InvariantCulture);
                lblPersenSusut.ForeColor = persenSusut >= 15m ? _merah : (persenSusut >= 10m ? _kuning : _hijau);

                decimal totalSelamat = totalKompos + totalPakan;
                decimal persenSelamat = totalLoss > 0 ? Math.Round(totalSelamat / totalLoss * 100m, 1) : 0m;
                lblPersenSelamat.Text = persenSelamat.ToString("F1", CultureInfo.InvariantCulture);
                lblPersenSelamat.ForeColor = totalLoss == 0 || persenSelamat >= 70m ? _hijau : (persenSelamat > 0m ? _kuning : _merah);

                PerbaruiInsight(rekap, totalLoss, totalKompos, totalPakan, totalRugiRp, totalSelamatRp);

                dgvRekap.ClearSelection();

                if (rekap.Count == 0)
                {
                    MessageBox.Show("Belum ada data hasil panen untuk direkap.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Akses ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(Kembali);   // setelah Load selesai, baru ganti isi panel
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat laporan dari database: {ex.Message}", "Error Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerbaruiInsight(List<LaporanPanen> rekap, decimal totalLoss, decimal totalKompos, decimal totalPakan,
            decimal totalRugiRp, decimal totalSelamatRp)
        {
            if (rekap.Count == 0)
            {
                panelInsight.BackColor = Color.FromArgb(241, 245, 249);
                lblInsight.ForeColor = Color.FromArgb(71, 85, 105);
                lblInsight.Text = "Tidak ada data panen pada rentang tanggal dan filter komoditas yang dipilih.";
                return;
            }

            LaporanPanen? susutTertinggi = null;
            var lossPerLokasi = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            var hitungPenyebab = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (LaporanPanen r in rekap)
            {
                if (susutTertinggi == null || r.PersenSusut > susutTertinggi.PersenSusut)
                    susutTertinggi = r;

                foreach (HasilPanen h in r.Data)
                {
                    string lok = string.IsNullOrWhiteSpace(h.Lokasi) ? "Tanpa Blok" : h.Lokasi.Trim();
                    lossPerLokasi[lok] = lossPerLokasi.GetValueOrDefault(lok) + h.FoodLossKg;

                    if (h.FoodLossKg > 0 && !string.IsNullOrWhiteSpace(h.PenyebabLoss))
                    {
                        string p = h.PenyebabLoss.Trim();
                        hitungPenyebab[p] = hitungPenyebab.GetValueOrDefault(p) + 1;
                    }
                }
            }

            string blokTerbesar = "-";
            decimal nilaiBlokTerbesar = 0;
            foreach (KeyValuePair<string, decimal> kv in lossPerLokasi)
            {
                if (kv.Value > nilaiBlokTerbesar)
                {
                    nilaiBlokTerbesar = kv.Value;
                    blokTerbesar = kv.Key;
                }
            }

            string penyebabUtama = "-";
            int maksPenyebab = 0;
            foreach (KeyValuePair<string, int> kv in hitungPenyebab)
            {
                if (kv.Value > maksPenyebab)
                {
                    maksPenyebab = kv.Value;
                    penyebabUtama = kv.Key;
                }
            }

            decimal totalSelamat = totalKompos + totalPakan;
            decimal sisaLoss = Math.Max(0, totalLoss - totalSelamat);
            decimal persenSelamat = totalLoss > 0 ? Math.Round(totalSelamat / totalLoss * 100m, 1) : 100m;

            if (totalLoss <= 0)
            {
                panelInsight.BackColor = Color.FromArgb(240, 253, 244);
                lblInsight.ForeColor = _hijau;
                lblInsight.Text = "Evaluasi: Tidak ada food loss tercatat pada periode ini — seluruh hasil panen tersalurkan.";
                return;
            }

            bool adaPeringatan = (susutTertinggi != null && susutTertinggi.PersenSusut >= 10m) || sisaLoss > 0;
            panelInsight.BackColor = adaPeringatan ? Color.FromArgb(255, 251, 235) : Color.FromArgb(240, 253, 244);
            lblInsight.ForeColor = adaPeringatan ? _kuning : _hijau;

            string infoKomoditas = susutTertinggi != null
                ? $"Susut tertinggi: {susutTertinggi.Komoditas} ({susutTertinggi.PersenSusut:F1}%)"
                : "Susut tertinggi: -";
            string infoBlok = $"Blok: {blokTerbesar} ({Fmt(nilaiBlokTerbesar)} kg)";
            string infoPenyebab = maksPenyebab > 0 ? $"Penyebab utama: {penyebabUtama}" : "Penyebab: -";
            string infoRupiah = $"Est. Rugi: {FmtRp(totalRugiRp)} vs Selamat: {FmtRp(totalSelamatRp)} ({persenSelamat:F1}%)";

            lblInsight.Text = $"Sorotan: {infoKomoditas}  •  {infoBlok}  •  {infoPenyebab}\r\n{infoRupiah}";
        }

        private void dgvRekap_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != kolBaris.Index) return;

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);

            if (dgvRekap.Rows[e.RowIndex].Tag is LaporanPanen r && _maksPanen > 0 && e.Graphics != null)
            {
                int padX = 8;
                int barH = 14;
                int availW = Math.Max(10, e.CellBounds.Width - padX * 2);
                int barY = e.CellBounds.Y + (e.CellBounds.Height - barH) / 2;

                using (SolidBrush bgTrack = new SolidBrush(Color.FromArgb(226, 232, 240)))
                {
                    e.Graphics.FillRectangle(bgTrack, e.CellBounds.X + padX, barY, availW, barH);
                }

                int totalW = (int)Math.Round(r.TotalPanen / _maksPanen * availW);
                if (totalW > 0)
                {
                    int lossW = r.TotalPanen > 0
                        ? (int)Math.Round(r.TotalFoodLoss / r.TotalPanen * totalW)
                        : 0;
                    int distW = Math.Max(0, totalW - lossW);

                    if (distW > 0)
                    {
                        using (SolidBrush bDist = new SolidBrush(Color.FromArgb(46, 125, 50)))
                            e.Graphics.FillRectangle(bDist, e.CellBounds.X + padX, barY, distW, barH);
                    }
                    if (lossW > 0)
                    {
                        using (SolidBrush bLoss = new SolidBrush(Color.FromArgb(220, 38, 38)))
                            e.Graphics.FillRectangle(bLoss, e.CellBounds.X + padX + distW, barY, lossW, barH);
                    }
                }
            }

            e.Handled = true;
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            if (_rekapTerakhir.Count == 0)
            {
                MessageBox.Show("Tidak ada data laporan untuk diekspor.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Simpan Laporan Hasil Panen",
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"Laporan_FoodLoss_{dtpDari.Value:yyyyMMdd}_{dtpSampai.Value:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine($"\"Laporan Hasil Panen & Food Loss FLOSSLOOP\"");
                sb.AppendLine($"\"Periode\",\"{dtpDari.Value:dd/MM/yyyy} - {dtpSampai.Value:dd/MM/yyyy}\"");
                sb.AppendLine($"\"Filter Komoditas\",\"{cmbFilterKomoditas.Text}\"");
                sb.AppendLine($"\"Ringkasan\",\"{lblInsight.Text.Replace("\r\n", " | ").Replace("\"", "\"\"")}\"");
                sb.AppendLine();
                sb.AppendLine("No,Komoditas,Total Panen (kg),Distribusi (kg),Food Loss (kg),Kompos (kg),Pakan (kg),Sisa Loss (kg),Susut (%),Penyebab Dominan,Est. Rugi (Rp),Nilai Selamat (Rp),Terselamatkan (%),Transaksi");

                int no = 1;
                foreach (LaporanPanen r in _rekapTerakhir)
                {
                    sb.AppendLine(string.Join(",",
                        no++,
                        $"\"{r.Komoditas.Replace("\"", "\"\"")}\"",
                        Fmt(r.TotalPanen),
                        Fmt(r.TotalDistribusi),
                        Fmt(r.TotalFoodLoss),
                        Fmt(r.TotalKompos),
                        Fmt(r.TotalPakan),
                        Fmt(r.TotalSisaFoodLoss),
                        r.PersenSusut.ToString("F1", CultureInfo.InvariantCulture),
                        $"\"{r.PenyebabDominan.Replace("\"", "\"\"")}\"",
                        r.TotalRugiRp.ToString("F0", CultureInfo.InvariantCulture),
                        r.TotalNilaiSelamatRp.ToString("F0", CultureInfo.InvariantCulture),
                        r.PersenTerselamatkan.ToString("F1", CultureInfo.InvariantCulture),
                        r.JumlahTransaksi));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Laporan berhasil diekspor ke CSV.", "Berhasil",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal mengekspor laporan: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Fmt(decimal nilai)
        {
            return nilai.ToString("F1", CultureInfo.InvariantCulture);
        }

        private static string FmtRp(decimal nilai)
        {
            return "Rp " + nilai.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
        }
    }
}
