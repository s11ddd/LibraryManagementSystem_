using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class ArchivedTitlesView : UserControl
    {
        public ArchivedTitlesView()
        {
            InitializeComponent();
            RoundedCorners.Apply(ActiveCatalogButton, 7);
        }
    }
}
