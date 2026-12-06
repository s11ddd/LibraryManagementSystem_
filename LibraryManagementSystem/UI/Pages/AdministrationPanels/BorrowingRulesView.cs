using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.AdministrationPanels
{
    public partial class BorrowingRulesView : UserControl
    {
        public BorrowingRulesView()
        {
            InitializeComponent();
            RoundedCorners.Apply(rulesTab, 7);
            RoundedCorners.Apply(accountsTab, 7);
            RoundedCorners.Apply(memberTypeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(maximumBooksBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(loanDaysBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(renewalsBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(dailyRateBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(maximumFineBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(privilegeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(fineLimitBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(saveButton, 7);
            RoundedCorners.Apply(cancelButton, 7);
        }
    }
}
