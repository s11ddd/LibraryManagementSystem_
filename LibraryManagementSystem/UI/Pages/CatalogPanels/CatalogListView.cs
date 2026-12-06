using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class CatalogListView : UserControl
    {
        public CatalogListView()
        {
            InitializeComponent();
            RoundedCorners.Apply(TitleAuthorISBNOrAccessionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(ArchivedTitlesButton, 7);
            RoundedCorners.Apply(ImportTitlesButton, 7);
            RoundedCorners.Apply(NewTitleButton, 7);
        }
    }
}
