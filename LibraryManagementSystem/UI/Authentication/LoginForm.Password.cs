using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.UI.Authentication
{
    public partial class LoginForm
    {
        // Coordinates include the mascot overhang, as in the sign-in designer.
        private void ConfigurePasswordScreen()
        {
            Text = "Choose your password";
            ClientSize = new Size(854, 536);
            // Both embedded images already contain the Figma shadow margins.
            seal.SetBounds(252, 25, 85, 82);
            titleLabel.SetBounds(343, 25, 480, 82);
            titleLabel.Font = new Font("Poppins Black", 30, FontStyle.Bold, GraphicsUnit.Pixel);
            illustration.SetBounds(-20, 110, 458, 404);
            signInLabel.Text = Text;
            signInLabel.SetBounds(440, 127, 363, 27);
            signInLabel.TextAlign = ContentAlignment.MiddleCenter;
            signInLabel.Font = new Font("Geist SemiBold", 20, GraphicsUnit.Pixel);
            emailLabel.Text = email.AccessibleName = "New password";
            passwordLabel.Text = password.AccessibleName = "Confirm new password";
            emailLabel.Font = passwordLabel.Font = new Font("Geist", 20, GraphicsUnit.Pixel);
            emailLabel.SetBounds(440, 190, 363, 27);
            email.Top = 227;
            passwordLabel.SetBounds(440, 305, 363, 27);
            password.Top = 342;
            visibility.Top = password.Top + 12;
            submit.Top = 416;
            // Keep the login button's caption and styling. Saving completes sign-in.
        }

        private async void SavePassword(object sender, EventArgs args)
        {
            if (signingIn) return;
            string replacement = fields.NewPassword;
            if (string.IsNullOrWhiteSpace(replacement) || replacement.Length < 10)
            {
                fields.ShowSignInError("Use at least 10 characters for your new password.");
                return;
            }
            if (replacement != fields.Password)
            {
                fields.ShowSignInError("The two passwords do not match.");
                return;
            }

            signingIn = true;
            fields.IsEnabled = false;
            fields.ShowSignInError("Saving password…");
            try
            {
                await Task.Run(() => App.Auth.ChangePassword(replacement));
                DialogResult = DialogResult.OK;
            }
            catch (Models.LibraryException error)
            {
                fields.ShowSignInError(error.Message);
            }
            finally
            {
                signingIn = false;
                if (!IsDisposed) fields.IsEnabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (firstSignIn && signingIn && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        }
    }
}
