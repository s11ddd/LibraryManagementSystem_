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
            StyleGridOutlines(this);
            foreach (var button in new[] { checkout, returns, renew }) RoundedCorners.Apply(button, 6);
            checkoutView.LayoutRequested += SetWorkspace;
            returnView.LayoutRequested += SetWorkspace;
            renewView.LayoutRequested += SetWorkspace;
            returnView.PaymentRequested += delegate { PaymentRequested?.Invoke(this, EventArgs.Empty); };
            checkout.Click += delegate { SelectMode(checkout, checkoutView); };
            returns.Click += delegate { SelectMode(returns, returnView); };
            renew.Click += delegate { SelectMode(renew, renewView); };
        }

        internal FineCharge ReturnCharge => returnView.ReturnCharge;
        public event EventHandler PaymentRequested;

        private static void StyleGridOutlines(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is DataGridView grid)
                {
                    grid.BorderStyle = BorderStyle.FixedSingle;
                    grid.GridColor = Color.FromArgb(224, 204, 194);
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                }
                StyleGridOutlines(child);
            }
        }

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
