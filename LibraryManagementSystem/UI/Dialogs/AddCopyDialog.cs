using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class AddCopyDialog : Form
    {
        public AddCopyDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(AccessionNumberBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(ShelfOrSectionBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(CopyStatusBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(cancelAction, 7);
            RoundedCorners.Apply(SaveCopyButton, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
