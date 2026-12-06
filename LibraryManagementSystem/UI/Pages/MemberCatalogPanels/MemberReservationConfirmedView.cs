using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberCatalogPanels
{
    public partial class MemberReservationConfirmedView : UserControl
    {
        public MemberReservationConfirmedView()
        {
            InitializeComponent();
            RoundedCorners.Apply(queryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(reservationsButton, 7);
            RoundedCorners.Apply(message, 7);
            RoundedCorners.Apply(backButton, 7);
        }
    }
}
