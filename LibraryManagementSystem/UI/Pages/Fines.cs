using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages.CatalogPanels;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Fines : UserControl
    {
        private readonly List<FineCharge> charges = new List<FineCharge>();
        private int receiptNumber;
        private FineCharge SelectedCharge => chargesGrid.CurrentRow?.Tag as FineCharge;
        private decimal Outstanding => MatchingCharges().Sum(charge => charge.Balance);

        public Fines()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            foreach (var box in new[] { memberBox, outstandingBox, amountBox, methodBox })
                RoundedCorners.Apply(box, 6, Color.FromArgb(223, 206, 197));
            foreach (var button in new[] { paymentTab, waiverButton, recordPayment, lookup })
                RoundedCorners.Apply(button, 7);
            CatalogButtonAppearance.StyleDisabledState(recordPayment, Color.FromArgb(128, 78, 93));
            CatalogButtonAppearance.StyleDisabledState(waiverButton, Color.FromArgb(234, 227, 222));
            memberField.TextChanged += delegate { RefreshCharges(); };
            chargesGrid.SelectionChanged += delegate { amountField.Clear(); UpdateActions(); };
            amountField.TextChanged += delegate { UpdateActions(); };
            methodField.TextChanged += delegate { UpdateActions(); };
            paymentTab.Click += delegate { amountField.Focus(); };
            waiverButton.Click += delegate { Waive(); };
            recordPayment.Click += delegate { RecordPayment(); };
            lookup.Click += delegate { OpenLookup(); memberField.Focus(); };
            UpdateActions();
        }

        public void SetCharges(IEnumerable<FineCharge> records)
        {
            charges.Clear();
            if (records != null) charges.AddRange(records);
            OpenLookup();
        }

        internal void OpenCharge(FineCharge charge)
        {
            if (charge == null) { OpenLookup(); return; }
            if (!charges.Contains(charge)) charges.Add(charge);
            OpenLookup();
            memberField.Text = charge.MemberId;
            foreach (DataGridViewRow row in chargesGrid.Rows)
                if (row.Tag == charge) chargesGrid.CurrentCell = row.Cells[0];
        }

        internal void OpenLookup()
        {
            SetReceipt(null);
            memberField.Clear();
            amountField.Clear();
            methodField.Clear();
            RefreshCharges();
        }

        private IEnumerable<FineCharge> MatchingCharges()
        {
            string id = memberField.Text.Trim();
            return charges.Where(c => id.Length > 0 && string.Equals(c.MemberId, id, StringComparison.OrdinalIgnoreCase));
        }

        private void RefreshCharges()
        {
            chargesGrid.Rows.Clear();
            foreach (var charge in MatchingCharges())
            {
                var row = chargesGrid.Rows[chargesGrid.Rows.Add(charge.Description, charge.Assessed, charge.Balance.ToString("0.00"))];
                row.Tag = charge;
            }
            outstandingField.Text = chargesGrid.Rows.Count == 0 ? "" : Outstanding.ToString("0.00");
            UpdateActions();
        }

        private bool PaymentAmount(out decimal amount)
        {
            return decimal.TryParse(amountField.Text, out amount) && amount > 0 &&
                decimal.Round(amount, 2) == amount && SelectedCharge != null && amount <= SelectedCharge.Balance;
        }

        private void UpdateActions()
        {
            waiverButton.Enabled = SelectedCharge?.Balance > 0;
            recordPayment.Enabled = PaymentAmount(out _) && !string.IsNullOrWhiteSpace(methodField.Text);
        }

        internal bool HasChanges => editRow.Visible && (amountField.TextLength > 0 || methodField.TextLength > 0);

        private void RecordPayment()
        {
            if (!PaymentAmount(out decimal amount)) return;
            var charge = SelectedCharge;
            using (var dialog = new ConfirmPayment())
            {
                dialog.Display(charge.MemberId + " · " + charge.Description, methodField.Text.Trim(), Outstanding, amount);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            charge.Balance -= amount;
            RefreshCharges();
            SetReceipt($"Payment recorded · Receipt P-{++receiptNumber:0000} · Remaining balance {Outstanding:0.00}");
        }

        private void Waive()
        {
            var charge = SelectedCharge;
            if (charge == null || charge.Balance <= 0) return;
            using (var dialog = new WaiveFineDialog())
            {
                dialog.Display(charge.MemberId + " · " + charge.Description, Outstanding, charge.Balance);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
                charge.Balance -= dialog.Amount;
                RefreshCharges();
                SetReceipt($"Waiver recorded · {dialog.Amount:0.00} waived · Remaining balance {Outstanding:0.00}");
            }
        }

        private void SetReceipt(string message)
        {
            bool receipt = message != null;
            confirmation.Text = message ?? "";
            confirmation.Visible = lookup.Visible = memberField.ReadOnly = receipt;
            actions.Visible = editRow.Visible = recordPayment.Visible = !receipt;
        }
    }
}
