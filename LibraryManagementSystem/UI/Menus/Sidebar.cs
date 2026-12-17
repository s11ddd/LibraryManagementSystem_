using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Menus
{
    internal static class Sidebar
    {
        internal static void Configure(UserControl menu, Button signOut)
        {
            // The design host loads the controls before runtime navigation resources.
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            signOut.Click += delegate
            {
                var owner = menu.FindForm();
                if (owner == null) return;
                if (owner is MainForm main) main.RequestSignOut();
            };

            foreach (var button in menu.Controls.OfType<Button>())
            {
                var key = button.Text.Replace(" ", "");
                var normal = LoadIcon(key);
                var active = button == signOut ? null : LoadIcon(key + "Active");
                button.Padding = new Padding(8, 0, 0, 0);
                button.ImageAlign = ContentAlignment.MiddleLeft;
                button.TextImageRelation = TextImageRelation.ImageBeforeText;
                button.Image = button.BackColor == Color.Transparent ? normal : active ?? normal;
                button.BackColorChanged += delegate
                {
                    button.Image = button.BackColor == Color.Transparent ? normal : active ?? normal;
                };
                button.Disposed += delegate { normal.Dispose(); active?.Dispose(); };
            }

            // On shorter displays take the extra space from the illustration.
            var positions = menu.Controls.Cast<Control>().Where(c => c != signOut)
                .ToDictionary(c => c, c => c.Bounds);
            menu.ClientSizeChanged += delegate
            {
                int shift = Math.Max(0, 768 - menu.ClientSize.Height);
                int extra = Math.Min(120, Math.Max(0, menu.ClientSize.Height - 768));
                foreach (var item in positions)
                {
                    var bounds = item.Value;
                    if (item.Key is PictureBox)
                        item.Key.SetBounds(bounds.X, bounds.Y, bounds.Width, Math.Max(40, bounds.Height - shift));
                    else
                        item.Key.Top = bounds.Top - shift + Math.Max(0, bounds.Top - 265) * extra / 400;
                }
                menu.Invalidate();
            };
            menu.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(Color.FromArgb(90, 255, 247, 235)))
                    e.Graphics.DrawLine(pen, 46, signOut.Top - 16, signOut.Right - 11, signOut.Top - 16);
            };
        }

        private static Bitmap LoadIcon(string key)
        {
            var assembly = typeof(Sidebar).Assembly;
            using (var stream = assembly.GetManifestResourceStream("LibraryManagementSystem.Assets.icons.Navigation." + key + ".png"))
            using (var image = Image.FromStream(stream))
            {
                var icon = new Bitmap(25, 18);
                using (var graphics = Graphics.FromImage(icon))
                {
                    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    graphics.DrawImage(image, 0, 0, 17, 17);
                }
                return icon;
            }
        }
    }
}
