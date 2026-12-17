using System;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;

static class PreviewSmoke
{
    static void Check(bool ok,string label)
    {
        if (!ok) throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }

    static void Login(string role)
    {
        App.Auth.Logout();
        var user=App.Auth.Login(role+"@library.test","Preview123!");
        Check(user!=null && !user.Temporary,role+" login");
        using (var form=user.MemberId>0? MainForm.CreateMember() : new MainForm(user.Role=="Library Staff"))
            form.RefreshHome();
        Console.WriteLine("PASS "+role+" home");
    }

    static bool HasPickup(Control control) => control.Controls.Cast<Control>().Any(c=>
        c.Visible && ((c is Button && c.Text=="Process pickup") || HasPickup(c)));

    static void CheckQueueView()
    {
        using (var host=new Form())
        using (var page=new LibraryManagementSystem.UI.Pages.Circulation())
        {
            host.StartPosition=FormStartPosition.Manual;
            host.Location=new System.Drawing.Point(-5000,-5000);
            host.ShowInTaskbar=false;
            host.Controls.Add(page);
            page.Dock=DockStyle.Fill;
            host.Show();
            var tab=(Button)page.Controls.Find("reservationsTab",true).Single();
            tab.PerformClick();
            host.BeginInvoke(new Action(()=>{
                var popup=Application.OpenForms.OfType<Popup>().Last();
                try
                {
                    using (var bmp=new System.Drawing.Bitmap(popup.Width,popup.Height))
                    {
                        popup.DrawToBitmap(bmp,popup.ClientRectangle);
                        bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"pickup.png"));
                    }
                    Check(HasPickup(popup),"pickup button");
                    Check(popup.Body.Controls.OfType<Label>().Any(l=>l.Text.StartsWith("Held for ")),"pickup assignment");
                }
                finally { popup.DialogResult=DialogResult.Cancel; }
            }));
            page.GetType().GetMethod("OpenQueue",System.Reflection.BindingFlags.NonPublic|
                System.Reflection.BindingFlags.Instance).Invoke(page,new object[]{0});
            foreach (var width in new[]{620,1100})
            {
                host.ClientSize=new System.Drawing.Size(width,665);
                Application.DoEvents();
                var table=(DataGridView)page.Controls.Find("reservationQueues",true).Single();
                Check(tab.Visible && table.Visible && table.Rows.Count>0 && table.Bottom<=table.Parent.Height+1,"queue at "+width);
                using (var bmp=new System.Drawing.Bitmap(page.Width,page.Height))
                {
                    page.DrawToBitmap(bmp,page.ClientRectangle);
                    bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"queue"+width+".png"));
                }
            }
        }
    }

    [STAThread] static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Check(typeof(App).Assembly.GetType("LibraryManagementSystem.Data.MySqlHelper")!=null,"MySQL adapter included");
            // Fixture tests must still work without ever opening a live connection.
            Environment.SetEnvironmentVariable("LIBRARY_MYSQL","InvalidFixtureOption=true");
            Login("librarian");
            CheckQueueView();
            Check(App.Member.Members().Count==5,"members");
            Check(App.Administration.Accounts().Rows.Count==8,"accounts");
            foreach (var report in new[]{"Overdue loans","Active members","Stock by status","Library usage"})
                Check(App.Report.Generate(report,"","","","All types").Rows.Count>0,report);
            var m=new MemberDetails { FullName="Test Member", MemberId="100001", MemberType="Student",
                Email="new@library.test", Registered=DateTime.Today.ToString("yyyy-MM-dd"),
                Expires=DateTime.Today.AddYears(1).ToString("yyyy-MM-dd") };
            string password=App.Member.SaveMember(m);
            App.Auth.Logout();
            Check(App.Auth.Login(m.Email,password).Temporary,"temporary login");
            App.Auth.ChangePassword("Updated123!");
            App.Auth.Logout();
            Check(!App.Auth.Login(m.Email,"Updated123!").Temporary,"changed password");
            Login("staff");
            App.Circulation.Checkout("146096","ACC-00831",true);
            var loan=App.Circulation.OpenLoans("146096","ACC-00831").Single();
            App.Circulation.Renew(loan);
            Check(App.Circulation.OpenLoans("146096","ACC-00831").Single().Renewals==1,"checkout and renewal");
            var charge=App.Circulation.Return(App.Circulation.OpenLoans("146097","ACC-00912").Single());
            Check(charge.Balance==20m,"overdue return");
            App.Fine.Pay(charge.Id,charge.Balance,"Cash");
            Check(!App.Fine.Charges().Any(c=>c.Id==charge.Id),"payment");
            App.Circulation.Checkout("146098","ACC-00912",true);
            Login("member");
            Check(App.Member.MyLoans().Rows.Count==5,"shared loan history");
            var title=App.Catalog.Catalog().Single(t=>t.Title=="Po-on");
            App.Circulation.Reserve(title.Id);
            Check(App.Circulation.Reservations().Rows.Count==1,"reservation");
            Check((string)App.Circulation.Reservations().Rows[0]["status"]=="Next in line","member waiting");
            Login("staff");
            CheckQueueView();
            App.Circulation.Return(App.Circulation.OpenLoans("146098","ACC-00913").Single());
            var queue=App.Circulation.ReservationQueue();
            var ready=queue.Select().Single(r=>(int)r["title_id"]==title.Id);
            Check((string)ready["accession"]=="ACC-00913" && (DateTime)ready["pickup_by"]>DateTime.Now.AddHours(23.99),"first returned copy held for 24 hours");
            bool blocked=false;
            try { App.Circulation.Checkout("146098","ACC-00913",true); }
            catch(LibraryException){ blocked=true; }
            Check(blocked,"other borrower blocked");
            App.Circulation.Checkout("146096","ACC-00913",true,(int)ready["reservation_id"]);
            Check(App.Circulation.OpenLoans("146096","ACC-00913").Count==1 &&
                !App.Circulation.ReservationQueue().Select().Any(r=>(int)r["title_id"]==title.Id),"pickup becomes a loan");

            var db=new LibraryManagementSystem.Data.Repository();
            var now=DateTime.Now;
            db.Reserve(1,title.Id);
            db.Reserve(3,title.Id);
            db.Receive((int)db.Copy("ACC-00912")["loan_id"],1,0);
            db.Allocate(now);
            db.Allocate(now.AddHours(24));
            Check((string)db.Reservations(1).Rows[0]["status"]=="Expired" &&
                (int)db.Queue().Select().Single(r=>(int)r["title_id"]==title.Id)["member_id"]==3,"expired hold advances queue");
            return 0;
        }
        catch(Exception ex) { Console.WriteLine(ex); return 1; }
    }
}
