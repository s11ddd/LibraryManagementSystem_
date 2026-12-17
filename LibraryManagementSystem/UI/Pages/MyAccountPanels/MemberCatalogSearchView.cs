using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    public partial class MemberCatalogSearchView : UserControl
    {
        public MemberCatalogSearchView()
        {
            InitializeComponent();
            RoundedCorners.ApplyInput(queryBox);
            RoundedCorners.Apply(subjectBox, 6, Color.FromArgb(223, 206, 197));
        }
    }
}
