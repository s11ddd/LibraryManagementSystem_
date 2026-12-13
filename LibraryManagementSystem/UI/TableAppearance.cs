using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    internal static class TableAppearance
    {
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
            table.ScrollBars = ScrollBars.Vertical;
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
