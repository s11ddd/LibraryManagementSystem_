using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class BorrowingSlip : Form
    {
        public BorrowingSlip()
        {
            DoubleBuffered = true;
            InitializeComponent();
            var copyColumn = new DataGridViewTextBoxColumn {
                Name = "Accession", HeaderText = "Accession", FillWeight = 78,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            receipt.Columns.Insert(1, copyColumn);
            TableAppearance.Apply(receipt, true);
            copyColumn.MinimumWidth = 132;
            accessionLabel.Text = "Books checked out";
            receipt.Top = 144;
            receipt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            receipt.ColumnHeadersHeight = 46;
            receipt.TabStop = false;
            receipt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            // DrawString also wraps a single word wider than the title column.
            receipt.CellPainting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != receiptTitle.Index) return;
                e.PaintBackground(e.CellBounds, false);
                var bounds = e.CellBounds;
                bounds.Inflate(-10, -6);
                using (var format = new StringFormat { LineAlignment = StringAlignment.Center })
                using (var brush = new SolidBrush(Surface.Ink))
                {
                    e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    e.Graphics.DrawString(Convert.ToString(e.Value), e.CellStyle.Font, brush, bounds, format);
                }
                e.Handled = true;
            };
            receipt.DefaultCellStyle.Font = Surface.Face(14);
            receipt.ColumnHeadersDefaultCellStyle.Font = Surface.Face(13, true);
            receipt.DefaultCellStyle.SelectionBackColor = Surface.Cream;
            receipt.DefaultCellStyle.Padding = new Padding(8, 12, 6, 12);
            receipt.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            receiptCheckoutDate.MinimumWidth = receiptDueDate.MinimumWidth = 145;
            receiptCheckoutDate.FillWeight = receiptDueDate.FillWeight = 75;
            receiptDueDate.DefaultCellStyle.Font = Surface.Face(14, true);
            receiptDueDate.DefaultCellStyle.ForeColor = Surface.Wine;
            receiptDueDate.DefaultCellStyle.SelectionForeColor = Surface.Wine;

            done.BackColor = Surface.Sand;
            done.ForeColor = Surface.Wine;
            done.Font = Surface.Face(13, true);
            done.Cursor = close.Cursor = Cursors.Hand;
            RoundedCorners.Apply(done, 7);
            var print = Surface.Btn("Print", () =>
                PrintOutput.Preview(this, "Borrowing slip · School ID "+member.Text+" · "+accession.Text+(receipt.RowCount==1?" book":" books"), receipt), true);
            print.Name = "printSlip";
            print.AutoSize = false;
            print.Size = new Size(96, 40);
            Controls.Add(print);
            Load += delegate
            {
                var area = Screen.FromControl(Owner ?? this).WorkingArea;
                Width = Math.Min(820, area.Width - 32);
                close.Left = Width - 54;
                accessionLabel.Left = accession.Left = Width / 2 + 8;
                receipt.ClearSelection();
                using (var graphics = receipt.CreateGraphics())
                {
                    foreach (DataGridViewRow row in receipt.Rows)
                    {
                        var title = Convert.ToString(row.Cells[receiptTitle.Index].Value);
                        var size = graphics.MeasureString(title, receipt.DefaultCellStyle.Font, receiptTitle.Width - 20);
                        row.Height = Math.Max(72, (int)Math.Ceiling(size.Height) + 32);
                    }
                }
                int content = receipt.ColumnHeadersHeight + receipt.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + 2;
                int available = area.Height - receipt.Top - 150;
                int viewport = Math.Max(100, available);
                if (content > viewport)
                {
                    // End the initial viewport at a complete row when possible.
                    int fit = receipt.ColumnHeadersHeight + 2;
                    foreach (DataGridViewRow row in receipt.Rows)
                    {
                        if (fit + row.Height > viewport) break;
                        fit += row.Height;
                    }
                    if (fit > receipt.ColumnHeadersHeight + 2) viewport = fit;
                }
                receipt.Height = Math.Min(content, viewport);
                print.Location = new Point(receipt.Right - print.Width, receipt.Bottom + 30);
                done.Location = new Point(print.Left - 10 - done.Width, print.Top);
                Height = print.Bottom + 30;
                if (Owner != null && area.IntersectsWith(Owner.Bounds))
                {
                    var center = Owner.Bounds;
                    Left = Math.Max(area.Left, Math.Min(area.Right - Width, center.Left + (center.Width - Width) / 2));
                    Top = Math.Max(area.Top, Math.Min(area.Bottom - Height, center.Top + (center.Height - Height) / 2));
                }
                CirculationDialogShape.Apply(this);
            };
            CancelButton = close;
            AcceptButton = done;
            CirculationDialogShape.Apply(this);
        }

        internal void SetLoans(Models.Loan[] loans)
        {
            member.Text = loans[0].Card;
            accession.Text = loans.Length.ToString();
            receipt.Rows.Clear();
            foreach (var loan in loans)
                receipt.Rows.Add(loan.Title, loan.Accession, loan.Today.ToString("dd MMM yyyy"), loan.Due.ToString("dd MMM yyyy"));
        }

        private static string DisplayDate(string value) =>
            DateTime.TryParseExact(value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var date) ? date.ToString("dd MMM yyyy") : value;

        public void SetSlip(string borrower, string copy, string book, string checkoutDate, string dueDate)
        {
            member.Text = borrower;
            accession.Text = "1";
            receipt.Rows.Clear();
            receipt.Rows.Add(book, copy, DisplayDate(checkoutDate), DisplayDate(dueDate));
            receipt.ClearSelection();
        }

    }
}

