using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class CatalogSearchView : UserControl
    {
        public CatalogSearchView()
        {
            InitializeComponent();
            RoundedCorners.Apply(TitleAuthorISBNOrAccessionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(SearchButton, 7);
            RoundedCorners.Apply(ClearFiltersButton, 7);
            RoundedCorners.Apply(EditTitleButton, 7);
            RoundedCorners.Apply(ArchiveTitleButton, 7);
            CatalogButtonAppearance.StyleDisabledState(EditTitleButton, Color.FromArgb(128, 78, 93));
            CatalogButtonAppearance.StyleDisabledState(ArchiveTitleButton, Color.FromArgb(234, 227, 222));
        }
    }
}
