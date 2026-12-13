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
            RoleField.Items.AddRange(new object[] { "Library Staff", "Librarian" });
            TemporaryPasswordField.Text = Services.AuthenticationService.Generate();
            RoleField.SelectedIndex = 0;
            StatusField.Text = "Active";
            PasswordVisibility.Attach(togglePassword, show => TemporaryPasswordField.UseSystemPasswordChar = !show);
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
            foreach (Control field in new Control[] { UsernameField, TemporaryPasswordField, RoleField, StatusField })
            {
                bool duplicate = field == UsernameField && UsernameTaken?.Invoke(field.Text.Trim()) == true;
                if (!duplicate && !string.IsNullOrWhiteSpace(field.Text)) continue;
                contextLabel.Text = duplicate ? "This username is already in use." : "Complete the highlighted field.";
                DialogResult = DialogResult.None;
                e.Cancel = true;
                field.Focus();
                if (field is TextBox text) text.SelectAll();
                if (field is ComboBox list) list.DroppedDown = true;
                return;
            }
        }
    }
}
