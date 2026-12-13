using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Circulation : UserControl
    {
        public Circulation()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            foreach (var button in new[] { checkout, returns, renew }) RoundedCorners.Apply(button, 6);
            checkoutView.LayoutRequested += SetWorkspace;
            returnView.LayoutRequested += SetWorkspace;
            renewView.LayoutRequested += SetWorkspace;
            returnView.PaymentRequested += delegate { PaymentRequested?.Invoke(this, EventArgs.Empty); };
            checkout.Click += delegate { SelectMode(checkout, checkoutView); };
            returns.Click += delegate { SelectMode(returns, returnView); };
            renew.Click += delegate { SelectMode(renew, renewView); };
        }

        internal bool HasChanges => checkoutView.Visible && checkoutView.HasChanges;
        internal void DiscardChanges() => checkoutView.ResetCheckout();

        internal FineCharge ReturnCharge => returnView.ReturnCharge;
        public event EventHandler PaymentRequested;

        private void SetWorkspace(string title, bool showTabs)
        {
            heading.Text = title;
            checkout.Visible = returns.Visible = renew.Visible = showTabs;
        }

        internal void OpenForMember(MemberCirculationAction action, MemberDetails member)
        {
            if (action == MemberCirculationAction.Return)
            {
                SelectMode(returns, returnView);
                returnView.SetMember(member);
                return;
            }
            SelectMode(checkout, checkoutView);
            checkoutView.SetMember(member, action == MemberCirculationAction.CheckEligibility);
        }

        private void SelectMode(Button selected, UserControl view)
        {
            if (HasChanges && !Dialogs.ConfirmationDialog.Ask(this, "Clear checkout",
                "Discard the current checkout details?", "Clear checkout")) return;
            foreach (Control child in processPanel.Controls) child.Visible = child == view;
            if (view == checkoutView) checkoutView.ResetCheckout();
            if (view == returnView) returnView.ResetReturn();
            if (view == renewView) renewView.ResetRenewal();
            foreach (var button in new[] { checkout, returns, renew })
            {
                button.BackColor = button == selected ? Color.FromArgb(112, 31, 56) : Color.FromArgb(247, 237, 228);
                button.ForeColor = button == selected ? Color.FloralWhite : Color.FromArgb(112, 31, 56);
            }
        }

        private void checkoutView_Load(object sender, EventArgs e)
        {

        }

        private void renew_Click(object sender, EventArgs e)
        {

        }
    }
}
