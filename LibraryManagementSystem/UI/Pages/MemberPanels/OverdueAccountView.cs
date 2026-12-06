using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class OverdueAccountView : UserControl
    {
        public OverdueAccountView()
        {
            InitializeComponent();
            RoundedCorners.Apply(restrictionBar, 7);
            RoundedCorners.Apply(check, 7);
            RoundedCorners.Apply(returns, 7);
            check.Click += delegate { EligibilityRequested?.Invoke(); };
            returns.Click += delegate { ReturnRequested?.Invoke(); };
        }

        internal event Action EligibilityRequested;
        internal event Action ReturnRequested;
        internal void Display(MemberDetails record)
        {
            restriction.Text = record.DisplayName + "   /   Checkout restricted";
            loans.DataSource = record.OverdueLoans;
            loans.ClearSelection();
        }
    }
}
