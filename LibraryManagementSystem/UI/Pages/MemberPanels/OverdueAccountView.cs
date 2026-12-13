using LibraryManagementSystem.Models;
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
            restriction.Cursor = Cursors.Hand;
            restriction.Click += delegate { RecordRequested?.Invoke(); };
            check.Click += delegate { EligibilityRequested?.Invoke(); };
            returns.Click += delegate { ReturnRequested?.Invoke(); };
        }

        internal event Action RecordRequested;
        internal event Action EligibilityRequested;
        internal event Action ReturnRequested;
        internal void Display(MemberDetails record)
        {
            restriction.Text = record.DisplayName + "   /   Checkout restricted · View record";
            loans.DataSource = record.OverdueLoans;
            loans.ClearSelection();
        }
    }
}
