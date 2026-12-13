using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ArchiveTitleDialog : Form
    {
        public ArchiveTitleDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(BackButton, 7);
            RoundedCorners.Apply(ConfirmArchiveButton, 7);
            RoundedCorners.Apply(summary, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
