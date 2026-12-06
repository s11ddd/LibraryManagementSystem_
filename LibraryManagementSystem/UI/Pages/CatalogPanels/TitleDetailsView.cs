using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class TitleDetailsView : UserControl
    {
        public TitleDetailsView()
        {
            InitializeComponent();
            RoundedCorners.Apply(SubtitleBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(EditionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(LanguageBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(PagesBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(PhysicalDescriptionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CoverImageBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(EbookDownloadURLBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CirculationBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(SaveDetailsButton, 7);
            RoundedCorners.Apply(BackToCatalogButton, 7);
        }
    }
}
