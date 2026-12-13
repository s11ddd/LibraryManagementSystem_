using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Authentication;

internal static class FirstLoginFlow
{
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    private static void Reject(Action action, string name)
    {
        try { action(); }
        catch (LibraryException) { Check(true, name); return; }
        throw new Exception(name);
    }

    private static object Field(object host, string name) =>
        host.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(host);

    private static void CheckLoginTransition(string email, string temporary, string role)
    {
        using (var login = new LoginForm())
        {
            bool sawSetup = false;
            bool originalHidden = false;
            bool returnedSignedOut = false;
            bool submitted = false;
            var watch = Stopwatch.StartNew();
            using (var timer = new System.Windows.Forms.Timer { Interval = 20 })
            {
                timer.Tick += (sender, args) =>
                {
                    if (watch.ElapsedMilliseconds > 8000) { login.Close(); return; }
                    if (!submitted)
                    {
                        submitted = true;
                        var loginFields = Field(login, "fields");
                        ((System.Windows.Controls.TextBox)Field(loginFields, "address")).Text = email;
                        ((PasswordBox)Field(loginFields, "secret")).Password = temporary;
                        typeof(LoginForm).GetMethod("SignIn", BindingFlags.Instance | BindingFlags.NonPublic)
                            .Invoke(login, new object[] { null, EventArgs.Empty });
                        return;
                    }
                    if (!sawSetup)
                    {
                        foreach (Form form in System.Windows.Forms.Application.OpenForms)
                        {
                            if (form is LoginForm && form != login && form.Text == "Choose your password")
                            {
                                sawSetup = true;
                                originalHidden = !login.Visible;
                                form.Close();
                                break;
                            }
                        }
                    }
                    else if (login.Visible)
                    {
                        returnedSignedOut = App.Auth.Current == null;
                        login.Close();
                    }
                };
                timer.Start();
                System.Windows.Forms.Application.Run(login);
                timer.Stop();
            }
            Check(sawSetup, role + " login opens themed setup screen");
            Check(originalHidden, role + " original login hidden during setup");
            Check(returnedSignedOut, role + " cancel returns to signed-out login");
        }
    }

    [STAThread]
    private static void Main()
    {
        System.Windows.Forms.Application.EnableVisualStyles();
        var auth = App.Auth;
        string key = Guid.NewGuid().ToString("N").Substring(0, 8);
        string seedPassword = Environment.GetEnvironmentVariable("LIBRARY_TEST_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(seedPassword)) throw new Exception("Set LIBRARY_TEST_ADMIN_PASSWORD for the isolated test database.");
        Check(auth.Login("librarian@library.test", seedPassword).Role == "Librarian", "admin seed login");
        string staffEmail = "first-staff-" + key + "@library.test";
        string librarianEmail = "first-admin-" + key + "@library.test";
        string memberEmail = "first-member-" + key + "@library.test";
        string staffTemp = AuthenticationService.Generate();
        string librarianTemp = AuthenticationService.Generate();
        App.Administration.SaveAccount(0, staffEmail, "Library Staff", "Active", staffTemp);
        App.Administration.SaveAccount(0, librarianEmail, "Librarian", "Active", librarianTemp);
        string memberTemp = App.Member.SaveMember(new MemberDetails {
            MemberId = "M-" + key, FullName = "First Login Test", MemberType = "Student",
            Email = memberEmail, Registered = "2026-01-01", Expires = "2099-01-01"
        });
        auth.Logout();

        foreach (var item in new[] {
            new { Email = staffEmail, Temp = staffTemp, Role = "Library Staff" },
            new { Email = librarianEmail, Temp = librarianTemp, Role = "Librarian" },
            new { Email = memberEmail, Temp = memberTemp, Role = "Library Member" }
        })
        {
            CheckLoginTransition(item.Email, item.Temp, item.Role);
            Check(auth.Login(item.Email, item.Temp)?.Temporary == true, item.Role + " temporary login");
            var constructor = typeof(LoginForm).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                null, new[] { typeof(bool) }, null);
            using (var setup = (LoginForm)constructor.Invoke(new object[] { true }))
            {
                Check(setup.Text == "Choose your password" &&
                    ((System.Windows.Forms.Button)Field(setup, "submit")).Text == "Change password",
                    item.Role + " themed setup screen");
                setup.Show();
                System.Windows.Forms.Application.DoEvents();
                var fields = Field(setup, "fields");
                var first = (PasswordBox)Field(fields, "firstSecret");
                var confirm = (PasswordBox)Field(fields, "secret");
                Check(first.Visibility == Visibility.Visible && confirm.Visibility == Visibility.Visible,
                    item.Role + " passwords hidden by default");
                first.Password = "NewPassword!" + key;
                confirm.Password = "different password";
                typeof(LoginForm).GetMethod("SignIn", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(setup, new object[] { null, EventArgs.Empty });
                Check(((TextBlock)Field(fields, "feedback")).Text == "The passwords do not match.",
                    item.Role + " inline mismatch feedback");
                setup.Close();
            }
            auth.Logout();
            Check(auth.Login(item.Email, item.Temp)?.Temporary == true, item.Role + " cancel keeps temporary login");
            Reject(() => auth.ChangePassword("short"), item.Role + " short password rejected");
            Reject(() => auth.ChangePassword(item.Temp), item.Role + " temporary reuse rejected");
            string replacement = "NewPassword!" + key + item.Role.Length;
            auth.ChangePassword(replacement);
            auth.Logout();
            Check(auth.Login(item.Email, item.Temp) == null, item.Role + " temporary invalidated");
            var fresh = new AuthenticationService(new MySqlHelper());
            Check(fresh.Login(item.Email, replacement)?.Role == item.Role && !fresh.Current.Temporary,
                item.Role + " persistent normal login");
            fresh.Logout();
        }
    }
}
