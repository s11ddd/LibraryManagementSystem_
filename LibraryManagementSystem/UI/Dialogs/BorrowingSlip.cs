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
            var print = new Button { Text="Print", Left=115, Top=done.Top, Width=90, Height=done.Height,
                BackColor=done.BackColor, ForeColor=done.ForeColor, Font=done.Font, FlatStyle=FlatStyle.Flat };
            print.FlatAppearance.BorderSize=0;
            Controls.Add(print);
            RoundedCorners.Apply(print,6);
            print.Click += delegate { PrintOutput.Preview(this,"Borrowing slip · "+member.Text+" · "+accession.Text,receipt); };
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

