using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class AddUserAccountDialog : Form
    {
        internal Func<string, bool> UsernameTaken { get; set; }

        public AddUserAccountDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            TemporaryPasswordField.Text = Services.AuthenticationService.Generate();
            RoleField.Text = "Library Staff";
            StatusField.Text = "Active";
            foreach (Control box in new[] { UsernameBox, TemporaryPasswordBox, RoleBox, StatusBox })
                RoundedCorners.Apply(box, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(cancelAction, 7);
            RoundedCorners.Apply(createAccount, 7);
            CirculationDialogShape.Apply(this);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (DialogResult != DialogResult.OK) return;
            foreach (var field in new[] { UsernameField, TemporaryPasswordField, RoleField, StatusField })
            {
                bool duplicate = field == UsernameField && UsernameTaken?.Invoke(field.Text.Trim()) == true;
                if (!duplicate && !string.IsNullOrWhiteSpace(field.Text)) continue;
                contextLabel.Text = duplicate ? "This username is already in use." : "Complete the highlighted field.";
                DialogResult = DialogResult.None;
                e.Cancel = true;
                field.Focus();
                field.SelectAll();
                return;
            }
        }
    }
}
