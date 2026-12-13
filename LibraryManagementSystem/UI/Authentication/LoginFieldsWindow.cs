using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Xml.Linq;
using Forms = System.Windows.Forms;

namespace LibraryManagementSystem.UI.Authentication
{
    // A transparent composition surface lets native text editing, selection and the
    // caret sit directly over the live glass. The Designer controls supply the layout.
    internal sealed class LoginFieldsWindow : Window
    {
        public event EventHandler SignInRequested;
        private readonly TextBox address = new TextBox();
        private readonly PasswordBox firstSecret = new PasswordBox();
        private Button firstEye;
        internal string NewPassword => address.Visibility == Visibility.Visible ? address.Text : firstSecret.Password;
        private readonly PasswordBox secret = new PasswordBox();
        private readonly TextBox plain = new TextBox { Visibility = Visibility.Collapsed };
        private readonly TextBlock feedback = new TextBlock { Foreground = Brushes.White };
        private readonly Button eye;
        internal string Email => address.Text.Trim();
        internal string Password => plain.Visibility == Visibility.Visible ? plain.Text : secret.Password;

        private readonly Forms.Form owner;
        private readonly Canvas canvas = new Canvas();
        private readonly WindowInteropHelper interop;
        private readonly Brush white = Brushes.White;
        // A layered window passes clicks through pixels with zero alpha.
        private static readonly Brush InputSurface = new SolidColorBrush(Color.FromArgb(1, 255, 255, 255));

