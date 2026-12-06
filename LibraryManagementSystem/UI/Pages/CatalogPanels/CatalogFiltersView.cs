using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class CatalogFiltersView : UserControl
    {
        public CatalogFiltersView()
        {
            InitializeComponent();
            RoundedCorners.Apply(TitleAuthorISBNOrAccessionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(PublisherOrPublicationYearBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CallNumberBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(SearchButton, 7);
        }
    }
}
