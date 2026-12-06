using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.ReportPanels
{
    public partial class CollectionReportView : UserControl
    {
        public CollectionReportView()
        {
            InitializeComponent();
            RoundedCorners.Apply(reportNameBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(periodBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(generate, 7);
        }
    }
}
