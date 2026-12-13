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
            loans.CellClick += SelectLoan;
            next.Click += delegate { ResetReturn(); };
            payment.Click += delegate { PaymentRequested?.Invoke(this, EventArgs.Empty); };
        }

        internal event Action<string, bool> LayoutRequested;

        public event EventHandler PaymentRequested;
        public string ReturnDate { get; set; }
        internal FineCharge ReturnCharge { get; private set; }
        public decimal? AssessedFine { get; set; }

        internal void SetMember(MemberPanels.MemberDetails member)
        {
            memberId.Text = member.DisplayName;
            loans.DataSource = member.OverdueLoans;
            loans.ClearSelection();
        }

        internal void ResetReturn()
        {
            receiptPanel.Hide();
            identifiers.Visible = returnHeading.Visible = loans.Visible = true;
            accession.Clear();
            memberId.Clear();
            loans.DataSource = null;
            LayoutRequested?.Invoke("Circulation", true);
        }

        private void SelectLoan(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var row = loans.Rows[e.RowIndex];
            string copy = Convert.ToString(row.Cells["Accession"].Value);
            using (var dialog = new Dialogs.ConfirmReturn())
            {
                dialog.SetLoan(memberId.Text, Convert.ToString(row.Cells["Title"].Value), copy,
                    Convert.ToString(row.Cells["DueDate"].Value), ReturnDate, AssessedFine);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            result.Text = "Return recorded · " + copy + " is available";
            receipt.Rows.Clear();
            receipt.Rows.Add(memberId.Text, ReturnDate, AssessedFine?.ToString("0.00"));
            receipt.ClearSelection();
            ReturnCharge = AssessedFine > 0 ? new FineCharge {
                MemberId = memberId.Text, Description = "Return · " + copy,
                Assessed = ReturnDate, Balance = AssessedFine.Value
            } : null;
            payment.Visible = AssessedFine > 0;
            next.Margin = new Padding(payment.Visible ? 10 : 0, 0, 0, 0);
            identifiers.Visible = returnHeading.Visible = loans.Visible = false;
            receiptPanel.BringToFront();
            receiptPanel.Show();
            LayoutRequested?.Invoke("Return receipt", false);
        }

    }
}

