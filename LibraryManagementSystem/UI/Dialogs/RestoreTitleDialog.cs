using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class RestoreTitleDialog : Form
    {
        public RestoreTitleDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(BackButton, 7);
            RoundedCorners.Apply(RestoreTitleButton, 7);
            RoundedCorners.Apply(summary, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
