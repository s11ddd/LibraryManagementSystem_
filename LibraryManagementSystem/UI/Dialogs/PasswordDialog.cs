using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    internal sealed class PasswordDialog : Form
    {
        private readonly TextBox entry = new TextBox { UseSystemPasswordChar = true };
        internal string Password => entry.Text;

        internal PasswordDialog()
        {
            Text = "Change temporary password";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.FloralWhite;
            Font = new Font("Geist", 11);
            ClientSize = new Size(400, 200);
            var prompt = new Label { Text = "Enter a new password twice (10+ characters).", AutoSize = true };
            var repeat = new TextBox { UseSystemPasswordChar = true };
            var save = new Button { Text = "Change password", BackColor = Color.FromArgb(112, 31, 56), ForeColor = Color.White };
            Controls.AddRange(new Control[] { prompt, entry, repeat, save });
            prompt.Location = new Point(18, 20);
            entry.SetBounds(20, 55, 360, 30);
            repeat.SetBounds(20, 95, 360, 30);
            save.SetBounds(180, 140, 200, 40);
            RoundedCorners.Apply(save, 7);
            AcceptButton = save;
            save.Click += delegate
            {
                if (Password.Length >= 10 && Password == repeat.Text) DialogResult = DialogResult.OK;
                else prompt.Text = "Passwords must match and have 10+ characters.";
            };
        }
    }
}
