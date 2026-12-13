using System;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;

static class Screens
{
    static object Field(object host, string name) =>
        host.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(host);
    static void Call(object host, string name, params object[] args)
    {
        host.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(host, args);
        Console.WriteLine("PASS " + name);
    }

    static void Grid(object host, string name)
    {
        var grid = (DataGridView)Field(host, name);
        if (grid.Rows.Count == 0) throw new Exception("No data for " + name);
        Console.WriteLine("PASS " + name + " rows " + grid.Rows.Count);
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var login = new LibraryManagementSystem.UI.Authentication.LoginForm()) { }
        using (var slip = new LibraryManagementSystem.UI.Dialogs.BorrowingSlip())
            slip.SetSlip("M-1042", "ACC-001", "Book", "2026-12-01", "2026-12-15");
        using (var change = new LibraryManagementSystem.UI.Dialogs.PasswordDialog()) { }
        using (var create = new LibraryManagementSystem.UI.Dialogs.AddUserAccountDialog()) { }
        foreach (var role in new[] { "librarian", "staff", "member" })
        {
            App.Auth.Login(role + "@library.test", "Library123!");
            using (var form = role == "member" ? MainForm.CreateMember() : new MainForm(role == "staff"))
            {
                form.RefreshHome();
                if (role == "member")
                {
                    var account = Field(form, "memberAccount");
                    Grid(account, "records");
                    Call(account, "OpenCatalog");
                    Grid(Field(account, "catalogSearch"), "records");
                    continue;
                }
                if (role == "librarian")
                {
                    Grid(Field(form, "dashboard"), "loanTable");
                    var admin = Field(form, "administration");
                    Call(admin, "OpenRules");
                    Call(admin, "ReloadAccounts");
                    Grid(Field(admin, "accounts"), "accountsGrid");
                    var report = Field(form, "reports");
                    Call(report, "Generate");
                    Grid(report, "currentGrid");
                }
                Call(form, "OpenMembers");
                Grid(Field(Field(form, "members"), "directory"), "directory");
                Call(form, "OpenCatalog");
                Grid(Field(Field(form, "catalog"), "list"), "TitlesGrid");
                Call(form, "OpenInventory");
                Grid(Field(form, "inventory"), "copiesGrid");
                Call(form, "OpenFines");
                var fines = Field(form, "fines");
                ((TextBox)Field(fines, "memberField")).Text = "M-1180";
                Grid(fines, "chargesGrid");
                var circ = Field(form, "circulation");
                var checkout = Field(circ, "checkoutView");
                ((TextBox)Field(checkout, "memberId")).Text = "M-1042";
                ((TextBox)Field(checkout, "accession")).Text = "ACC-003";
                Call(checkout, "Preview");
                Grid(checkout, "copies");
                var receive = Field(circ, "returnView");
                ((TextBox)Field(receive, "accession")).Text = "ACC-004";
                Grid(receive, "loans");
                var renewal = Field(circ, "renewView");
                Call(renewal, "ResetRenewal");
                Grid(renewal, "members");
            }
        }
        App.Auth.Logout();
    }
}
