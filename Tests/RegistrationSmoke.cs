using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.UI.Pages.MemberPanels;

static class RegistrationSmoke
{
    [STAThread]
    static int Main()
    {
        Environment.SetEnvironmentVariable("LIBRARY_MYSQL", "InvalidFixtureOption=true");
        Application.EnableVisualStyles();
        App.Auth.Login("librarian@library.test", "Preview123!");
        using (var host = new Form { Width=1100, Height=800, ShowInTaskbar=false,
            StartPosition=FormStartPosition.Manual, Left=-5000 })
        using (var page = new Member { Dock=DockStyle.Fill })
        using (var timer = new Timer { Interval=100 })
        {
            host.Controls.Add(page);
            host.Show();
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            var form = (MemberRegistrationView)typeof(Member).GetField("registration", flags).GetValue(page);
            var draft = new MemberDetails { FullName="New Member", MemberId="200123",
                Email="member@library.test", MemberType="Student", Registered=DateTime.Today.ToString("yyyy-MM-dd"),
                Expires=DateTime.Today.AddYears(1).ToString("yyyy-MM-dd") };
            form.Display(draft);
            typeof(Member).GetMethod("ShowPanel",flags).Invoke(page,new object[]{form,"Register member"});
            int step=0;
            var deadline=DateTime.Now.AddSeconds(20);
            timer.Tick += delegate {
                if (DateTime.Now>deadline) Environment.Exit(2);
                var dialog=Application.OpenForms.OfType<ConfirmationDialog>().LastOrDefault();
                if (dialog==null || !dialog.Visible) return;
                var ok=(Button)dialog.Controls.Find("confirmButton",true).Single();
                if (step==0 && dialog.Text=="Create member login") { step++; ok.PerformClick(); }
                else if (step==1 && dialog.Text=="Cannot register member") {
                    var message=dialog.Controls.Find("messageLabel",true).Single().Text;
                    if (!message.Contains("email address is already in use") || ok.Text!="OK") Environment.Exit(3);
                    step++;
                    ok.PerformClick();
                }
            };
            timer.Start();
            typeof(Member).GetMethod("Register",flags).Invoke(page,null);
            while(step<2) { Application.DoEvents(); System.Threading.Thread.Sleep(15); }
            var retained=new MemberDetails();
            if(!host.Enabled || !form.Visible || !form.TryCopyTo(retained) || retained.Email!=draft.Email ||
                retained.MemberId!=draft.MemberId || retained.FullName!=draft.FullName) return 4;
            Console.WriteLine("PASS duplicate email dialog and editable registration retained");
            return 0;
        }
    }
}
