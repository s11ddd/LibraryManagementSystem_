using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    public partial class BorrowingHistoryView : UserControl
    {
        public BorrowingHistoryView()
        {
            InitializeComponent();
            RoundedCorners.Apply(CurrentLoansButton, 7);
        }
    }
}
