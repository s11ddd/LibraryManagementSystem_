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

        private static bool HasBackdrop(Form dialog)
        {
            for (var parent = dialog.Owner; parent != null; parent = parent.Owner)
                if (parent is ShadeWindow) return true;
            return false;
        }

        // Both WinForms dialogs and system file pickers accept a window owner.
        internal static DialogResult Show(Control source, Func<IWin32Window, DialogResult> showDialog, double shadeOpacity = 0.45)
        {
            var owner = source.FindForm();
            if (owner == null) return showDialog(source);

            // Reuse the page backdrop while a child dialog is open.
            if (owner.Modal && HasBackdrop(owner))
            {
                // Keep the modal owner in the active window chain. Hiding the
                // active window can bring another application to the foreground.
                double opacity = owner.Opacity;
                try
                {
                    owner.Opacity = 0;
                    return showDialog(owner);
                }
                finally
                {
                    if (!owner.IsDisposed)
                    {
                        owner.Opacity = opacity;
                        if (owner.DialogResult == DialogResult.None) owner.Activate();
                    }
                }
            }

            using (var shade = new ShadeWindow
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.Black,
                Opacity = shadeOpacity,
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