        public LoginFieldsWindow(Forms.Form owner, Forms.TextBox email, Forms.TextBox password,
            Forms.Button reveal, Forms.Button submit, bool firstSignIn)
        {
            this.owner = owner;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            WindowStartupLocation = WindowStartupLocation.Manual;
            interop = new WindowInteropHelper(this) { Owner = owner.Handle };
            canvas.Width = owner.ClientSize.Width;
            canvas.Height = owner.ClientSize.Height;
            Content = new Viewbox { Child = canvas, Stretch = Stretch.Fill };
            if (firstSignIn)
            {
                address.Visibility = Visibility.Collapsed;
                AddField(email, firstSecret, address);
                firstEye = AddEye(firstSecret, address, "new password");
                Canvas.SetLeft(firstEye, reveal.Left);
                Canvas.SetTop(firstEye, email.Top + (email.Height - reveal.Height) / 2);
                firstEye.Width = reveal.Width;
                firstEye.Height = reveal.Height;
                canvas.Children.Add(firstEye);
                firstSecret.PasswordChanged += delegate { feedback.Text = ""; };
                ContentRendered += delegate { firstSecret.Focus(); };
            }
            else AddField(email, address);
            AddField(password, secret, plain);
            eye = AddEye(secret, plain, firstSignIn ? "confirmation password" : "password");
            Place(eye, reveal);
            var action = new Button { Content = submit.Text, Template = FlatTemplate(10),
                Background = new SolidColorBrush(Color.FromRgb(submit.BackColor.R,submit.BackColor.G,submit.BackColor.B)),
                Foreground = white, Cursor = Cursors.Hand };
            ApplyDesignerFont(action, submit.Font);
            action.Click += delegate { SignInRequested?.Invoke(this, EventArgs.Empty); };
            action.IsDefault = true;
            Place(action, submit);
            Canvas.SetLeft(feedback, submit.Left);
            Canvas.SetTop(feedback, submit.Bottom + 6);
            feedback.Width = submit.Width;
            canvas.Children.Add(feedback);
            address.TextChanged += delegate { feedback.Text = ""; };
            secret.PasswordChanged += delegate { feedback.Text = ""; };
            plain.TextChanged += delegate { feedback.Text = ""; };
            PreviewKeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.Key == Key.Escape) owner.Close();
            };
            System.Windows.Forms.Integration.ElementHost.EnableModelessKeyboardInterop(this);
        }

        private static Button AddEye(PasswordBox masked, TextBox visible, string name)
        {
            var toggle = new Button { Content = Eye("hide"), Template = FlatTemplate(),
                Background = InputSurface, Cursor = Cursors.Hand, Padding = new Thickness(0) };
            System.Windows.Automation.AutomationProperties.SetName(toggle, "Show " + name);
            toggle.Click += delegate
            {
                bool show = visible.Visibility != Visibility.Visible;
                if (show) visible.Text = masked.Password;
                else masked.Password = visible.Text;
                visible.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                masked.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
                toggle.Content = Eye(show ? "open" : "hide");
                System.Windows.Automation.AutomationProperties.SetName(toggle, (show ? "Hide " : "Show ") + name);
            };
            return toggle;
        }

        internal void ShowSignInError(string message = "Check your username and password, then try again.")
        {
            feedback.Text = message;
        }

        internal void ResetSignIn()
        {
            feedback.Text = "";
            address.Clear();
            firstSecret.Clear();
            secret.Clear();
            plain.Clear();
            plain.Visibility = Visibility.Collapsed;
            secret.Visibility = Visibility.Visible;
            eye.Content = Eye("hide");
            System.Windows.Automation.AutomationProperties.SetName(eye, "Show password");
            if (firstEye != null)
            {
                address.Visibility = Visibility.Collapsed;
                firstSecret.Visibility = Visibility.Visible;
                firstEye.Content = Eye("hide");
                System.Windows.Automation.AutomationProperties.SetName(firstEye, "Show new password");
            }
        }

        private static void ApplyDesignerFont(Control control, System.Drawing.Font font)
        {
            control.FontFamily = new FontFamily(font.FontFamily.Name);
            control.FontSize = font.SizeInPoints * 96.0 / 72.0;
            control.FontWeight = font.Bold ? FontWeights.Bold : FontWeights.Normal;
            control.FontStyle = font.Italic ? FontStyles.Italic : FontStyles.Normal;
            var decorations = new TextDecorationCollection();
            if (font.Underline) decorations.Add(TextDecorations.Underline[0]);
            if (font.Strikeout) decorations.Add(TextDecorations.Strikethrough[0]);
            control.SetValue(TextBlock.TextDecorationsProperty, decorations);
            if (control is TextBox text) text.TextDecorations = decorations;
        }

        private void AddField(Forms.TextBox source, params Control[] editors)
        {
            var stack = new Grid();
            foreach (Control editor in editors)
            {
                ApplyDesignerFont(editor, source.Font);
                editor.Background = InputSurface;
                editor.BorderThickness = new Thickness(0);
                editor.Foreground = white;
                editor.Padding = new Thickness(10, 0, editors.Length > 1 ? 48 : 10, 0);
                editor.VerticalContentAlignment = VerticalAlignment.Center;
                if (editor is TextBox text) text.CaretBrush = white;
                if (editor is PasswordBox password) password.CaretBrush = white;
                System.Windows.Automation.AutomationProperties.SetName(editor, source.AccessibleName);
                stack.Children.Add(editor);
            }
            Place(new Border { BorderThickness = new Thickness(.5), BorderBrush = white,
                CornerRadius = new CornerRadius(10), Child = stack }, source);
        }

        private static ControlTemplate FlatTemplate(double radius = 0)
        {
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(radius));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            return new ControlTemplate(typeof(Button)) { VisualTree = border };
        }

        internal static Canvas Eye(string name)
        {
            var icon = new Canvas { Width = 24, Height = 24, IsHitTestVisible = false };
            var svg = XElement.Load(Path.Combine(Path.GetDirectoryName(typeof(LoginFieldsWindow).Assembly.Location), "Assets", "icons", name + ".svg"));
            foreach (var path in svg.Descendants(svg.Name.Namespace + "path"))
                icon.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse((string)path.Attribute("d")),
                    Stroke = Brushes.White, StrokeThickness = 2, Opacity = .8, StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round });
            return icon;
        }

        private void Place(FrameworkElement element, Forms.Control source)
        {
            Canvas.SetLeft(element, source.Left);
            Canvas.SetTop(element, source.Top);
            element.Width = source.Width;
            element.Height = source.Height;
            canvas.Children.Add(element);
        }

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr handle, IntPtr after, int x, int y, int w, int h, uint flags);

        public void Align()
        {
            var point = owner.PointToScreen(System.Drawing.Point.Empty);
            SetWindowPos(interop.Handle, IntPtr.Zero, point.X, point.Y, owner.ClientSize.Width, owner.ClientSize.Height, 0x14);
        }
    }
}
