using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ConfirmationDialog : Form
    {
        internal static void Notice(Control source, string title, string message)
        {
            Ask(source, title, message, "OK", true);
        }

        internal static bool Ask(Control source, string title, string message, string action, bool notice = false)
        {
            using (var dialog = new ConfirmationDialog())
            {
                dialog.Text = dialog.Heading.Text = title;
                dialog.confirmButton.Text = action;
                if (notice)
                {
                    dialog.cancelButton.Visible = false;
                    dialog.AcceptButton = dialog.confirmButton;
                    dialog.CancelButton = dialog.close;
                }
                var label = dialog.messageLabel;
                label.UseMnemonic = false;
                label.Text = message;
                var size = label.GetPreferredSize(new Size(label.Width, 0));
                int extra = System.Math.Max(0, size.Height + 4 - label.Height);
                label.Height += extra;
                dialog.actions.Top += extra;
                dialog.Height += extra;
                CirculationDialogShape.Apply(dialog);
                return DialogBackdrop.Show(source, dialog.ShowDialog) == DialogResult.OK;
            }
        }

        public ConfirmationDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            close.Text = "";
            close.Image = Surface.CloseImage;
            close.AccessibleName = "Close";
            RoundedCorners.Apply(cancelButton, 7);
            RoundedCorners.Apply(confirmButton, 7);
            CirculationDialogShape.Apply(this);
        }
    }
}
