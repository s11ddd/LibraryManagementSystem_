using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    internal static class PrintOutput
    {
        internal static void Preview(Control owner, string caption, DataGridView grid)
        {
            using (var document = new PrintDocument { DocumentName = caption })
            using (var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 720 })
            using (var heading = new Font("Geist", 14, FontStyle.Bold))
            using (var body = new Font("Geist", 10))
            {
                if (!document.PrinterSettings.IsValid)
                {
                    MessageBox.Show(owner, "Set up a printer or Microsoft Print to PDF to preview.");
                    return;
                }
                int next = 0;
                document.BeginPrint += delegate { next = 0; };
                document.PrintPage += (sender, e) =>
                {
                    var bounds = e.MarginBounds;
                    var graphics = e.Graphics;
                    int width = bounds.Width / grid.Columns.Count;
                    int y = bounds.Top;
                    int height = (int)Math.Ceiling(graphics.MeasureString(caption, heading, bounds.Width).Height);
                    graphics.DrawString(caption, heading, Brushes.Black, new Rectangle(bounds.Left, y, bounds.Width, height));
                    y += height + 20;
                    for (int i = 0; i < grid.Columns.Count; i++)
                        graphics.DrawString(grid.Columns[i].HeaderText, body, Brushes.Maroon, bounds.Left + i * width, y);
                    y += 30;
                    int first = next;
                    while (next < grid.Rows.Count)
                    {
                        var values = grid.Rows[next].Cells.Cast<DataGridViewCell>()
                            .Select(c => Convert.ToString(c.FormattedValue)).ToArray();
                        int rowHeight = 8 + (int)Math.Ceiling(values.Max(v => graphics.MeasureString(v, body, width - 6).Height));
                        if (next > first && y + rowHeight > bounds.Bottom) break;
                        for (int i = 0; i < values.Length; i++)
                            graphics.DrawString(values[i], body, Brushes.Black, new Rectangle(bounds.Left + i * width, y, width - 6, rowHeight));
                        y += rowHeight;
                        next++;
                    }
                    e.HasMorePages = next < grid.Rows.Count;
                };
                DialogBackdrop.Show(owner, preview.ShowDialog);
            }
        }

        private static string Quote(string value)
        {
            var trimmed = value.TrimStart();
            if (trimmed.Length > 0 && "=+-@".Contains(trimmed[0])) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        internal static void Export(Control owner, string caption, DataGridView grid)
        {
            using (var picker = new SaveFileDialog { FileName = caption + ".csv", Filter = "CSV|*.csv" })
            {
                if (DialogBackdrop.Show(owner, picker.ShowDialog) != DialogResult.OK) return;
                using (var file = new StreamWriter(picker.FileName, false, new UTF8Encoding(true)))
                    WriteCsv(file,grid);
            }
        }

        internal static void WriteCsv(TextWriter file, DataGridView grid)
        {
            var columns=grid.Columns.Cast<DataGridViewColumn>().Where(c=>!(c is DataGridViewImageColumn)).ToArray();
            file.WriteLine(string.Join(",",columns.Select(c=>Quote(c.HeaderText))));
            foreach(DataGridViewRow row in grid.Rows)
                if(!row.IsNewRow)
                    file.WriteLine(string.Join(",",columns.Select(c=>Quote(Convert.ToString(row.Cells[c.Index].FormattedValue)))));
        }
    }
}
