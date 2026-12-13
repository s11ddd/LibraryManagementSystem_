using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CirculationPanels
{
    public partial class ReturnView : UserControl
    {
        public ReturnView()
        {
            InitializeComponent();
            RoundedCorners.Apply(accessionBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(memberIdBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(resultBar, 6);
            RoundedCorners.Apply(payment, 6);
            RoundedCorners.Apply(next, 6);
            receiptPanel.Hide();
            memberId.TextChanged += delegate { RefreshLoans(); };
            accession.TextChanged += delegate { RefreshLoans(); };
            loans.CellClick += SelectLoan;
            next.Click += delegate { ResetReturn(); };
            payment.Click += delegate { PaymentRequested?.Invoke(this, EventArgs.Empty); };
        }

        internal event Action<string, bool> LayoutRequested;

        public event EventHandler PaymentRequested;
        public string ReturnDate { get; set; }
        internal FineCharge ReturnCharge { get; private set; }
        public decimal? AssessedFine { get; set; }

        internal void SetMember(MemberDetails member)
        {
            memberId.Text = member.MemberId;
            loans.ClearSelection();
        }

        internal void ResetReturn()
        {
            receiptPanel.Hide();
            identifiers.Visible = returnHeading.Visible = loans.Visible = true;
            accession.Clear();
            memberId.Clear();
            loans.Rows.Clear();
            LayoutRequested?.Invoke("Circulation", true);
        }

        private readonly Services.ICirculationService service = Services.App.Circulation;

        private void RefreshLoans()
        {
            loans.Rows.Clear();
            if (string.IsNullOrWhiteSpace(memberId.Text) && string.IsNullOrWhiteSpace(accession.Text)) return;
            foreach (var loan in service.OpenLoans(memberId.Text.Trim(),accession.Text.Trim()))
                loans.Rows[loans.Rows.Add(loan.Title,loan.Accession,loan.Due.ToString("yyyy-MM-dd"))].Tag = loan;
            loans.ClearSelection();
        }

        private void SelectLoan(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var row = loans.Rows[e.RowIndex];
            var selected = (Loan)row.Tag;
            ReturnDate = selected.Today.ToString("yyyy-MM-dd");
            AssessedFine = selected.Fine;
            string copy = Convert.ToString(row.Cells["Accession"].Value);
            using (var dialog = new Dialogs.ConfirmReturn())
            {
                dialog.SetLoan(selected.Card, Convert.ToString(row.Cells["Title"].Value), copy,
                    Convert.ToString(row.Cells["DueDate"].Value), ReturnDate, AssessedFine);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            ReturnCharge = service.Return(selected);
            result.Text = "Return recorded · " + copy + " is available";
            receipt.Rows.Clear();
            receipt.Rows.Add(selected.Card, ReturnDate, AssessedFine?.ToString("0.00"));
            receipt.ClearSelection();
            payment.Visible = AssessedFine > 0;
            next.Margin = new Padding(payment.Visible ? 10 : 0, 0, 0, 0);
            identifiers.Visible = returnHeading.Visible = loans.Visible = false;
            receiptPanel.BringToFront();
            receiptPanel.Show();
            LayoutRequested?.Invoke("Return receipt", false);
        }

    }
}

