using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    internal static class CatalogButtonAppearance
    {
        public static void StyleDisabledState(Button button, Color disabledBackground)
        {
            Color enabledBackground = button.BackColor;
            void UpdateBackground(object sender, EventArgs e)
            {
                button.BackColor = button.Enabled ? enabledBackground : disabledBackground;
            }

            button.EnabledChanged += UpdateBackground;
            button.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (button.Enabled || SystemInformation.HighContrast) return;
                // WinForms substitutes system gray for ForeColor on a disabled button.
                e.Graphics.Clear(button.BackColor);
                TextRenderer.DrawText(e.Graphics, button.Text, button.Font, button.ClientRectangle,
                    button.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            };
            UpdateBackground(button, EventArgs.Empty);
        }
    }
}
