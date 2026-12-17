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

static class ReportsSmoke
{
    // LSP - Changing the session provider must preserve access checks.
    private sealed class TestSession : IUserSession
    {
        public User Current { get; set; }
    }

    static void CheckSession(IReportReader reader, bool allowed)
    {
        var today = DateTime.Today;
        try {
            var rows = reader.ReadPreview("All books", today.AddYears(-2), today);
            Check(allowed && rows.Lines.Count > 0, "librarian can read reports");
        }
        catch (LibraryException e) {
            if (allowed || e.Message != "You do not have permission for this action.") throw;
            Check(true, "reports blocked without librarian access");
        }
    }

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
            var session = new TestSession();
            var alternate = new ReportService(new LibraryManagementSystem.Data.PreviewStore(), session);
            CheckSession(App.Report, false);
            CheckSession(alternate, false);
            session.Current = App.Auth.Login("librarian@library.test","Preview123!");
            CheckSession(App.Report, true);
            CheckSession(alternate, true);
            using(var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-5000,-5000),ClientSize=new Size(935,880)})
            using(var page=new Reports{Dock=DockStyle.Fill}){
                host.Controls.Add(page);host.Show();page.OpenCirculation();Application.DoEvents();
                var choice=Children(page).OfType<ComboBox>().Single();
                var start=(TextBox)page.Controls.Find("fromDate",true).Single();
                Shot(page,"list");
                var original=start.Text;
                start.Text="2099-01-01";
                Button(page,"Generate").PerformClick();
                Check(!Children(page).OfType<Button>().Any(b=>b.Text=="Export"),"no toolbar export");
                Check(!Children(page).OfType<DataGridView>().Any(),"reject reversed dates");
                start.Text=original;
                void Generate(bool hasData){
                    Open(d=>{
                        Check(d.Name=="generatedReport" && d.Text==choice.Text,"generated report title");
                        grid=Children(d).OfType<DataGridView>().Single();
                        Check((grid.RowCount>0)==hasData && Button(d,"Export CSV").Enabled==hasData,"modal records and export");
                        Shot(d,hasData?"generated":"empty");
                        if(choice.Text=="Collected payments")Open(detail=>Check(detail.Text=="Payment receipt","nested receipt"));
                        Button(d,"Close").PerformClick();
                    },Button(page,"Generate"));
                    Check((Children(page).OfType<DataGridView>().Single().RowCount>0)==hasData,"results retained");
                }
                Generate(true);
                start.Text="2001-01-01";
                var end=(TextBox)page.Controls.Find("toDate",true).Single();
                var through=end.Text;
                end.Text="2001-01-02";
                Generate(false);
                end.Text=through;
                start.Text=original;
                App.Circulation.Renew(App.Circulation.OpenLoans("146096","ACC-00725").Single());
                App.Catalog.Verify("ACC-00831","A3","Damaged");
                App.Catalog.Verify("ACC-00416","B2","Missing");
                FineCharge[] Charges()=>App.Fine.Charges().Where(c=>c.MemberId=="146099").ToArray();
                App.Fine.AdjustTotal("146099",Charges(),40m,"Damaged cover");
                string code=App.Fine.Settle("146099",Charges(),50m);
                int count=0;
                for(int i=0;i<5;i++){
                    ((Button)page.Controls.Find("reportTab"+i,true).Single()).PerformClick();
                    for(int j=0;j<choice.Items.Count;j++){
                        choice.SelectedIndex=j;
                        Application.DoEvents();
                        grid=Children(page).OfType<DataGridView>().Single();
                        var name=choice.Text;
                        int cols=ReportRows.Headers[name].Length;
                        Check(grid.Columns.Count==cols+(i==4?1:0),name);
                        count++;
                        if(new[]{"Renewals","Damaged books","Lost books"}.Contains(name))Check(grid.RowCount==1,"event");
                        if(i!=4)continue;
                        Shot(page,"fine"+j);
                        using(var writer=new System.IO.StringWriter()){
                            PrintOutput.WriteCsv(writer,grid);
                            var csv=writer.ToString();
                            Check(csv.Split('\n')[0].Split(',').Length==cols,"CSV data columns");
                            if(j==0)Check(grid.RowCount==2 && csv.Contains(code) && csv.Contains("40.00"),"one receipt");
                            if(j==1)Check(csv.Contains("95.00"),"outstanding total");
                            if(j==2)Check(csv.Contains("Damaged cover"),"reason");
                        }
                        Open(d=>Shot(d,"detail"+j));
                        if(j==0)Generate(true);
                    }
                }
                Check(count==21,"all report types");
                host.ClientSize=new Size(820,660);Application.DoEvents();Shot(page,"compact");
            }
            session.Current = App.Auth.Login("staff@library.test","Preview123!");
            CheckSession(App.Report, false);
            CheckSession(alternate, false);
            try{App.Report.ReadPreview("Collected payments",DateTime.Today,DateTime.Today);throw new Exception("unauthorized");}
            catch(LibraryException){Console.WriteLine("PASS librarian only");}
            App.Auth.Logout();
            session.Current = null;
            CheckSession(App.Report, false);
            CheckSession(alternate, false);
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
