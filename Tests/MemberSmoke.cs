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

static class MemberSmoke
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
    static void Click(DataGridView grid,params string[] actions)
    {
        Exception error=null;
        int index=0;
        using(var timer=new Timer{Interval=200}){
            timer.Tick+=(s,e)=>{
                timer.Stop();
                var top=Application.OpenForms.Cast<Form>().Last();
                try{
                    if(!top.Modal)throw new Exception("missing modal");
                    Shot(top,actions[index]);
                    if(actions[index]=="receipt"){index++;top.Close();}else Button(top,actions[index++]).PerformClick();
                }catch(Exception ex){error=ex;}
                finally{if(top.Modal && top.Visible)top.Close();}
                if(index<actions.Length)timer.Start();
            };
            timer.Start();
            typeof(DataGridView).GetMethod("OnCellClick",BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(grid,new object[]{new DataGridViewCellEventArgs(0,0)});
            if(error!=null)throw error;
            Check(index==actions.Length,"dialogs "+string.Join(", ",actions));
        }
    }
    [STAThread] static int Main(){
        try{
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Login("member");
            using(var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-5000,-5000),ClientSize=new Size(935,880)})
            using(var page=new MyAccount{Dock=DockStyle.Fill}){
                host.Controls.Add(page);host.Show();page.OpenCurrentLoans();Application.DoEvents();
                DataGridView Grid(string name)=>(DataGridView)page.Controls.Find(name,true).Single();
                Shot(page,"loans");
                Check(Grid("activeLoans").RowCount==2,"two open loans");
                Button(page,"Borrowing history").PerformClick();
                Shot(page,"history");
                Check(Grid("loanHistory").RowCount==2 && Grid("loanHistory").ColumnCount==4,"returned only");
                page.OpenCatalog();Shot(page,"catalog");
                var query=(TextBox)page.Controls.Find("memberSearch",true).Single();
                query.Text="Po-on";
                Check(Grid("memberTitles").RowCount==1,"filtered catalog");
                Click(Grid("memberTitles"),"Reserve","Reserve title");
                Shot(page,"holds");
                int hold=(int)App.Circulation.Reservations().Rows[0][0];
                Click(Grid("memberHolds"),"Keep reservation");
                Check((bool)App.Circulation.Reservations().Rows[0]["active"],"keep hold");
                Login("faculty");
                try{App.Circulation.CancelReservation(hold);throw new Exception("other member cancellation");}
                catch(LibraryException){Check(true,"ownership enforced");}
                App.Circulation.Reserve(App.Catalog.Catalog().Single(t=>t.Title=="Po-on").Id);
                Login("librarian");
                App.Circulation.Return(App.Circulation.OpenLoans("146098","ACC-00913").Single());
                var charges=App.Fine.Charges().Where(c=>c.MemberId=="146099").ToArray();
                App.Fine.AdjustTotal("146099",charges,20,"Test");
                var code=App.Fine.Settle("146099",App.Fine.Charges().Where(c=>c.MemberId=="146099").ToArray(),50);
                Login("member");
                page.OpenNotice(NoticeTarget.Reservations);
                Click(Grid("memberHolds"),"Cancel reservation");
                Check(Grid("memberHolds").Rows[0].Cells[2].Value.ToString()=="Cancelled","cancelled");
                Check(App.Circulation.MyActivity().Payments.Rows.Count==0,"private receipts");
                page.OpenNotice(NoticeTarget.Fines);
                Shot(page,"emptyFines");
                Check(Grid("paymentHistory").Rows.Count==0 && Grid("fineHistory").Rows.Count==0,"empty histories");
                Login("faculty");
                Check(App.Circulation.Reservations().Select().Any(r=>r["accession"].ToString()=="ACC-00913"),"released copy advances");
                Login("mark");
                page.OpenNotice(NoticeTarget.Fines);
                Shot(page,"payments");
                var finePanel=Grid("fineHistory").Parent;
                var paidPanel=Grid("paymentHistory").Parent;
                Check(finePanel.Right+20==paidPanel.Left && finePanel.Top==paidPanel.Top &&
                    finePanel.Height==paidPanel.Height && Grid("fineHistory").Top==Grid("paymentHistory").Top,
                    "aligned vertical panels");
                Check(Grid("paymentHistory").Rows[0].Cells[0].Value.ToString()==code &&
                    Grid("fineHistory").Rows[0].Cells[2].Value.ToString()=="₱20.00","adjusted payment");
                Click(Grid("paymentHistory"),"receipt");
                host.ClientSize=new Size(760,640);Application.DoEvents();Shot(page,"small");
                var first=Grid("fineHistory").Parent;
                var second=Grid("paymentHistory").Parent;
                Check(first.Bottom+20==second.Top && first.Width==second.Width &&
                    second.Bottom<=page.DisplayRectangle.Bottom && Grid("paymentHistory").Bottom<=second.ClientSize.Height,"separate compact history cards");
                page.OpenNotice(NoticeTarget.Reservations);
                Check(second.IsDisposed,"payment card removed on tab change");
            }
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
