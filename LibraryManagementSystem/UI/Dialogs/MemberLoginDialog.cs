using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class MemberLoginDialog : Form
    {
        private string temporary = "";

        public MemberLoginDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            PasswordVisibility.Attach(togglePassword, show => password.Text =
                "Temporary password: " + (show ? temporary : new string('\u2022', temporary.Length)));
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
            temporary = temporaryPassword;
            password.Text = "Temporary password: " + new string('\u2022', temporary.Length);
        }
    }
}
