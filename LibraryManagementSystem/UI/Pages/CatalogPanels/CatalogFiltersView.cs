using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class CatalogFiltersView : UserControl
    {
        public CatalogFiltersView()
        {
            InitializeComponent();
            RoundedCorners.ApplyInput(TitleAuthorISBNOrAccessionBox);
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.ApplyInput(PublisherOrPublicationYearBox);
            RoundedCorners.ApplyInput(CallNumberBox);
            RoundedCorners.Apply(SearchButton, 7);
        }
    }
}
