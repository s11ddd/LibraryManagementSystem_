using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberCatalogPanels
{
    public partial class MemberReservationConfirmedView : UserControl
    {
        public MemberReservationConfirmedView()
        {
            InitializeComponent();
            RoundedCorners.ApplyInput(queryBox);
            RoundedCorners.Apply(reservationsButton, 7);
            RoundedCorners.Apply(message, 7);
            RoundedCorners.Apply(backButton, 7);
        }
    }
}
