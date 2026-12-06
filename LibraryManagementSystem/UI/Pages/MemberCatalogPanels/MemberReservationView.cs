using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberCatalogPanels
{
    public partial class MemberReservationView : UserControl
    {
        public MemberReservationView()
        {
            InitializeComponent();
            RoundedCorners.Apply(queryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(reserveButton, 7);
            RoundedCorners.Apply(message, 7);
            RoundedCorners.Apply(backButton, 7);
        }
    }
}
