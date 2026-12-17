using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    internal static class TableAppearance
    {
        internal static void FitLabels(Control container)
        {
            foreach (Control child in container.Controls)
            {
                if (child is Label label && !label.AutoSize && label.Dock==DockStyle.None &&
                    (label.Anchor & AnchorStyles.Right)==0 && (label.Name.EndsWith("Label") ||
                     label.Name.EndsWith("Value") || label.Name=="eligibility" || label.Name=="overdueTitle"))
                {
                    int preferredWidth=label.Width;
                    void Fit() => label.Width=System.Math.Max(1,System.Math.Min(preferredWidth,container.ClientSize.Width-label.Left-3));
                    container.SizeChanged+=(s,e)=>Fit();
                    Fit();
                }
                if (child.HasChildren && !(child is DataGridView)) FitLabels(child);
            }
        }

        internal static void ApplyToChildren(Control container)
        {
            foreach (Control child in container.Controls)
            {
                if (child is DataGridView table) Apply(table);
                else if (child.HasChildren) ApplyToChildren(child);
            }
        }

        internal static void Apply(DataGridView table, bool dividersOnly = false)
        {
            table.BorderStyle = BorderStyle.None;
            table.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            table.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            table.ScrollBars = ScrollBars.Both;
            table.EnableHeadersVisualStyles = false;
            table.ColumnHeadersDefaultCellStyle.SelectionBackColor = Surface.Sand;
            table.ColumnHeadersDefaultCellStyle.SelectionForeColor = Surface.Ink;
            table.ColumnHeadersDefaultCellStyle.Padding = new Padding(7,8,4,8);
            table.DefaultCellStyle.Padding = new Padding(7,7,4,7);
            table.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            table.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            table.RowTemplate.MinimumHeight = 40;
            table.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            foreach (DataGridViewColumn column in table.Columns)
                if (!(column is DataGridViewImageColumn))
                {
                    column.MinimumWidth = column.HeaderText.StartsWith("Accession") ? 115 : 80;
                    if (column.HeaderText == "Title") column.FillWeight = 155;
                }
            table.CellFormatting += (s,e) =>
            {
                if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
                string header = table.Columns[e.ColumnIndex].HeaderText;
                if (!header.StartsWith("Status") && header != "Availability" && header != "Available") return;
                string value = System.Convert.ToString(e.Value);
                if (value == "Available" || value.EndsWith(" available") || value == "Active" || value == "Paid" || value == "Returned")
                    e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Surface.Green;
                if (value == "Overdue" || value == "Missing" || value == "Damaged" || value == "All on loan" || value == "0")
                    e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Surface.Wine;
            };
            if (!dividersOnly)
            {
                table.GridColor = Color.FromArgb(223, 206, 197);
                table.RowPostPaint += DrawSides;
            }
            table.Paint += RoundHeader;
            table.SizeChanged += (sender, args) => table.Invalidate();
        }

        // Use the displayed column bounds so the right edge stays inside the scrollbar.
        private static int RightEdge(DataGridView table)
        {
            var last = table.Columns.GetLastColumn(DataGridViewElementStates.Visible,
                DataGridViewElementStates.None);
            return last == null ? -1 : table.GetColumnDisplayRectangle(last.Index, true).Right - 1;
        }

        private static void DrawSides(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var table = (DataGridView)sender;
            int right = RightEdge(table);
            if (right <= 0) return;
            int top = e.RowBounds.Top;
            int bottom = e.RowBounds.Bottom - 1;
            using (var pen = new Pen(table.GridColor))
            {
                if (e.RowIndex == table.FirstDisplayedScrollingRowIndex)
                    e.Graphics.DrawLine(pen, 0, top, right, top);
                e.Graphics.DrawLine(pen, 0, top, 0, bottom);
                e.Graphics.DrawLine(pen, right, top, right, bottom);
            }
        }

        private static void RoundHeader(object sender, PaintEventArgs e)
        {
            var table = (DataGridView)sender;
            const int radius = 5;
            if (!table.ColumnHeadersVisible || e.ClipRectangle.Top > radius) return;
            int width = RightEdge(table) + 1;
            if (width < radius * 2) return;
            var state = e.Graphics.Save();
            using (var corners = new GraphicsPath())
            using (var brush = new SolidBrush(table.BackgroundColor))
            {
                corners.AddLine(0, 0, radius, 0);
                corners.AddArc(0, 0, radius * 2, radius * 2, 270, -90);
                corners.CloseFigure();
                corners.AddLine(width, 0, width, radius);
                corners.AddArc(width - radius * 2, 0, radius * 2, radius * 2, 0, -90);
                corners.CloseFigure();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, corners);
            }
            e.Graphics.Restore(state);
        }
    }
}
