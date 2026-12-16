using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;

static class CatalogSmoke
{
    [StructLayout(LayoutKind.Sequential)]
    struct ComboInfo
    {
        public int size;
        public Rectangle item, button;
        public int state;
        public IntPtr combo, edit, list;
    }
    [DllImport("user32.dll")] static extern bool GetComboBoxInfo(IntPtr hwnd,ref ComboInfo info);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);
    static void RapidClicks(ComboBox field)
    {
        var info=new ComboInfo {size=Marshal.SizeOf(typeof(ComboInfo))};
        if(!GetComboBoxInfo(field.Handle,ref info) || info.list==IntPtr.Zero)throw new Exception("Cannot inspect native list");
        string original=field.Text;
        foreach(int x in new[]{field.Width-10,12})
        {
            var point=new IntPtr((field.Height/2<<16)|x);
            foreach(int msg in new[]{0x201,0x203,0x201,0x203})
            {
                SendMessage(field.Handle,msg,new IntPtr(1),point);
                SendMessage(field.Handle,0x202,IntPtr.Zero,point);
                if(IsWindowVisible(info.list)) throw new Exception("Native dropdown opened on "+msg.ToString("X"));
                if(field.DroppedDown!=(msg==0x201)) throw new Exception("Unexpected custom menu state on "+msg.ToString("X")+" at "+x);
            }
        }
        Check(field.Text==original,"rapid clicks use custom menu only and preserve "+field.AccessibleName);
    }

    static Catalog page;
    static Exception error;
    static IEnumerable<Control> Children(Control c)
    {
        foreach(Control child in c.Controls) {
            yield return child;
            foreach(var nested in Children(child))yield return nested;
        }
    }
    static Button Button(Control c,string text)=>Children(c).OfType<Button>().First(b=>b.Visible && b.Text==text);
    static void Check(bool ok,string name){if(!ok)throw new Exception(name); Console.WriteLine("PASS "+name);}
    static void Shot(Control c,string name){
        using(var bmp=new Bitmap(c.Width,c.Height)){
            c.DrawToBitmap(bmp,c.ClientRectangle);
            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
        }
    }
    static void Open(int index){
        var grid=Children(page).OfType<DataGridView>().Single(g=>g.Visible);
        typeof(DataGridView).GetMethod("OnCellClick",BindingFlags.Instance|BindingFlags.NonPublic)
            .Invoke(grid,new object[]{new DataGridViewCellEventArgs(0,index)});
    }
    static void Next(Action<Form> step){
        var timer=new Timer{Interval=180};
        timer.Tick+=(s,e)=>{
            timer.Stop();timer.Dispose();
            var d=Application.OpenForms.Cast<Form>().Last();
            try{step(d);}catch(Exception ex){error=ex;d.DialogResult=DialogResult.Cancel;}
        };
        timer.Start();
    }
    static void Run(string name,Action<Form> step)
    {
        Next(step);
        Button(page,name).PerformClick();
        if(error!=null)throw error;
    }
    static void BackToList(string source)
    {
        var back=Button(page,"← Back");
        var bounds=back.Bounds;
        bool cleared=false;
        InvalidateEventHandler watch=(s,e)=>{
            if(!back.Visible && e.InvalidRect.Contains(bounds)) cleared=true;
        };
        page.Invalidated+=watch;
        back.PerformClick();
        page.Invalidated-=watch;
        Application.DoEvents();
        Check(cleared && !back.Visible,"full Back outline cleared after "+source);
    }

    static void CheckCopyDialog(Form dialog,string action)
    {
        Application.DoEvents();
        var button=Button(dialog,action);
        var rect=dialog.RectangleToClient(button.RectangleToScreen(button.ClientRectangle));
        Check(dialog.Region.IsVisible(rect.Left+2,rect.Bottom-2) &&
            dialog.Region.IsVisible(rect.Right-2,rect.Bottom-2),action+" inside visible window region");
        if(action=="Review withdrawal")
        {
            var reason=Children(dialog).OfType<TextBox>().Single();
            var total=Children(dialog).OfType<Label>().Single(x=>x.Text=="New total");
            var input=dialog.RectangleToClient(reason.RectangleToScreen(reason.ClientRectangle));
            var band=dialog.RectangleToClient(total.RectangleToScreen(total.ClientRectangle));
            Check(input.Bottom<band.Top && band.Bottom<rect.Top && dialog.Region.IsVisible(band.Left,band.Bottom),
                "withdrawal reason and total fit above footer");
        }
    }

    static void Confirm(Form parent,string review,string confirm)
    {
        Next(d=>{Shot(d,"review"+confirm.Replace(" ",""));Button(d,confirm).PerformClick();});
        Button(parent,review).PerformClick();
        if(error!=null)parent.Close();
    }
    [STAThread] static int Main(){
        try{
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            App.Auth.Login("librarian@library.test","Preview123!");
            using(var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-5000,-5000),ClientSize=new Size(935,880)})
            using(page=new Catalog{Dock=DockStyle.Fill}){
                host.Controls.Add(page);host.Show();page.Reload();Application.DoEvents();
                Shot(page,"list");
                var query=(TextBox)page.Controls.Find("catalogQuery",true).Single();
                query.Text="00831";
                Open(0);Shot(page,"book");
                var heading=page.Controls.Find("bookTitle",true).Single();
                var metadata=page.Controls.Find("bookMetadata",true).Single();
                heading.Font=new Font("Geist",32,FontStyle.Bold,GraphicsUnit.Pixel);
                Application.DoEvents();
                Check(heading.Height>=heading.Font.Height+4 && heading.Bottom<metadata.Top,"large title has descender space");
                heading.Text="Noli Me Tangere and the Story of a Long Journey through the Philippine Archipelago";
                host.ClientSize=new Size(760,820);
                Application.DoEvents();
                Check(heading.Height>=heading.GetPreferredSize(new Size(heading.Width,0)).Height &&
                    heading.Height>=2*heading.Font.Height && heading.Bottom<metadata.Top &&
                    heading.Right<=heading.Parent.ClientSize.Width,"long title wraps above author");
                Shot(page,"longBook");
                host.ClientSize=new Size(935,880);
                BackToList("title details");
                Check(((TextBox)page.Controls.Find("catalogQuery",true).Single()).Text=="00831","back preserves search");
                Open(0);
                Run("Edit title",d=>{
                    var category=Children(d).OfType<ComboBox>().Single(c=>c.AccessibleName=="Category");
                    Check(category.DropDownStyle==ComboBoxStyle.DropDownList && category.Text=="Fiction",
                        "existing fiction category");
                    Shot(d,"edit");d.Close();});
                Run("Manage copies",d=>{
                    Application.DoEvents();
                    Shot(d,"add");
                    Button(d,"Withdraw copies").PerformClick();
                    CheckCopyDialog(d,"Review withdrawal");
                    Shot(d,"withdrawThree");
                    var rows=Children(d).OfType<CheckBox>().ToArray();
                    var reason=Children(d).OfType<TextBox>().Single();
                    Check(rows.All(row=>row.Parent.Width==reason.Parent.Width),"copy rows align with reason field");
                    Button(d,"Review withdrawal").PerformClick();
                    Check(Children(d).Any(c=>c.Text=="Select a copy to withdraw."),"empty selection blocked");
                    rows[0].Checked=true;
                    Button(d,"Review withdrawal").PerformClick();
                    Check(Children(d).Any(c=>c.Text=="Enter a reason."),"missing reason blocked");
                    rows[0].Checked=false;
                    Button(d,"Add copies").PerformClick();
                    CheckCopyDialog(d,"Review addition");
                    Button(d,"+").PerformClick();
                    Confirm(d,"Review addition","Confirm addition");
                });
                var book=App.Catalog.Catalog().First();
                Check(book.Copies.Count==5 && book.Copies.Last().Status=="Pending verification","new copies pending");
                App.Catalog.Verify(book.Copies.Last().Accession,"B3","Available");
                Run("Manage copies",d=>{
                    Button(d,"Withdraw copies").PerformClick();
                    CheckCopyDialog(d,"Review withdrawal");
                    Shot(d,"withdraw");
                    var checks=Children(d).OfType<CheckBox>().ToList();
                    Check(checks.Count==5 && !checks[1].Enabled,"borrowed copy locked");
                    var scroll=(FlowLayoutPanel)checks.Last().Parent.Parent;
                    scroll.ScrollControlIntoView(checks.Last().Parent);
                    Check(scroll.VerticalScroll.Visible && checks.Last().Parent.Bottom<=scroll.ClientSize.Height,"last copy reachable");
                    checks.Last().Checked=true;
                    Children(d).OfType<TextBox>().Single().Text="Damaged";
                    Confirm(d,"Review withdrawal","Confirm withdrawal");
                });
                Check(App.Catalog.Catalog().First().Copies.Last().Status=="Withdrawn","withdraw");
                Button(page,"← Back").PerformClick();
                Run("Import titles",d=>{
                    Shot(d,"import");
                    var label=Children(d).OfType<Label>().Single(x=>x.Text=="CSV or Excel file");
                    var picker=Button(d,"Choose file");
                    label.Font=picker.Font=new Font("Geist",18,FontStyle.Bold,GraphicsUnit.Pixel);
                    d.PerformLayout();
                    Check(label.Height>=TextRenderer.MeasureText(label.Text,label.Font).Height &&
                        label.Bottom< picker.Parent.Top && picker.Width>=TextRenderer.MeasureText(picker.Text,picker.Font).Width+16,
                        "file label and button fit enlarged text");
                    Shot(d,"importLarge");
                    d.Close();
                });
                Button(page,"Archived titles").PerformClick();Shot(page,"archives");
                BackToList("archived titles");
                Run("New title",d=>{
                    Shot(d,"new");
                    var category=Children(d).OfType<ComboBox>().Single(c=>c.AccessibleName=="Category");
                    Check(category.DropDownStyle==ComboBoxStyle.DropDownList && category.Text=="Fiction" &&
                        category.Items.Cast<string>().SequenceEqual(new[]{"Fiction","Non-fiction","Poetry","Reference"}),
                        "fixed selection-only categories");
                    category.SelectedItem="Poetry";
                    var resource=Children(d).OfType<ComboBox>().Single(c=>c.AccessibleName=="Resource type");
                    RapidClicks(category);
                    RapidClicks(resource);
                    resource.DroppedDown=true;
                    Application.DoEvents();
                    var menu=(ToolStripDropDown)resource.GetType().GetField("menu",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(resource);
                    var list=Children(menu).OfType<ListBox>().Single();
                    Check(resource.DroppedDown && menu.Width==resource.Parent.Width && list.Height>=4*42 &&
                        list.Items.Cast<string>().SequenceEqual(new[]{"Book","Journal","Magazine","Newspaper"}),"resource menu geometry and choices");
                    Shot(menu,"resource");
                    Shot(d,"expanded");
                    int commits=0;
                    resource.SelectionChangeCommitted+=(s,e)=>commits++;
                    typeof(ListBox).GetMethod("OnMouseClick",BindingFlags.NonPublic|BindingFlags.Instance)
                        .Invoke(list,new object[]{new MouseEventArgs(MouseButtons.Left,1,18,60,0)});
                    Check(!resource.DroppedDown && resource.Text=="Journal" && commits==1,"dropdown commits once");
                    resource.DroppedDown=true;
                    resource.DroppedDown=false;
                    Check(resource.Text=="Journal" && commits==1,"closing preserves selection");
                    resource.SelectedIndex=0;
                    var fields=Children(d).OfType<TextBox>();
                    fields.First(x=>x.AccessibleName=="Title").Text="Demo";
                    fields.First(x=>x.AccessibleName=="Author").Text="Library";
                    Confirm(d,"Review title","Add book");
                });
                Check(App.Catalog.Catalog().Last().Title=="Demo" && Button(page,"Open inventory").Visible,"create title");
                using(var inventory=new Inventory()){
                    page.InventoryRequested+=title=>{
                        inventory.SetTitles(App.Catalog.Catalog());
                        inventory.FindTitle(title);
                    };
                    Button(page,"Open inventory").PerformClick();
                    var stock=Children(inventory).OfType<DataGridView>().Single();
                    Check(stock.Rows.Count==1 && (string)stock.Rows[0].Cells[1].Value=="Demo" &&
                        (string)stock.Rows[0].Cells[3].Value=="Pending shelving","inventory opens filtered to new copy");
                }
                Application.DoEvents();
                Shot(page,"created");
                Check(Button(page,"Open inventory").Parent.Right<=page.Width,"toolbar fits");
                Run("Edit title",d=>{
                    var category=Children(d).OfType<ComboBox>().Single(c=>c.AccessibleName=="Category");
                    Check(category.DropDownStyle==ComboBoxStyle.DropDownList && category.Text=="Poetry",
                        "edit retains selected category");
                    Children(d).OfType<TextBox>().First(x=>x.AccessibleName=="Title").Text="Edited demo";
                    Confirm(d,"Save changes","Save changes");
                });
                Check(App.Catalog.Catalog().Last().Title=="Edited demo","edit");
                Run("Manage copies",d=>Confirm(d,"Review addition","Confirm addition"));
                var pending=App.Catalog.Catalog().Last().Copies;
                Check(pending.Count==2 && pending.All(c=>c.Status=="Pending verification"),"two pending copies");
                Run("Manage copies",d=>{
                    Button(d,"Withdraw copies").PerformClick();
                    var boxes=Children(d).OfType<CheckBox>().ToArray();
                    boxes[0].Checked=true;
                    var reason=Children(d).OfType<TextBox>().Single();
                    reason.Text="Duplicate entry";
                    for(int i=0;i<3;i++){
                        Button(d,"Add copies").PerformClick();
                        Button(d,"Withdraw copies").PerformClick();
                    }
                    CheckCopyDialog(d,"Review withdrawal");
                    Check(boxes[0].Checked && !boxes[1].Checked && reason.Text=="Duplicate entry",
                        "switching tabs preserves withdrawal selection and reason");
                    foreach(var box in boxes)
                    {
                        using(var bitmap=new Bitmap(box.Width,box.Height))
                        using(var g=Graphics.FromImage(bitmap)){
                            g.Clear(Color.Magenta);
                            box.GetType().GetMethod("OnPaint",BindingFlags.Instance|BindingFlags.NonPublic)
                                .Invoke(box,new object[]{new PaintEventArgs(g,box.ClientRectangle)});
                            Check(bitmap.GetPixel(box.Width-2,2).ToArgb()==box.Parent.BackColor.ToArgb(),
                                "accession cell repaints over stale pixels");
                        }
                    }
                    Shot(d,"withdrawPending");
                    Confirm(d,"Review withdrawal","Confirm withdrawal");
                });
                var result=App.Catalog.Catalog().Last().Copies;
                Check(result.First().Status=="Withdrawn" && result.Last().Status=="Pending verification",
                    "withdraws only selected pending copy");
                Run("Archive title",d=>Button(d,"Archive").PerformClick());
                Check(App.Catalog.Catalog().Last().Archived,"archive");
                Button(page,"Archived titles").PerformClick();
                Next(d=>Button(d,"Restore").PerformClick());
                Open(0);
                Check(!App.Catalog.Catalog().Last().Archived,"restore");
                var path=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"titles.csv");
                System.IO.File.WriteAllText(path,"Title,Author,Category,ResourceType\r\nExample,One,Poetry,Book\r\nSecond,Two,Fiction,Book");
                page.PickImportFile=owner=>path;
                Run("Import titles",d=>{
                    Button(d,"Choose file").PerformClick();
                    var until=DateTime.Now.AddSeconds(5);
                    while(DateTime.Now<until && !Children(d).OfType<Button>().Any(x=>x.Text=="Remove file"))
                    {Application.DoEvents();System.Threading.Thread.Sleep(20);}
                    Shot(d,"loaded");
                    Confirm(d,"Import 2 titles","Import titles");
                });
                Check(App.Catalog.Catalog().Last().Title=="Second" && App.Catalog.Catalog().Last().Copies.Count==0,"CSV preview and import");
                App.Auth.Login("staff@library.test","Preview123!");
                page.Reload();
                host.ClientSize=new Size(740,625);
                ((TextBox)page.Controls.Find("catalogQuery",true).Single()).Clear();
                Shot(page,"small");Open(0);
                Check(Button(page,"Manage copies").Visible,"staff catalog");
            }
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}