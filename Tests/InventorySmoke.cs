using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Reflection;
using System.Collections.Generic;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;

static class InventorySmoke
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
    static void Open(Action<Form> step, Button shortcut=null){
        Exception error=null;
        using(var timer=new Timer{Interval=150}){
            timer.Tick+=(s,e)=>{
                timer.Stop();
                var d=Application.OpenForms.Cast<Form>().Last();
                try{step(d);}catch(Exception ex){error=ex;}
                finally{if(d.Visible)d.Close();}
            };
            timer.Start();
            if(shortcut!=null)shortcut.PerformClick();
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
            using(var page=new Inventory{Dock=DockStyle.Fill}){
                host.Controls.Add(page);host.Show();page.SetTitles(App.Catalog.Catalog());Application.DoEvents();
                grid=Children(page).OfType<DataGridView>().Single();
                var search=Children(page).OfType<TextBox>().Single();
                var filter=Children(page).OfType<ComboBox>().Single();
                Shot(page,"inventory");
                Check(grid.Columns.Count==6 && grid.RowCount>8,"stock table");
                search.Text="00725";
                Check(grid.RowCount==1,"accession search");
                Open(d=>{
                    Shot(d,"borrower");
                    Check(d.Text=="Joe Loja" && !Children(d).OfType<TextBox>().Any(),"borrower read only");
                });
                search.Text="Smaller";
                Open(d=>Check(d.Text=="Reserved copy" && !Children(d).OfType<TextBox>().Any(),"reserved copy locked"));
                search.Text="00831";
                Open(d=>{
                    Button(d,"Repair").PerformClick();
                    Shot(d,"check");
                    Button(d,"Cancel").PerformClick();
                });
                Check((string)grid.Rows[0].Cells[3].Value=="Available","cancel leaves stock unchanged");
                Open(d=>{
                    Button(d,"Damaged").PerformClick();
                    Button(d,"Verify and save").PerformClick();
                });
                Check((string)grid.Rows[0].Cells[3].Value=="Damaged" && (string)grid.Rows[0].Cells[4].Value!="—","condition and date updated");
                filter.SelectedItem="Borrowed";
                Check(grid.RowCount==0,"combined filter");
                search.Clear();
                Check(grid.RowCount>0 && grid.Rows.Cast<DataGridViewRow>().All(r=>(string)r.Cells[3].Value=="Borrowed"),"status filter");
                App.Catalog.SaveCatalogEntry(new CatalogTitle{Title="Inventory demo",Author="Library",Category="Fiction",ResourceType="Book"},2);
                page.SetTitles(App.Catalog.Catalog());page.FindTitle("Inventory demo");
                Check(grid.RowCount==2 && filter.SelectedIndex==0,"catalog handoff");
                var pending=Button(page,"Pending shelving");
                Shot(page,"pending");
                Open(d=>{
                    Check(d.Text=="Assign shelf and verify copy","pending shelving dialog");
                    var save=Button(d,"Verify and save");
                    Shot(d,"assign");
                    save.PerformClick();
                    Check(d.Visible && Children(d).Any(c=>c.Text.StartsWith("Enter a shelf")),"blank shelf blocked");
                    Children(d).OfType<TextBox>().Single().Text="B2";
                    save.PerformClick();
                },pending);
                var verified=App.Catalog.Catalog().Last().Copies.First();
                Check(verified.Shelf=="B2" && verified.Status=="Available" && verified.Verified.HasValue,"shelved copy available and dated");
                Check(grid.RowCount==2 && (string)grid.Rows[0].Cells[3].Value=="Pending shelving","next pending copy first");
                App.Auth.Login("staff@library.test","Preview123!");
                host.ClientSize=new Size(730,610);page.SetTitles(App.Catalog.Catalog());
                Shot(page,"small");
                Open(d=>{
                    Children(d).OfType<TextBox>().Single().Text="C2";
                    Button(d,"Verify and save").PerformClick();
                });
                Check(!pending.Visible && App.Catalog.Catalog().Last().Copies.All(c=>c.Verified.HasValue),"staff verifies remaining copy");
                var title=App.Catalog.Catalog().Last();
                title.Title=string.Concat(Enumerable.Repeat("Inventory demo with an unusually long title for a book in the collection ",3));
                page.SetTitles(new[]{title});
                Open(d=>{
                    var name=Children(d).OfType<Label>().Single(c=>c.Text==title.Title);
                    var save=Button(d,"Verify and save");
                    Check(name.Height>=name.GetPreferredSize(new Size(name.Width,0)).Height &&
                        d.Region.IsVisible(d.PointToClient(save.PointToScreen(new Point(2,save.Height-2)))),
                        "long title wraps and verify button stays visible");
                    Shot(d,"long");
                });
            }
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
