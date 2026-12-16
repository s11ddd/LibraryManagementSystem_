using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    internal static class RoundedCorners
    {
        public static void ApplyInput(Control box, Color? borderColor = null)
        {
            box.SizeChanged += (s,e) => ApplyInputShape(box);
            box.Paint += (sender, args) =>
            {
                DrawInputOutline(box,args.Graphics,borderColor ?? Color.FromArgb(200,165,153));
            };
            ApplyInputShape(box);
        }

        internal static void ApplyInputShape(Control box)
        {
            using (var clip = Outline(box.ClientSize,8,0))
                box.Region = new Region(clip);
            box.Invalidate();
        }

        internal static void DrawInputOutline(Control box, Graphics g, Color stroke)
        {
            if (box.Width < 3 || box.Height < 3) return;
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            using (var path = Outline(box.ClientSize,8,0.5f))
            using (var pen = new Pen(stroke)) g.DrawPath(pen,path);
            g.Restore(state);
        }

        public static void Apply(Control control, int radius, Color? borderColor = null)
        {
            Control parent = control.Parent;
            Rectangle previousBounds = control.Bounds;

            // Windows clips child windows to whole pixels. Leave a narrow band
            // around that clip for the parent to blend against its own background.
            void InvalidateEdge(object sender, EventArgs args)
            {
                // Moving or highlighting a button doesn't change its shape.
                if (previousBounds != control.Bounds) parent.Invalidate(previousBounds);
                previousBounds = control.Bounds;
                parent.Invalidate(previousBounds);
            }

            void UpdateClip(object sender, EventArgs args)
            {
                if (control.ClientSize.Width <= 3 || control.ClientSize.Height <= 3) return;
                using (var clip = Outline(control.ClientSize, radius, 1.5f))
                    control.Region = new Region(clip);
                InvalidateEdge(sender, args);
            }

            void PaintEdge(object sender, PaintEventArgs args)
            {
                if (!control.Visible || !args.ClipRectangle.IntersectsWith(control.Bounds)) return;
                var g = args.Graphics;
                var state = g.Save();
                try
                {
                    g.TranslateTransform(control.Left, control.Top);
                    if (control.Region != null) g.ExcludeClip(control.Region);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = Outline(control.ClientSize, radius, 0.5f))
                    using (var brush = new SolidBrush(control.BackColor))
                    {
                        g.FillPath(brush, path);
                        if (borderColor.HasValue)
                            using (var pen = new Pen(borderColor.Value, 1f))
                                g.DrawPath(pen, path);
                    }
                }
                finally { g.Restore(state); }
            }

            control.ParentChanged += delegate
            {
                parent.Paint -= PaintEdge;
                if (control.Parent == null) return;
                parent = control.Parent;
                parent.Paint += PaintEdge;
                previousBounds = control.Bounds;
                parent.Invalidate(previousBounds);
            };
            parent.Paint += PaintEdge;
            control.SizeChanged += UpdateClip;
            control.LocationChanged += InvalidateEdge;
            control.BackColorChanged += InvalidateEdge;
            // Hiding a shaped control only clears its inner region. The parent draws the outer edge.
            control.VisibleChanged += InvalidateEdge;
            control.Disposed += delegate { parent.Paint -= PaintEdge; };
            UpdateClip(control, EventArgs.Empty);
        }

        private static GraphicsPath Outline(Size size, int radius, float inset)
        {
            var path = new GraphicsPath();
            float width = size.Width - 2 * inset;
            float height = size.Height - 2 * inset;
            float d = Math.Min(2 * (radius - inset), Math.Min(width, height));
            if (d <= 0) return path;
            float right = inset + width - d, bottom = inset + height - d;
            path.AddArc(inset, inset, d, d, 180, 90);
            path.AddArc(right, inset, d, d, 270, 90);
            path.AddArc(right, bottom, d, d, 0, 90);
            path.AddArc(inset, bottom, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
