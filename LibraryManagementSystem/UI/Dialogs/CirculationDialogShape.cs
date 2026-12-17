using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    internal static class CirculationDialogShape
    {
        public static void Apply(Form dialog)
        {
            foreach (Control item in dialog.Controls.Find("close",true))
                if (item is Button button && button.Text=="×")
                {
                    button.Text="";
                    button.AccessibleName="Close";
                    button.Image=Surface.CloseImage;
                }
            const int d = 22;
            int right = dialog.ClientSize.Width - d;
            int bottom = dialog.ClientSize.Height - d;
            using (var outline = new GraphicsPath())
            {
                outline.AddArc(0, 0, d, d, 180, 90);
                outline.AddArc(right, 0, d, d, 270, 90);
                outline.AddArc(right, bottom, d, d, 0, 90);
                outline.AddArc(0, bottom, d, d, 90, 90);
                outline.CloseFigure();
                dialog.Region = new Region(outline);
            }
        }
    }
}
