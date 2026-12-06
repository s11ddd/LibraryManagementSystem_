using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class ImportTitlesView : UserControl
    {
        public ImportTitlesView()
        {
            InitializeComponent();
            RoundedCorners.Apply(CSVOrExcelFileBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(ImportTitlesButton, 7);
            CatalogButtonAppearance.StyleDisabledState(ImportTitlesButton, Color.FromArgb(128, 78, 93));
            RoundedCorners.Apply(CancelButton, 7);
        }
    }
}
