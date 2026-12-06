using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberCatalogPanels
{
    public partial class MemberTitleDetailsView : UserControl
    {
        public MemberTitleDetailsView()
        {
            InitializeComponent();
            RoundedCorners.Apply(titleBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(authorBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(backButton, 7);
        }
    }
}
