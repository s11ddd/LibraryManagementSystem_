using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    public partial class MyReservationsView : UserControl
    {
        public MyReservationsView()
        {
            InitializeComponent();
            RoundedCorners.Apply(BrowseCatalogButton, 7);
            RoundedCorners.Apply(CurrentLoansButton, 7);
        }
    }
}
