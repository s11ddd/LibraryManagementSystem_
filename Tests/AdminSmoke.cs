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

static class AdminSmoke
{
    static DataGridView grid;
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
    static void Open(Action<Form> step,Button trigger=null){
        Exception error=null;
        using(var timer=new Timer{Interval=150}){
            timer.Tick+=(s,e)=>{
                timer.Stop();
                var d=Application.OpenForms.Cast<Form>().Last();
                try{step(d);}catch(Exception ex){error=ex;}
                finally{if(d.Visible)d.Close();}
            };
            timer.Start();
            if(trigger!=null)trigger.PerformClick();
            else typeof(DataGridView).GetMethod("OnCellClick",BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(grid,new object[]{new DataGridViewCellEventArgs(0,0)});
            if(error!=null)throw error;
            Check(!timer.Enabled,"dialog opened");
        }
    }
    [STAThread] static int Main(){
        try{
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            App.Auth.Login("librarian@library.test","Preview123!");
            using(var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-5000,-5000),ClientSize=new Size(935,880)})
            using(var page=new Administration{Dock=DockStyle.Fill}){
                host.Controls.Add(page);host.Show();page.OpenRules();Application.DoEvents();
                TextBox Box(Control c,string name)=>(TextBox)c.Controls.Find(name,true).Single();
                DataGridView Table()=>Children(page).OfType<DataGridView>().Single();
                grid=Table();
                Shot(page,"employees");
                Check(grid.Rows.Count==3,"employee accounts");
                var query=Box(page,"employeeSearch");
                foreach(string term in new[]{"146205","garcia","Cruz","staff@"}){
                    query.Text=term;
                    Check(grid.RowCount==1,"employee search "+term);
                }
                Open(d=>{
                    Shot(d,"edit");
                    Check(Box(d,"middle_name").Text=="Cruz","middle name");
                    Box(d,"first_name").Text="Louis";
                    Button(d,"Save changes").PerformClick();
                });
                query.Text="Louis";
                Check(Table().RowCount==1,"employee updated");
                Open(d=>{
                    Shot(d,"add");
                    Button(d,"Create account").PerformClick();
                    Check(d.Visible,"empty account rejected");
                    Box(d,"um_id").Text="146205";
                    Box(d,"login_email").Text="newdesk@library.test";
                    Box(d,"first_name").Text="New";
                    Box(d,"last_name").Text="Employee";
                    Box(d,"temporaryPassword").Text="TestPassword45!";
                    Button(d,"Create account").PerformClick();
                    Check(d.Visible,"duplicate ID rejected");
                    Box(d,"um_id").Text="946205";
                    Button(d,"Create account").PerformClick();
                },Button(page,"Add account"));
                Check(Table().RowCount==4,"employee created");
                Button(page,"Borrowing rules").PerformClick();
                grid=Table();
                Application.DoEvents();Shot(page,"rules");
                Check(grid.RowCount==2,"both policies");
                Open(d=>{
                    Shot(d,"policy");
                    Box(d,"pickup_days").Text="0";
                    Button(d,"Update rules").PerformClick();
                    Check(d.Visible,"invalid pickup rejected");
                    Box(d,"pickup_days").Text="2";
                    Box(d,"max_loans").Text="7";
                    Button(d,"Update rules").PerformClick();
                });
                var r=App.Administration.Policy("Student").Rows[0];
                Check((int)r[0]==7 && (int)r["pickup_days"]==2,"updated policy");
                Check((int)App.Administration.Policy("Faculty").Rows[0]["pickup_days"]==1,"independent faculty rule");
                Button(page,"User accounts").PerformClick();
                Check(Table().RowCount==4 && !page.HasChanges,"tab switch");
                Check(App.Auth.Login("newdesk@library.test","TestPassword45!").Temporary,"temporary login");
                App.Auth.Login("staff@library.test","Preview123!");
                try{App.Administration.Accounts();throw new Exception("staff access");}
                catch(LibraryException){Check(true,"staff denied");}
            }
            var db=new LibraryManagementSystem.Data.Repository();
            var now=DateTime.Now;
            db.SavePolicy("Student",7,14,2,5,500,true,0,2);
            db.Reserve(1,1);
            db.Allocate(now);
            Check((DateTime)db.Queue(1).Rows[0]["pickup_by"]==now.AddDays(2),"two day pickup period");
            db.SavePolicy("Student",7,14,2,5,500,true,0,1);
            db.Allocate(now.AddHours(25));
            Check((DateTime)db.Queue(1).Rows[0]["pickup_by"]==now.AddDays(2),"existing deadline preserved");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
