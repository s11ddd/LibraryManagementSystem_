using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.ReportPanels
{
    public partial class CirculationReportView : UserControl
    {
        public CirculationReportView()
        {
            InitializeComponent();
            RoundedCorners.Apply(reportNameBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(memberTypeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(fromDateBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(throughDateBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(generate, 7);
        }
    }
}
