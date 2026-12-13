using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ConfirmReservation : Form
    {
        public ConfirmReservation()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(BackButton, 7);
            RoundedCorners.Apply(confirmButton, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
