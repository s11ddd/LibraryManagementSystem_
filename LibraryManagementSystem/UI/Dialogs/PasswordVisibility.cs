using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Media.Imaging;

namespace LibraryManagementSystem.UI.Dialogs
{
    internal static class PasswordVisibility
    {
        internal static void Attach(Button button, Action<bool> setVisible)
        {
            var hidden = Icon("hide");
            var open = Icon("open");
            bool revealed = false;
            button.Image = hidden;
            button.Click += delegate
            {
                revealed = !revealed;
                setVisible(revealed);
                button.Image = revealed ? open : hidden;
                button.AccessibleName = revealed ? "Hide temporary password" : "Show temporary password";
            };
            button.Disposed += delegate { hidden.Dispose(); open.Dispose(); };
        }

        private static Bitmap Icon(string name)
        {
            var canvas = Authentication.LoginFieldsWindow.Eye(name);
            foreach (System.Windows.Shapes.Path path in canvas.Children)
                path.Stroke = System.Windows.Media.Brushes.Maroon;
            canvas.Measure(new System.Windows.Size(24, 24));
            canvas.Arrange(new System.Windows.Rect(0, 0, 24, 24));
            var image = new RenderTargetBitmap(24, 24, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            image.Render(canvas);
            var bitmap = new Bitmap(24, 24, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            var data = bitmap.LockBits(new Rectangle(0, 0, 24, 24), System.Drawing.Imaging.ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try { image.CopyPixels(System.Windows.Int32Rect.Empty, data.Scan0, data.Stride * 24, data.Stride); }
            finally { bitmap.UnlockBits(data); }
            return bitmap;
        }
    }
}
