using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    internal static class DialogBackdrop
    {
        private sealed class ShadeWindow : Form
        {
            // Keep focus on the application until the dialog itself is ready.
            protected override bool ShowWithoutActivation => true;
        }

        // Both WinForms dialogs and system file pickers accept a window owner.
        internal static DialogResult Show(Control source, Func<IWin32Window, DialogResult> showDialog)
        {
            var owner = source.FindForm();
            if (owner == null) return showDialog(source);

            using (var shade = new ShadeWindow
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.Black,
                Opacity = 0.45,
                Bounds = owner.RectangleToScreen(owner.ClientRectangle)
            })
            {
                void Align(object sender, EventArgs e)
                {
                    shade.Bounds = owner.RectangleToScreen(owner.ClientRectangle);
                }

                shade.Show(owner);
                owner.LocationChanged += Align;
                owner.ClientSizeChanged += Align;
                try
                {
                    return showDialog(shade);
                }
                finally
                {
                    owner.LocationChanged -= Align;
                    owner.ClientSizeChanged -= Align;
                    shade.Close();
                }
            }
        }
    }
}
