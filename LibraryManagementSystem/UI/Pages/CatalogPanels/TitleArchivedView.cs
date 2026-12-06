using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class TitleArchivedView : UserControl
    {
        public TitleArchivedView()
        {
            InitializeComponent();
            RoundedCorners.Apply(TitleAuthorISBNOrAccessionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(BackToCatalogButton, 7);
            RoundedCorners.Apply(Confirmation, 6);
        }
    }
}
