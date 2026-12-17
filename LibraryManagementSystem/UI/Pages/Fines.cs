using LibraryManagementSystem.Models;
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
        public Fines()
        {
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
                InitializePayments();
#else
            InitializePayments();
#endif
        }

#if !UI_PREVIEW
        private readonly List<FineCharge> charges = new List<FineCharge>();

        private FineCharge SelectedCharge => chargesGrid.CurrentRow?.Tag as FineCharge;
        private decimal Outstanding => MatchingCharges().Sum(charge => charge.Balance);

        private void InitializePayments()
        {
            memberLabel.Text="School ID";
            Surface.SelectField(methodField,"Select method","Cash","Card","GCash");
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            RoundedCorners.ApplyInput(memberBox);
            foreach (var box in new[] { outstandingBox, amountBox, methodBox })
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
            RefreshCharges();
        }

        internal void OpenCharge(FineCharge charge)
        {
            if (charge == null) { OpenLookup(); return; }
            OpenLookup();
            memberField.Text = charge.MemberId;
            foreach (DataGridViewRow row in chargesGrid.Rows)
                if (((FineCharge)row.Tag).Id == charge.Id) chargesGrid.CurrentCell = row.Cells[0];
        }

        internal void OpenLookup()
        {
            SetCharges(Services.App.Fine.Charges());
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
            outstandingField.Text = chargesGrid.Rows.Count == 0 ? "" : Surface.Money(Outstanding);
            UpdateActions();
        }

        private bool PaymentAmount(out decimal amount)
        {
            return decimal.TryParse(amountField.Text, out amount) && amount > 0 &&
                decimal.Round(amount, 2) == amount && SelectedCharge != null && amount <= SelectedCharge.Balance;
        }

        private void UpdateActions()
        {
            waiverButton.Enabled = SelectedCharge?.Balance > 0 && Services.App.Auth.Current?.Role=="Librarian";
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
            var receiptCode = Services.App.Fine.Pay(charge.Id,amount,methodField.Text.Trim());
            SetCharges(Services.App.Fine.Charges());
            SetReceipt($"Paid {amount:0.00} · Receipt {receiptCode} · Remaining balance {Outstanding:0.00}");
        }

        private void Waive()
        {
            var charge = SelectedCharge;
            if (charge == null || charge.Balance <= 0) return;
            using (var dialog = new WaiveFineDialog())
            {
                dialog.Display(charge.MemberId + " · " + charge.Description, Outstanding, charge.Balance);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
                Services.App.Fine.Waive(charge.Id,dialog.Amount,dialog.Reason);
                SetCharges(Services.App.Fine.Charges());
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
#endif
    }
}
