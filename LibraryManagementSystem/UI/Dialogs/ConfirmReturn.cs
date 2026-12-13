using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ConfirmReturn : Form
    {
        public ConfirmReturn()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(details, 8);
            RoundedCorners.Apply(back, 6);
            RoundedCorners.Apply(confirm, 6);
            RoundedCorners.Apply(close, 6);
            CancelButton = back;
            AcceptButton = confirm;
            CirculationDialogShape.Apply(this);
        }

        public void SetLoan(string borrower, string book, string copy, string dueDate, string returnDate, decimal? amount)
        {
            member.Text = borrower;
            title.Text = book;
            accession.Text = copy;
            due.Text = dueDate;
            returned.Text = returnDate;
            fine.Text = amount?.ToString("0.00");
        }

        public void SetLoan(string book, string copy)
        {
            SetLoan("", book, copy, "", "", null);
        }

    }
}

