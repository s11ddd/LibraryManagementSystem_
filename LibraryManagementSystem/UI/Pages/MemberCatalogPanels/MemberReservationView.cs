using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberCatalogPanels
{
    public partial class MemberReservationView : UserControl
    {
        public MemberReservationView()
        {
            InitializeComponent();
            RoundedCorners.ApplyInput(queryBox);
            RoundedCorners.Apply(reserveButton, 7);
            RoundedCorners.Apply(message, 7);
            RoundedCorners.Apply(backButton, 7);
        }
    }
}
