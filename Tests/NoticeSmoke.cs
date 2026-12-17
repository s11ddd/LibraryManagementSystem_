using LibraryManagementSystem.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Reflection;
using System.Collections.Generic;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;

static class NoticeSmoke
{

    static IEnumerable<Control> Children(Control c)
    {
        foreach(Control child in c.Controls){
            yield return child;
            foreach(var nested in Children(child))yield return nested;
        }
    }
    static Button Button(Control c,string text)=>Children(c).OfType<Button>().First(b=>b.Visible && b.Text==text);
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
    static void Shot(Control c,string name){
        using(var bmp=new Bitmap(c.Width,c.Height)){
            c.DrawToBitmap(bmp,c.ClientRectangle);
            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
        }
    }
    static void Login(string name){App.Auth.Logout();App.Auth.Login(name+"@library.test","Preview123!");}
    static void Click(Control c){
        typeof(Control).GetMethod("OnClick",BindingFlags.Instance|BindingFlags.NonPublic)
            .Invoke(c,new object[]{EventArgs.Empty});
        Application.DoEvents();
    }
    [STAThread] static int Main(){
        try{
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Login("librarian");
            using(var host=new MainForm(false)){
                host.StartPosition=FormStartPosition.Manual;host.Location=new Point(-5000,-5000);
                host.RefreshHome();host.Show();Application.DoEvents();
                var bell=Children(host).First(b=>b.Visible && b.AccessibleName=="Notifications");
                var data=App.Circulation.Notifications();
                Check(data.Any(n=>n.Title=="Overdue books") && data.Any(n=>n.Title=="Ready for pickup"),"employee feed");
                using(var menu=new NotificationMenu(bell,data)){
                    menu.Show(new Point(-4500,-4500));Application.DoEvents();
                    Shot(menu,"employee");
                    foreach(var c in Children(menu).Where(c=>c is Label || c is Button).ToArray())
                        c.Font=Surface.Face(c.Font.Size*1.25f,c.Font.Bold);
                    Application.DoEvents();
                    Shot(menu,"scaled");
                    var title=Children(menu).OfType<Label>().Single(c=>c.Text=="Notifications");
                    var markButton=Button(menu,"Mark all as read");
                    Check(title.Width>=title.PreferredWidth && !title.Bounds.IntersectsWith(markButton.Bounds)
                        && markButton.Width>=TextRenderer.MeasureText(markButton.Text,markButton.Font).Width,"scaled header fits");
                    var list=(Panel)menu.Controls.Find("noticeList",true).Single();
                    Check(list.AutoScrollPosition.Y==0 && !list.HorizontalScroll.Visible,"first alert visible without horizontal scroll");
                    Button(menu,"Mark all as read").PerformClick();
                    Application.DoEvents();
                    Check(!App.Circulation.Notifications().Any(n=>n.Unread),"mark all");
                    Shot(menu,"read");
                    menu.Close();
                }
                App.Catalog.Verify("ACC-00831","A3","Damaged");
                var updates=App.Circulation.Notifications();
                Check(updates.Count(n=>n.Unread)==1,"new event unread");
                using(var menu=new NotificationMenu(bell,updates)){
                    menu.Show(new Point(-4500,-4500));Application.DoEvents();
                    Click(Children(menu).First(c=>c.Tag is Notice n && n.Title=="Damaged copy"));
                    Check(Children(host).OfType<Inventory>().Any(c=>c.Visible),"inventory navigation");
                }
                Check(!App.Circulation.Notifications().Any(n=>n.Unread),"individual read");
                host.OpenNotice(NoticeTarget.Reservations);
                Check(Children(host).Any(c=>c.Visible && c.Name=="reservationQueues"),"employee reservations");
            }
            Login("staff");
            Check(App.Circulation.Notifications().Any(n=>n.Unread),"staff independent");
            Login("member");
            using(var host=MainForm.CreateMember()){
                host.StartPosition=FormStartPosition.Manual;host.Location=new Point(-5000,-5000);
                host.RefreshHome();host.Show();Application.DoEvents();
                var bell=Children(host).First(b=>b.Visible && b.AccessibleName=="Notifications");
                var items=App.Circulation.Notifications();
                Check(items.Count==2 && items.All(n=>n.Title=="Checkout confirmed" && n.Target==NoticeTarget.Loans),"member only");
                using(var menu=new NotificationMenu(bell,items)){
                    menu.Show(new Point(-4500,-4500));Application.DoEvents();
                    Shot(menu,"member");menu.Close();
                }
                host.OpenNotice(NoticeTarget.Fines);
                Check(Children(host).Any(c=>c.Visible && c.Name=="fines"),"member fines");
                host.OpenNotice(NoticeTarget.Reservations);
                Check(Children(host).Any(c=>c.Visible && c.Name=="reservations"),"member reservations");
            }
            Login("mark");
            var mark=App.Circulation.Notifications();
            Check(mark.Any(n=>n.Title=="Overdue book") && mark.Single(n=>n.Title=="Fine issued").Message.Contains("30.00"),"own fine and overdue loan");
            Login("librarian");
            var charges=App.Fine.Charges().Where(c=>c.MemberId=="146099").ToArray();
            App.Fine.Settle("146099",charges,50m);
            Login("mark");
            Check(App.Circulation.Notifications().Single(n=>n.Title=="Payment recorded").Message.Contains("30.00"),"payment applied");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
