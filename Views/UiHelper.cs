using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FLOSSLOOP.Views
{
    /// <summary>
    /// Helper kecil untuk menerapkan tombol pill (rounded) dan tabel flat minimalist
    /// memakai System.Drawing.Drawing2D bawaan .NET tanpa library pihak ketiga.
    /// </summary>
    public static class UiHelper
    {
        public static void TerapkanPill(Button tombol, Color warnaBorder)
        {
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;

            tombol.Resize += delegate
            {
                PerbaruiRegionPill(tombol);
            };

            tombol.Paint += delegate (object? sender, PaintEventArgs e)
            {
                if (tombol.Width <= 2 || tombol.Height <= 2) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, tombol.Width - 1, tombol.Height - 1);
                using (GraphicsPath path = BuatPathPill(rect))
                {
                    using (Pen pen = new Pen(warnaBorder, 1.5F))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };

            PerbaruiRegionPill(tombol);
        }

        public static void TerapkanRounded(Button tombol, Color warnaBorder, int radius)
        {
            tombol.FlatStyle = FlatStyle.Flat;
            tombol.FlatAppearance.BorderSize = 0;

            tombol.Resize += delegate
            {
                PerbaruiRegionRounded(tombol, radius);
            };

            tombol.Paint += delegate (object? sender, PaintEventArgs e)
            {
                if (tombol.Width <= 2 || tombol.Height <= 2) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, tombol.Width - 1, tombol.Height - 1);
                using (GraphicsPath path = BuatPathRounded(rect, radius))
                {
                    using (Pen pen = new Pen(warnaBorder, 1.5F))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };

            PerbaruiRegionRounded(tombol, radius);
        }

        public static void TerapkanRoundedKiri(Panel panel, int radius)
        {
            panel.Resize += delegate
            {
                PerbaruiRegionRoundedKiri(panel, radius);
            };

            PerbaruiRegionRoundedKiri(panel, radius);
        }

        public static void TerapkanGayaTabelFlat(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 230, 234);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 245, 233);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 94, 32);
        }

        private static void PerbaruiRegionPill(Button tombol)
        {
            if (tombol.Width <= 2 || tombol.Height <= 2) return;

            Region? regionLama = tombol.Region;
            Rectangle rect = new Rectangle(0, 0, tombol.Width, tombol.Height);
            using (GraphicsPath path = BuatPathPill(rect))
            {
                tombol.Region = new Region(path);
            }
            if (regionLama != null)
            {
                regionLama.Dispose();
            }
        }

        private static GraphicsPath BuatPathPill(Rectangle rect)
        {
            int diameter = Math.Min(rect.Height, rect.Width);
            if (diameter < 2) diameter = 2;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 90, 180);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 180);
            path.CloseFigure();
            return path;
        }

        private static void PerbaruiRegionRounded(Button tombol, int radius)
        {
            if (tombol.Width <= 2 || tombol.Height <= 2) return;

            Region? regionLama = tombol.Region;
            Rectangle rect = new Rectangle(0, 0, tombol.Width, tombol.Height);
            using (GraphicsPath path = BuatPathRounded(rect, radius))
            {
                tombol.Region = new Region(path);
            }
            if (regionLama != null)
            {
                regionLama.Dispose();
            }
        }

        private static GraphicsPath BuatPathRounded(Rectangle rect, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (diameter < 2) diameter = 2;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void PerbaruiRegionRoundedKiri(Panel panel, int radius)
        {
            if (panel.Width <= 2 || panel.Height <= 2) return;

            Region? regionLama = panel.Region;
            Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);
            using (GraphicsPath path = BuatPathRoundedKiri(rect, radius))
            {
                panel.Region = new Region(path);
            }
            if (regionLama != null)
            {
                regionLama.Dispose();
            }
        }

        private static GraphicsPath BuatPathRoundedKiri(Rectangle rect, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (diameter < 2) diameter = 2;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddLine(rect.Right, rect.Y, rect.Right, rect.Bottom);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
