using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Authentication
{
    public partial class LoginForm : Form
    {

        private MascotWindow mascotWindow;
        private LoginFieldsWindow fields;
        private bool liveBackdrop;
        private readonly Color fieldColor = Color.FromArgb(122, 122, 122);
        private const int MascotOverhang = 201;
        private const float scale = 1f;

        private bool ready;
        private readonly bool firstSignIn;
        private byte[] memberSalt;
        private byte[] memberHash;

        public LoginForm() : this(false) { }

        private LoginForm(bool firstSignIn)
        {
            InitializeComponent();
            this.firstSignIn = firstSignIn;
            if (firstSignIn)
            {
                Text = "Choose your password";
                ClientSize = new Size(854, 536);
                titleLabel.Top = seal.Top = 25;
                illustration.Top = 122;
                signInLabel.Text = Text;
                signInLabel.Font = new Font(signInLabel.Font.FontFamily, 15F);
                signInLabel.SetBounds(440, 124, 363, 32);
                subtitleLabel.Text = "";
                emailLabel.Text = email.AccessibleName = "New password";
                passwordLabel.Text = password.AccessibleName = "Confirm new password";
                emailLabel.Top = 188;
                passwordLabel.Top = 302;
                email.Top = 226;
                password.Top = 340;
                visibility.Top = 352;
                submit.Top = 416;
            }
            // The Designer canvas includes the area where the mascot extends over the desktop.
            foreach (Control control in Controls)
                control.Left -= MascotOverhang;
            ClientSize = new Size(ClientSize.Width - MascotOverhang, ClientSize.Height);
            StartPosition = FormStartPosition.CenterScreen;
            ResizeRedraw = true;
            foreach (Control control in Controls) control.Visible = false;
            ready = true;
            LayoutForm();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (ready) LayoutForm();
        }

        private void LayoutForm()
        {
            UpdateWindowShape();
            Invalidate();
        }

        private void UpdateWindowShape()
        {
            using (var panel = Rounded(ClientRectangle, 20 * scale))
            {
                Region previous = Region;
                Region = new Region(panel);
                if (previous != null) previous.Dispose();
            }
            PositionMascot();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            mascotWindow = new MascotWindow();
            AddOwnedForm(mascotWindow);
            PositionMascot();
            mascotWindow.Show(this);
            fields = new LoginFieldsWindow(this, email, password, visibility, submit, firstSignIn);
            fields.SignInRequested += SignIn;
            fields.Show();
            fields.Align();
        }

        private const string TemporaryPassword = "Library123!";

        // Test member only. The database service will own this state after integration.
        private byte[] MemberPasswordHash(string value)
        {
            using (var derive = new System.Security.Cryptography.Rfc2898DeriveBytes(
                value, memberSalt, 100000, System.Security.Cryptography.HashAlgorithmName.SHA256))
                return derive.GetBytes(32);
        }

        private void SetMemberPassword()
        {
            string value = fields.NewPassword;
            if (string.IsNullOrWhiteSpace(value) || value == TemporaryPassword)
            {
                fields.ShowSignInError("Choose a password different from the temporary password.");
                return;
            }
            if (value != fields.Password)
            {
                fields.ShowSignInError("The passwords do not match.");
                return;
            }
            memberSalt = new byte[16];
            using (var random = System.Security.Cryptography.RandomNumberGenerator.Create())
                random.GetBytes(memberSalt);
            memberHash = MemberPasswordHash(value);
            DialogResult = DialogResult.OK;
        }

        private MainForm OpenTestAccount(string emailAddress, string enteredPassword)
        {
            if (emailAddress.Equals("member@library.test", StringComparison.OrdinalIgnoreCase))
            {
                if (memberHash != null)
                    return System.Linq.Enumerable.SequenceEqual(memberHash, MemberPasswordHash(enteredPassword))
                        ? MainForm.CreateMemberPreview() : null;
                if (enteredPassword != TemporaryPassword) return null;
                fields.ResetSignIn();
                fields.Hide();
                mascotWindow.Hide();
                Hide();
                using (var setup = new LoginForm(true))
                {
                    if (setup.ShowDialog(this) != DialogResult.OK) return null;
                    memberSalt = setup.memberSalt;
                    memberHash = setup.memberHash;
                }
                return MainForm.CreateMemberPreview();
            }
            if (enteredPassword == TemporaryPassword)
            {
                switch (emailAddress.ToLowerInvariant())
                {
                    case "staff@library.test": return new MainForm(staffPreview: true);
                    case "librarian@library.test": return new MainForm();
                }
            }
            return null;
        }

        private void SignIn(object sender, EventArgs e)
        {
            if (firstSignIn)
            {
                SetMemberPassword();
                return;
            }
            using (var main = OpenTestAccount(fields.Email, fields.Password))
            {
                if (main == null)
                {
                    if (Visible) fields.ShowSignInError();
                    else RestoreLogin();
                    return;
                }
                fields.ResetSignIn();
                fields.Hide();
                mascotWindow.Hide();
                Hide();
                main.ShowDialog();
            }
            RestoreLogin();
        }

        private void RestoreLogin()
        {
            Show();
            mascotWindow.Show(this);
            fields.Show();
            fields.Align();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            if (fields != null) fields.Align();
            PositionMascot();
        }

        private void PositionMascot()
        {
            if (mascotWindow == null || mascotWindow.IsDisposed || WindowState == FormWindowState.Minimized)
                return;
            Rectangle art = illustration.Bounds;
            if (!(illustration.Image is Bitmap mascot)) return;
            mascotWindow.Place(mascot, new Rectangle(PointToScreen(art.Location), art.Size));
        }

        // An owned, click-through layered window preserves the PNG alpha without
        // extending the compositor's blur surface beyond the login panel.
        private sealed class MascotWindow : Form
        {
            private Size renderedSize;
            public MascotWindow()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                AutoScaleMode = AutoScaleMode.None;
            }

            protected override bool ShowWithoutActivation { get { return true; } }
            protected override CreateParams CreateParams
            {
                get
                {
                    var cp = base.CreateParams;
                    cp.ExStyle |= 0x80000 | 0x20 | 0x08000000 | 0x80; // layered, click-through, no activate, tool window
                    return cp;
                }
            }

            [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, Pack = 1)]
            private struct Blend { public byte Op, Flags, Opacity, Alpha; }
            [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
            [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
            [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
            [System.Runtime.InteropServices.DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
            private static extern bool UpdateLayeredWindow(IntPtr window, IntPtr screen, ref Point position,
                ref Size size, IntPtr source, ref Point origin, int key, ref Blend blend, int flags);

            public void Place(Bitmap art, Rectangle bounds)
            {
                if (renderedSize == bounds.Size) { Location = bounds.Location; return; }
                using (var scaled = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
                {
                    using (Graphics g = Graphics.FromImage(scaled))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(art, new Rectangle(Point.Empty, bounds.Size));
                    }
                    IntPtr bitmap = scaled.GetHbitmap(Color.FromArgb(0));
                    IntPtr dc = CreateCompatibleDC(IntPtr.Zero);
                    IntPtr previous = SelectObject(dc, bitmap);
                    try
                    {
                        Point position = bounds.Location, origin = Point.Empty;
                        Size size = bounds.Size;
                        var blend = new Blend { Opacity = 255, Alpha = 1 };
                        if (!UpdateLayeredWindow(Handle, IntPtr.Zero, ref position, ref size, dc,
                            ref origin, 0, ref blend, 2))
                            throw new System.ComponentModel.Win32Exception();
                        renderedSize = size;
                    }
                    finally { SelectObject(dc, previous); DeleteObject(bitmap); DeleteDC(dc); }
                }
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
            Close();
            return true;
        }

        protected override void WndProc(ref Message msg)
        {
            base.WndProc(ref msg);
            // Drag the borderless window by its header.
            if (ready && msg.Msg == 0x84 && msg.Result.ToInt32() == 1)
            {
                Point cursor = PointToClient(Cursor.Position);
                if (cursor.Y < titleLabel.Bottom) msg.Result = new IntPtr(2);
            }
        }

        // Make the client area a DWM composition surface. Windows continuously
        // samples the windows behind it, including during the native move loop.
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct AccentPolicy
        {
            public int State, Flags, GradientColor, AnimationId;
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct CompositionData
        {
            public int Attribute;
            public IntPtr Data;
            public UIntPtr Size;
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetWindowCompositionAttribute(IntPtr hwnd, ref CompositionData data);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (DesignMode) return;
            var accent = new AccentPolicy { State = 3 }; // ACCENT_ENABLE_BLURBEHIND
            int size = System.Runtime.InteropServices.Marshal.SizeOf(accent);
            IntPtr memory = System.Runtime.InteropServices.Marshal.AllocHGlobal(size);
            try
            {
                System.Runtime.InteropServices.Marshal.StructureToPtr(accent, memory, false);
                var data = new CompositionData { Attribute = 19, Data = memory, Size = (UIntPtr)(uint)size };
                liveBackdrop = SetWindowCompositionAttribute(Handle, ref data);
            }
            catch (EntryPointNotFoundException) { liveBackdrop = false; }
            finally { System.Runtime.InteropServices.Marshal.FreeHGlobal(memory); }
        }
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct BitmapInfo
        {
            public uint Size;
            public int Width, Height;
            public ushort Planes, Bits;
            public uint Compression, ImageSize;
            public int XPixelsPerMeter, YPixelsPerMeter;
            public uint ColorsUsed, ColorsImportant;
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern int SetDIBitsToDevice(IntPtr dc, int x, int y,
            uint width, uint height, int srcX, int srcY, uint first, uint lines,
            IntPtr bits, ref BitmapInfo info, uint usage);
        private static GraphicsPath Rounded(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = 2 * radius;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!ready || scale <= 0) { base.OnPaintBackground(e); return; }
            // GDI controls normally erase the alpha channel. Present a premultiplied
            // surface so only the panel tint is translucent, while artwork stays opaque.
            using (var layer = new Bitmap(ClientSize.Width, ClientSize.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(layer))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    using (var panel = Rounded(ClientRectangle, 20 * scale))
                    using (var fill = new SolidBrush(liveBackdrop ? Color.FromArgb(51, Color.White) : fieldColor))
                    using (var edge = new Pen(Color.FromArgb(128, Color.White), 1))
                    {
                        g.FillPath(fill, panel);
                        g.DrawPath(edge, panel);
                    }
                    if (seal.Image != null) g.DrawImage(seal.Image, seal.Bounds);
                    foreach (Control control in Controls)
                    {
                        if (control is Label label) DrawCaption(g, label);
                    }


                }
                var rect = new Rectangle(Point.Empty, layer.Size);
                var bits = layer.LockBits(rect, System.Drawing.Imaging.ImageLockMode.ReadOnly, layer.PixelFormat);
                try
                {
                    var info = new BitmapInfo { Size = 40, Width = layer.Width, Height = -layer.Height,
                        Planes = 1, Bits = 32 };
                    IntPtr dc = e.Graphics.GetHdc();
                    try
                    {
                        SetDIBitsToDevice(dc, 0, 0, (uint)layer.Width, (uint)layer.Height,
                            0, 0, 0, (uint)layer.Height, bits.Scan0, ref info, 0);
                    }
                    finally { e.Graphics.ReleaseHdc(dc); }
                }
                finally { layer.UnlockBits(bits); }
            }
        }
        private void DrawCaption(Graphics g, Label label)
        {
            int alignment = (int)label.TextAlign;
            using (var format = new StringFormat {
                Alignment = (alignment & 0x222) != 0 ? StringAlignment.Center :
                    (alignment & 0x444) != 0 ? StringAlignment.Far : StringAlignment.Near,
                LineAlignment = alignment >= 256 ? StringAlignment.Far :
                    alignment >= 16 ? StringAlignment.Center : StringAlignment.Near })
            using (var brush = new SolidBrush(label == subtitleLabel ? Color.FromArgb(179, label.ForeColor) : label.ForeColor))
            {
                if (label == titleLabel && label.Width > 0)
                {
                    format.FormatFlags |= StringFormatFlags.NoWrap;
                    float width = g.MeasureString(label.Text, label.Font, PointF.Empty, format).Width;
                    if (width > label.Width)
                    {
                        using (var fitted = new Font(label.Font.FontFamily,
                            label.Font.Size * (label.Width - 1f) / width, label.Font.Style, label.Font.Unit))
                            g.DrawString(label.Text, fitted, brush, label.Bounds, format);
                        return;
                    }
                }
                g.DrawString(label.Text, label.Font, brush, label.Bounds, format);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void email_TextChanged(object sender, EventArgs e)
        {

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ready = false;
                if (fields != null && fields.IsVisible) fields.Close();
                if (components != null) components.Dispose();

                if (mascotWindow != null) mascotWindow.Dispose();
            }
            base.Dispose(disposing);
        }

        private void emailLabel_Click(object sender, EventArgs e)
        {

        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
