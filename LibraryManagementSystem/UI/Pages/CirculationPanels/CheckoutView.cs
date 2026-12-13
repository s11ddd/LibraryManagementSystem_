using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CirculationPanels
{
    public partial class CheckoutView : UserControl
    {
        public CheckoutView()
        {
            InitializeComponent();
            RoundedCorners.Apply(memberIdBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(accessionBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(eligibilityBar, 6);
            RoundedCorners.Apply(checkoutDateBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(dueDateBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(confirmCheckout, 6);
            RoundedCorners.Apply(clear, 6);
            RoundedCorners.Apply(scanAnother, 6);
            RoundedCorners.Apply(receiptStatusBar, 6);
            RoundedCorners.Apply(print, 6);
            RoundedCorners.Apply(next, 6);
            receiptPanel.Hide();
            blockedLoans.Hide();
            scanAnother.Hide();
            clear.Click += delegate {
                if (!HasChanges || Dialogs.ConfirmationDialog.Ask(this, "Clear checkout",
                    "Discard the current checkout details?", "Clear checkout")) ResetCheckout();
            };
            scanAnother.Click += delegate { ResetCheckout(); };
            next.Click += delegate { ResetCheckout(); };
            checkoutDate.ReadOnly = dueDate.ReadOnly = true;
            memberId.TextChanged += delegate { ClearPreview(); };
            accession.TextChanged += delegate { ClearPreview(); };
            accession.Leave += delegate {
                if (accession.TextLength > 0 && memberId.TextLength > 0)
                    Preview();
            };
            accession.KeyDown += (s,e) => {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress=true; Preview(); }
            };
            confirmCheckout.Click += delegate {
                if (memberId.TextLength == 0) { memberId.Focus(); return; }
                if (accession.TextLength == 0) { accession.Focus(); return; }
                string copy = string.IsNullOrWhiteSpace(CurrentTitle) ? accession.Text : $"{CurrentTitle} ({accession.Text})";
                string due = dueDate.TextLength == 0 ? "" : "\nDue date: " + dueDate.Text;
                if (!Dialogs.ConfirmationDialog.Ask(this, "Confirm checkout",
                    $"Check out {copy} to {memberId.Text}?{due}", "Check out")) return;
                DisplayLoan(service.Checkout(memberId.Text.Trim(),accession.Text.Trim(),true));
                ShowReceipt();
            };
            print.Click += delegate {
                using (var dialog = new Dialogs.BorrowingSlip())
                {
                    dialog.SetSlip(memberId.Text, accession.Text, CurrentTitle, checkoutDate.Text, dueDate.Text);
                    DialogBackdrop.Show(this, dialog.ShowDialog);
                }
            };
        }

        internal event Action<string, bool> LayoutRequested;

        internal bool HasChanges => !receiptPanel.Visible && !blockedLoans.Visible &&
            (memberId.TextLength + accession.TextLength + checkoutDate.TextLength + dueDate.TextLength > 0);
        private readonly Services.ICirculationService service = Services.App.Circulation;

        private string CurrentTitle => copies.Rows.Count == 0 ? "" : Convert.ToString(copies.Rows[0].Cells["Title"].Value);

        private void ClearPreview()
        {
            copies.Rows.Clear();
            checkoutDate.Clear();
            dueDate.Clear();
            eligibility.Text = "";
        }

        private void Preview()
        {
            try { DisplayLoan(service.Checkout(memberId.Text.Trim(),accession.Text.Trim(),false)); }
            catch (LibraryException e) { eligibility.Text = e.Message; }
        }

        private void DisplayLoan(Loan loan)
        {
            copies.Rows.Clear();
            copies.Rows.Add(loan.Title,loan.Shelf,loan.Id==0 ? "Available" : "Borrowed");
            checkoutDate.Text = loan.Today.ToString("yyyy-MM-dd");
            dueDate.Text = loan.Due.ToString("yyyy-MM-dd");
            eligibility.Text = "Eligible";
        }

        internal void SetMember(MemberDetails member, bool blocked)
        {
            memberId.Text = member.MemberId;
            blockedLoans.DataSource = member.OverdueLoans;
            ShowBlocked(blocked);
        }

        internal void ResetCheckout()
        {
            receiptPanel.Hide();
            ShowBlocked(false);
            memberId.Clear();
            blockedLoans.DataSource = null;
            accession.Clear();
            checkoutDate.Clear();
            dueDate.Clear();
            eligibility.Text = "";
            memberId.Focus();
        }

        public void ShowBlocked(bool blocked)
        {
            receiptPanel.Hide();
            identifiers.Visible = eligibilityBar.Visible = copyHeading.Visible = true;
            blockedLoans.Visible = scanAnother.Visible = blocked;
            copies.Visible = dates.Visible = confirmCheckout.Visible = clear.Visible = !blocked;
            copyHeading.Text = blocked ? "Loan to resolve" : "Copy details";
            eligibility.Text = blocked ? "Checkout blocked" : "";
            LayoutRequested?.Invoke("Circulation", true);
        }

        private void ShowReceipt()
        {
            receiptStatus.Text = "Loan recorded · Copy " + accession.Text + " is now borrowed";
            receipt.Rows.Clear();
            receipt.Rows.Add(memberId.Text, CurrentTitle, dueDate.Text);
            receipt.ClearSelection();
            identifiers.Visible = eligibilityBar.Visible = copyHeading.Visible = copies.Visible = dates.Visible = confirmCheckout.Visible = clear.Visible = false;
            receiptPanel.BringToFront();
            receiptPanel.Show();
            LayoutRequested?.Invoke("Checkout complete", false);
        }

    }
}

