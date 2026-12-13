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
            confirmCheckout.Enabled = false;
            memberId.TextChanged += delegate {
                borrower = null;
                memberLookupComplete = false;
                lookedUpCard = null;
                accession.Clear();
                ClearBookPreview();
                eligibility.Text = "";
            };
            memberId.Enter += delegate { memberLookupComplete = false; };
            memberId.Leave += delegate { if (memberId.TextLength > 0) IdentifyMember(); };
            memberId.KeyDown += (s,e) => {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; IdentifyMember(); }
            };
            accession.TextChanged += delegate {
                bookLookupComplete = false;
                lookedUpAccession = null;
                ClearBookPreview();
                ShowBorrower();
            };
            accession.Enter += delegate { bookLookupComplete = false; };
            accession.Leave += delegate { if (accession.TextLength > 0) Preview(); };
            accession.KeyDown += (s,e) => {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress=true; Preview(); }
            };
            confirmCheckout.Click += delegate {
                if (!bookValid || borrower?.Eligible != true ||
                    lookedUpCard != memberId.Text.Trim() || lookedUpAccession != accession.Text.Trim()) return;
                string copy = string.IsNullOrWhiteSpace(CurrentTitle) ? accession.Text : $"{CurrentTitle} ({accession.Text})";
                string due = dueDate.TextLength == 0 ? "" : "\nDue date: " + dueDate.Text;
                if (!Dialogs.ConfirmationDialog.Ask(this, "Confirm checkout",
                    $"Check out {copy} to {memberId.Text}?{due}", "Check out")) return;
                try
                {
                    DisplayLoan(service.Checkout(memberId.Text.Trim(),accession.Text.Trim(),true));
                    ShowReceipt();
                }
                catch (LibraryException error)
                {
                    ClearBookPreview();
                    bookLookupComplete = false;
                    lookedUpAccession = null;
                    memberLookupComplete = false;
                    IdentifyMember(false);
                    if (borrower?.Eligible == true) ShowBorrower(error.Message);
                }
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
        private BorrowerPreview borrower;
        private string lookedUpCard;
        private string lookedUpAccession;
        private bool memberLookupComplete;
        private bool bookLookupComplete;
        private bool bookValid;

        private string CurrentTitle => copies.Rows.Count == 0 ? "" : Convert.ToString(copies.Rows[0].Cells["Title"].Value);

        private void ClearBookPreview()
        {
            copies.Rows.Clear();
            checkoutDate.Clear();
            dueDate.Clear();
            bookValid = false;
            confirmCheckout.Enabled = false;
        }

        private void ShowBorrower(string copyIssue = null)
        {
            if (borrower == null) return;
            string state = borrower.Restriction ?? "Eligible";
            string count = $"{borrower.Borrowed} of {borrower.MaximumBooks} books borrowed";
            eligibility.Text = $"{borrower.FullName} · {borrower.MemberType} · {borrower.Status}\n" +
                state + " · " + count + (copyIssue == null ? "" : " · " + copyIssue);
        }

        private void IdentifyMember(bool focusCopy = true)
        {
            string card = memberId.Text.Trim();
            if (card.Length == 0) return;
            if (!memberLookupComplete || lookedUpCard != card)
            {
                lookedUpCard = card;
                memberLookupComplete = true;
                ClearBookPreview();
                try
                {
                    borrower = service.LookupBorrower(card);
                    eligibility.Text = borrower == null ? "Member ID not found" : "";
                    ShowBorrower();
                }
                catch (LibraryException error)
                {
                    borrower = null;
                    eligibility.Text = error.Message;
                }
            }
            if (focusCopy && borrower?.Eligible == true) accession.Focus();
        }

        private void Preview()
        {
            if (!memberLookupComplete || lookedUpCard != memberId.Text.Trim()) IdentifyMember(false);
            if (borrower?.Eligible != true || accession.TextLength == 0) return;
            string number = accession.Text.Trim();
            if (bookLookupComplete && lookedUpAccession == number) return;
            lookedUpAccession = number;
            bookLookupComplete = true;
            try { DisplayLoan(service.Checkout(memberId.Text.Trim(),number,false)); }
            catch (LibraryException e)
            {
                ClearBookPreview();
                memberLookupComplete = false;
                IdentifyMember(false);
                if (borrower?.Eligible == true) ShowBorrower(e.Message);
            }
        }

        private void DisplayLoan(Loan loan)
        {
            copies.Rows.Clear();
            copies.Rows.Add(loan.Title,loan.Shelf,loan.Id==0 ? "Available" : "Borrowed");
            checkoutDate.Text = loan.Today.ToString("yyyy-MM-dd");
            dueDate.Text = loan.Due.ToString("yyyy-MM-dd");
            bookValid = true;
            confirmCheckout.Enabled = borrower?.Eligible == true;
            ShowBorrower();
        }

        internal void SetMember(MemberDetails member, bool blocked)
        {
            memberId.Text = member.MemberId;
            blockedLoans.DataSource = member.OverdueLoans;
            ShowBlocked(blocked);
            if (!blocked) IdentifyMember();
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

