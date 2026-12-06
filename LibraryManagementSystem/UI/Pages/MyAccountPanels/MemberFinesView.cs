using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    public partial class MemberFinesView : UserControl
    {
        public MemberFinesView()
        {
            InitializeComponent();
            RoundedCorners.Apply(balance, 7);
            RoundedCorners.Apply(CurrentLoansButton, 7);
        }
    }
}
