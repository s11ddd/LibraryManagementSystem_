using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class MemberLoginDialog : Form
    {
        public MemberLoginDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(view, 6);
            RoundedCorners.Apply(close, 6);
            view.DialogResult = DialogResult.OK;
            close.DialogResult = DialogResult.Cancel;
            AcceptButton = view;
            CancelButton = close;
            CirculationDialogShape.Apply(this);
        }

        public void SetCredentials(string cardNumber, string temporaryPassword)
        {
            instructions.Text = "Sign in using the registered email. Share this password privately.";
            card.Text = "Library card number: " + cardNumber;
            password.Text = "Temporary password: " + temporaryPassword;
        }
    }
}
