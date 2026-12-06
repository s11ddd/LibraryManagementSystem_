using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    public partial class MemberCatalogSearchView : UserControl
    {
        public MemberCatalogSearchView()
        {
            InitializeComponent();
            RoundedCorners.Apply(queryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(subjectBox, 6, Color.FromArgb(223, 206, 197));
        }
    }
}
