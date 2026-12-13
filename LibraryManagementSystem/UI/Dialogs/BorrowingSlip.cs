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
            TableAppearance.Apply(receipt);
            RoundedCorners.Apply(memberBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(accessionBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(done, 6);
            RoundedCorners.Apply(close, 6);
            CancelButton = close;
            AcceptButton = done;
            CirculationDialogShape.Apply(this);
        }

        public void SetSlip(string borrower, string copy, string book, string checkoutDate, string dueDate)
        {
            member.Text = borrower;
            accession.Text = copy;
            receipt.Rows.Clear();
            receipt.Rows.Add(book, checkoutDate, dueDate);
            receipt.ClearSelection();
        }

    }
}

