using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;

static class FineSmoke
{
    static Fines page;
    static T Get<T>(string name) => (T)typeof(Fines).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(page);
    static void Check(bool ok,string name) { if(!ok) throw new Exception(name); Console.WriteLine("PASS "+name); }
    static void Render(string name)
    {
        Application.DoEvents();
        using(var bmp=new Bitmap(page.Width,page.Height)){
            page.DrawToBitmap(bmp,page.ClientRectangle);
            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
        }
    }
    static System.Collections.Generic.IEnumerable<Control> Children(Control parent)
    {
        foreach(Control c in parent.Controls){
            yield return c;
            foreach(var nested in Children(c)) yield return nested;
        }
    }
    [STAThread] static int Main()
    {
        try {
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            App.Auth.Login("librarian@library.test","Preview123!");
            using(var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-5000,-5000),ClientSize=new Size(935,880)})
            using(page=new Fines{Dock=DockStyle.Fill}){
                host.Controls.Add(page);
                host.Show();
                page.OpenLookup();
                var card=Get<TextBox>("school");
                var amount=Get<TextBox>("received");
                var pay=Get<Button>("primary");
                var matches=Get<ListBox>("matches");
                card.Focus();
                card.Text="146";
                Check(matches.Items.Cast<MemberDetails>().Select(m=>m.MemberId).OrderBy(id=>id)
                    .SequenceEqual(new[]{"146097","146099","146100"}),"only debtors in ID suggestions");
                card.Text="Joe";
                Check(!matches.Visible && matches.Items.Count==0,"no fine-free name matches");
                card.Text="146096";
                Check(Get<Label>("memberName").Text!="Joe Loja" && !pay.Enabled,"no fine-free exact ID");
                card.Text="Mar";
                Check(matches.Visible && matches.Items.Count>=2,"name suggestions");
                Application.DoEvents();
                Check(matches.Visible && page.Controls.GetChildIndex(matches)==0 && matches.Top>Get<Control>("finesPanel").Top,"dropdown above charges");
                using(var bmp=new Bitmap(matches.Width,matches.Height)){
                    matches.DrawToBitmap(bmp,matches.ClientRectangle);
                    bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"matches.png"));
                }
                Check(App.Circulation.OpenLoans("146099","ACC-00727").Single().Fine==15m &&
                    App.Circulation.OpenLoans("146100","ACC-00418").Single().Fine==25m,"both overdue loans");
                var items=Get<DataGridView>("items");
                card.Text="benido";
                Check(matches.Items.Count==1,"middle name");
                var enter=new KeyEventArgs(Keys.Enter);
                typeof(TextBox).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(card,new object[]{enter});
                Check(card.Text=="146099" && Get<Label>("total").Text=="₱30.00","Mark balance");
                card.Focus();
                Check(items["Due date",0].Value.ToString()==DateTime.Today.AddDays(-6).ToString("dd MMM yyyy") &&
                    items["Days overdue",0].Value.ToString()=="6 days" && items["Daily fine",0].Value.ToString()=="₱5.00" && items["Total fine",0].Value.ToString()=="₱30.00","Mark charged for six days");
                card.Text="14610";
                Check(matches.Items.Count==1,"partial ID");
                typeof(ListBox).GetMethod("OnMouseClick",BindingFlags.Instance|BindingFlags.NonPublic)
                    .Invoke(matches,new object[]{new MouseEventArgs(MouseButtons.Left,1,10,12,0)});
                Check(!matches.Visible && Get<Label>("total").Text=="₱45.00","Nikki balance");
                Check(items["Due date",0].Value.ToString()==DateTime.Today.AddDays(-9).ToString("dd MMM yyyy") &&
                    items["Days overdue",0].Value.ToString()=="9 days" && items["Daily fine",0].Value.ToString()=="₱5.00" && items["Total fine",0].Value.ToString()=="₱45.00","Nikki charged for nine days");
                Render("nikki");
                Check(Get<Control>("summary").Contains(pay) && !Children(page).OfType<ComboBox>().Any(c=>c.Visible),"cash only and button in summary");
                card.Text="146097";
                amount.Text="40";
                Check(!pay.Enabled,"underpayment blocked");
                amount.Text="100";
                Check(pay.Enabled && Get<Label>("change").Text=="₱50.00","cash change");
                Render("fine");


                using(var timer=new Timer{Interval=160}){
                    int step=0;
                    timer.Tick+=(s,e)=>{
                        var dialog=Application.OpenForms.Cast<Form>().Last();
                        var controls=Children(dialog).ToArray();
                        if(step==0){
                            var fields=controls.OfType<TextBox>().ToArray();
                            fields.Single(x=>x.MaxLength==9).Text="70";
                            fields.Single(x=>x.MaxLength==60).Text="Book damage";
                        }
                        using(var bmp=new Bitmap(dialog.Width,dialog.Height)){
                            dialog.DrawToBitmap(bmp,dialog.ClientRectangle);
                            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"adjust"+step+".png"));
                        }
                        var button=controls.OfType<Button>().Single(b=>b.Text==(step==0?"Review adjustment":"Confirm adjustment"));
                        if(++step==2)timer.Stop();
                        button.PerformClick();
                    };
                    timer.Start();
                    Get<Button>("secondary").PerformClick();
                }
                var after=App.Fine.Charges().Where(c=>c.MemberId==card.Text).ToArray();
                Check(after.Length==2 && after.Sum(c=>c.Balance)==70,"increase");
                App.Fine.AdjustTotal(card.Text,after,60,"Closure");
                App.Auth.Login("staff@library.test","Preview123!");
                page.OpenCharge(after.First());
                Check(!Get<Button>("secondary").Visible,"staff buttons");
                try { App.Fine.AdjustTotal(card.Text,App.Fine.Charges().Where(c=>c.MemberId==card.Text).ToArray(),50,"Test"); throw new Exception("staff adjustment"); }
                catch(LibraryException) {}
                amount.Text="100";
                host.ClientSize=new Size(760,650);
                Render("small");
                using(var timer=new Timer{Interval=150}){
                    timer.Tick+=(s,e)=>{
                        var dialog=Application.OpenForms.Cast<Form>().Last();
                        timer.Stop();
                        using(var bmp=new Bitmap(dialog.Width,dialog.Height)){
                            dialog.DrawToBitmap(bmp,dialog.ClientRectangle);
                            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"payment.png"));
                        }
                        Children(dialog).OfType<Button>().Single(b=>b.Text=="Confirm payment").PerformClick();
                    };
                    timer.Start();
                    pay.PerformClick();
                }
                Check(App.Fine.Charges().Count==2 && !App.Fine.Charges().Any(c=>c.MemberId==card.Text) && pay.Text=="Next member" && !Children(page).OfType<Button>().Any(b=>b.Text.Contains("Print")),"settle all");
                Check(items["Due date",0].Value.ToString()==DateTime.Today.AddDays(-10).ToString("dd MMM yyyy") &&
                    items["Days overdue",0].Value.ToString()=="10 days" && items["Due date",1].Value.ToString()=="—" && items["Days overdue",1].Value.ToString()=="—" && items["Daily fine",1].Value.ToString()=="—" && items["Total fine",0].Value.ToString()=="₱40.00","receipt retains overdue days only for late returns");
                Render("receipt");
                var bar=Get<Panel>("statusBar");
                Check(bar.Width==pay.Width && bar.AccessibleName.Contains(Environment.NewLine) &&
                    bar.AccessibleName.Contains(Get<string>("receipt")),"full width two-line receipt");
                host.ClientSize=new Size(1656,900);
                Render("wideReceipt");
                Check(bar.Width==pay.Width && !bar.AccessibleName.Contains(Environment.NewLine) &&
                    bar.DisplayRectangle.Width>=TextRenderer.MeasureText(bar.AccessibleName,bar.Font).Width,"full receipt on wide screen");
                pay.PerformClick();
                Check(card.Text=="" && !pay.Enabled,"reset");
                card.Text="Qian";
                Check(matches.Items.Count==0,"paid member removed from name search");
                card.Text="146";
                Check(matches.Items.Count==2 && matches.Items.Cast<MemberDetails>().All(m=>m.MemberId!="146097"),
                    "paid member removed from ID suggestions");
            }
            return 0;
        }catch(Exception ex){Console.WriteLine(ex);return 1;}
    }
}