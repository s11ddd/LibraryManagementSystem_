using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public partial class CopyAddedView : UserControl
    {
        public CopyAddedView()
        {
            InitializeComponent();
            RoundedCorners.Apply(TitleBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(ResourceTypeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(AuthorBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CategoryBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(ISBNBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CallNumberBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(PublisherBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(PublicationYearBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(SaveTitleButton, 7);
            RoundedCorners.Apply(AddCopyButton, 7);
            RoundedCorners.Apply(UploadCoverButton, 7);
            RoundedCorners.Apply(MoreDetailsButton, 7);
            RoundedCorners.Apply(Confirmation, 6);
        }
    }
}
