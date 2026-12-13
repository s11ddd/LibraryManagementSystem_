using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ConfirmSignOutDialog : Form
    {
        public ConfirmSignOutDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(cancelButton, 7);
            RoundedCorners.Apply(confirmButton, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
