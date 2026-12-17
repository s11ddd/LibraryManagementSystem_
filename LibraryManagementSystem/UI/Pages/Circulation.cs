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
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeDesk();
                return;
            }
#endif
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

#if UI_PREVIEW
        internal bool HasChanges => DeskDirty;
        internal void DiscardChanges() => ClearDesk();
        internal FineCharge ReturnCharge => deskCharge;
#else
        internal bool HasChanges => checkoutView.Visible && checkoutView.HasChanges;
        internal void DiscardChanges() => checkoutView.ResetCheckout();

        internal FineCharge ReturnCharge => returnView.ReturnCharge;
#endif
        public event EventHandler PaymentRequested;

        private void SetWorkspace(string title, bool showTabs)
        {
            heading.Text = title;
            checkout.Visible = returns.Visible = renew.Visible = showTabs;
        }

        internal void OpenForMember(MemberCirculationAction action, MemberDetails member)
        {
#if UI_PREVIEW
            if (SwitchDesk(action==MemberCirculationAction.Return ? returns : checkout))
            {
                if (activeTab==checkout) borrowerId.Text=member.MemberId;
                else loanSearch.Text=member.MemberId;
            }
#else
            if (action == MemberCirculationAction.Return)
            {
                SelectMode(returns, returnView);
                returnView.SetMember(member);
                return;
            }
            SelectMode(checkout, checkoutView);
            checkoutView.SetMember(member, action == MemberCirculationAction.CheckEligibility);
#endif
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
                button.BackColor = button == selected ? Surface.Wine : Color.Transparent;
                button.ForeColor = Surface.Cream;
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
