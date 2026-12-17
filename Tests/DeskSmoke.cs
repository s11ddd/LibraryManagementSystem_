using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using LibraryManagementSystem.UI;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;

static class DeskSmoke
{
    static Circulation page;
    static Form host;
    static T Find<T>(string name) where T:Control => (T)page.Controls.Find(name,true).First(c=>c.Visible);
    static void Check(bool ok,string label) { if(!ok)throw new Exception(label); Console.WriteLine("PASS "+label); }
    static void Click(string name,int row,int column)
    {
        var grid=Find<DataGridView>(name);
        typeof(DataGridView).GetMethod("OnCellClick",BindingFlags.Instance|BindingFlags.NonPublic)
            .Invoke(grid,new object[]{new DataGridViewCellEventArgs(column,row)});
    }
    static void LoanClick(int row,int column=5,bool center=true)
    {
        var grid=Find<DataGridView>("currentLoans");
        var r=grid.GetCellDisplayRectangle(column,row,false);
        int x=r.Left+(center?r.Width/2:3),y=r.Top+r.Height/2;
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(DataGridView).GetMethod("OnMouseMove",flags).Invoke(grid,new object[]{new MouseEventArgs(MouseButtons.None,0,x,y,0)});
        if(column==0){
            grid.CurrentCell=grid[column,row];
            Check(grid.SelectedRows.Count==0,"no full row selection");
        }
        Click("currentLoans",row,column);
        typeof(DataGridView).GetMethod("OnMouseClick",flags).Invoke(grid,new object[]{new MouseEventArgs(MouseButtons.Left,1,x,y,0)});
        using(var bmp=new Bitmap(grid.Width,grid.Height))
        {
            grid.DrawToBitmap(bmp,grid.ClientRectangle);
            var hover=bmp.GetPixel(4,y);
            typeof(DataGridView).GetMethod("OnMouseLeave",flags).Invoke(grid,new object[]{EventArgs.Empty});
            grid.DrawToBitmap(bmp,grid.ClientRectangle);
            Check(hover.ToArgb()==Surface.Sand.ToArgb() && bmp.GetPixel(4,y).ToArgb()==Surface.Cream.ToArgb(),"hover clears after click");
        }
    }
    static void CheckOutline(string name)
    {
        var box=Find<TextBox>(name).Parent;
        int w=box.Width,h=box.Height;
        using(var image=new Bitmap(w,h))
        {
            box.DrawToBitmap(image,box.ClientRectangle);
            var edges=new[]{image.GetPixel(w/2,0),image.GetPixel(w/2,h-1),
                image.GetPixel(0,h/2),image.GetPixel(w-1,h/2)};
            Check(edges.All(c=>c.G<205 && c.R>c.G),name+" has four visible border edges");
        }
    }
    static void Shot(string name,int width=900,int height=740)
    {
        host.ClientSize=new Size(width,height);
        page.Dock=DockStyle.None;
        page.Size=new Size(width,height);
        Application.DoEvents();
        using(var bmp=new Bitmap(page.Width,page.Height))
        {
            page.DrawToBitmap(bmp,page.ClientRectangle);
            bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
        }
    }
    static void SaveDialog(Popup dialog,string name)
    {
        using(var image=new Bitmap(dialog.Width,dialog.Height)){
            dialog.DrawToBitmap(image,dialog.ClientRectangle);
            image.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
        }
    }
    static void CheckMemberForm()
    {
        using(var view=new Member()){
            view.Dock=DockStyle.Fill;
            host.Controls.Add(view);
            view.BringToFront();
            view.SetMembers(App.Member.Members());
            Application.DoEvents();
            T Get<T>(string name) where T:Control => view.Controls.Find(name,true).OfType<T>().First(c=>c.Visible);
            var type=Get<ComboBox>("memberTypeFilter");
            var box=Get<Panel>("searchBox");
            Check(type.Parent.Top==box.Top && type.Parent.Height==box.Height && type.Parent.Left-box.Right>=16,"member filter alignment");
            using(var image=new Bitmap(view.Width,view.Height)){
                view.DrawToBitmap(image,view.ClientRectangle);
                image.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"memberFilters.png"));
            }
            type.DroppedDown=true;
            Application.DoEvents();
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            var menu=(ToolStripDropDown)type.GetType().GetField("menu",flags).GetValue(type);
            var choices=menu.Controls.OfType<ListBox>().Single();
            choices.SelectedIndex=2;
            typeof(ListBox).GetMethod("OnKeyDown",flags).Invoke(choices,new object[]{new KeyEventArgs(Keys.Enter)});
            Check(Get<DataGridView>("directory").RowCount>0 && Get<DataGridView>("directory").Rows.Cast<DataGridViewRow>().All(r=>(string)r.Cells[2].Value=="Faculty"),"member type filter");
            Get<Button>("register").PerformClick();
            Get<Button>("saveLogin").PerformClick();
            var first=Get<TextBox>("firstName");
            var last=Get<TextBox>("lastName");
            Check(first.Visible && last.Visible,"blank registration stays open");
            Get<TextBox>("identifier").Text="123456";
            first.Text="Test";
            Get<Button>("saveLogin").PerformClick();
            Check(last.Focused,"missing last name receives focus");
            last.Text="Member";
            var entry=new MemberDetails();
            var form=Get<LibraryManagementSystem.UI.Pages.MemberPanels.MemberRegistrationView>("registration");
            Check(form.TryCopyTo(entry) && entry.FullName=="Test Member","corrected name accepted without middle name");
            using(var edit=new LibraryManagementSystem.UI.Pages.MemberPanels.EditMemberView()){
                edit.Display(App.Member.Members().First());
                var input=(TextBox)edit.Controls.Find("firstName",true).Single();
                input.Text=" ";
                Check(!edit.TryCopyTo(entry),"blank edited name blocked");
                input.Text="Updated";
                Check(edit.TryCopyTo(entry),"corrected edit accepted");
            }
        }
    }

    static void CheckProfile(string id,bool longDetails=false)
    {
        using(var view=new Member()){
            host.Controls.Add(view);
            var person=App.Member.Members().Single(m=>m.MemberId==id);
            if(longDetails){
                person.FullName="Maria Elena Santos De la Cruz";
                person.Email="maria.santos.123456.tc@university.example";
                person.Address="Unit 307, Building C, Riverside Residences, Phase 2, Block 14, Lot 22, Sampaguita Street, Barangay San Isidro, Davao City, Davao del Sur, Philippines";
                person.BorrowingHistory.Clear();
            }
            host.BeginInvoke(new Action(()=>{
                var profile=Application.OpenForms.OfType<Popup>().Last();
                SaveDialog(profile,longDetails?"longProfile":"profile"+id);
                if(longDetails){
                    var email=profile.Controls.Find("profileEmail",true).Single();
                    var address=profile.Controls.Find("profileAddress",true).Single();
                    var identity=profile.Controls.Find("profileIdentity",true).Single();
                    Check(identity.Top>=profile.Heading.Bottom+6 && email.Bottom<address.Top &&
                        email.Width>=email.PreferredSize.Width && address.Height>30 && address.Height>=address.GetPreferredSize(new Size(address.Width,0)).Height,
                        "member identity spacing and wrapped address");
                }
                var grid=(DataGridView)profile.Controls.Find("profileLoans",true).Single();
                var actions=profile.Body.Controls.OfType<FlowLayoutPanel>().Single();
                Check(actions.Controls.Count==2 && grid.Bottom<=actions.Top && (longDetails?grid.Rows.Count==0:grid.Rows.Count>0),"profile loans and footer");
                using(var image=new Bitmap(grid.Width,grid.Height)){
                    grid.DrawToBitmap(image,grid.ClientRectangle);
                    Check(image.GetPixel(5,grid.ColumnHeadersHeight+10).ToArgb()==Surface.Cream.ToArgb(),
                        "member profile has no selected row shading");
                }
                actions.Controls.OfType<Button>().Single(b=>b.Text=="Borrowing history").PerformClick();
                Check(grid.Columns[3].HeaderText=="Returned","history date header");
                profile.DialogResult=DialogResult.Cancel;
            }));
            typeof(Member).GetMethod("ShowProfile",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(view,new object[]{person});
        }
    }

    static void CheckNestedSlip(Popup receipt)
    {
        var button=receipt.Body.Controls.OfType<FlowLayoutPanel>()
            .SelectMany(row=>row.Controls.OfType<Button>()).Single(b=>b.Text=="View borrowing slip");
        bool hidden=false, nested=false, restored=false;
        host.BeginInvoke(new Action(()=>{
            var slip=Application.OpenForms.OfType<LibraryManagementSystem.UI.Dialogs.BorrowingSlip>().Single();
            var grid=(DataGridView)slip.Controls["receipt"];
            hidden=receipt.Opacity==0 && slip.Visible && slip.Owner==receipt && host.Visible &&
                receipt.Owner.Visible && receipt.Owner.Owner==host && grid.Rows.Count==2 &&
                grid.Rows[0].Cells[1].Value.ToString()!=grid.Rows[1].Cells[1].Value.ToString() &&
                grid.Height>=grid.ColumnHeadersHeight+grid.Rows[0].Height+grid.Rows[1].Height;
            using(var bmp=new Bitmap(slip.Width,slip.Height)){
                slip.DrawToBitmap(bmp,slip.ClientRectangle);
                bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"multiSlip.png"));
            }
            using(var child=new Form()){
                child.Shown+=(s,e)=>{
                    nested=slip.Opacity==0 && receipt.Opacity==0 && child.Owner==slip && host.Visible;
                    child.DialogResult=DialogResult.Cancel;
                };
                DialogBackdrop.Show(slip,child.ShowDialog);
            }
            restored=slip.Visible && slip.Opacity==1 && receipt.Opacity==0;
            slip.DialogResult=DialogResult.OK;
        }));
        button.PerformClick();
        Check(hidden && nested && restored && receipt.Visible && receipt.Opacity==1,"only the top dialog is visible and each parent returns");
    }

    static void Process(bool confirm)
    {
        bool opened=false,done=false;
        host.BeginInvoke(new Action(()=>{
            var popup=Application.OpenForms.OfType<Popup>().Last();
            SaveDialog(popup,popup.Text.Split(' ')[0]+"Review");
            opened=true;
            if(confirm)popup.FormClosed+=(s,e)=>host.BeginInvoke(new Action(()=>{
                var receipt=Application.OpenForms.OfType<Popup>().Last();
                SaveDialog(receipt,receipt.Text.Split(' ')[0]+"Receipt");
                Console.WriteLine(receipt.Text);
                if(receipt.Text=="Checkout complete")CheckNestedSlip(receipt);
                done=true;
                receipt.DialogResult=DialogResult.Cancel;
            }));
            popup.DialogResult=confirm?DialogResult.OK:DialogResult.Cancel;
        }));
        Find<Button>("processSelection").PerformClick();
        Check(opened && done==confirm,confirm?"review and receipt":"cancel review");
    }
    [STAThread] static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            App.Auth.Login("staff@library.test","Preview123!");
            using(host=new Form())
            using(page=new Circulation())
            {
                host.StartPosition=FormStartPosition.Manual;
                host.Location=new Point(-5000,-5000);
                host.ShowInTaskbar=false;
                host.ClientSize=new Size(900,740);
                host.Controls.Add(page);
                page.Dock=DockStyle.Fill;
                host.Show();
                CheckMemberForm();
                CheckProfile("146096",true);
                CheckProfile("146096");
                CheckProfile("146098");
                CheckProfile("146097");
                foreach(var title in new[]{"El Filibusterismo",new string('W',90)})
                using(var slip=new LibraryManagementSystem.UI.Dialogs.BorrowingSlip()){
                    slip.SetSlip("146096","ACC-00726",title,"2026-12-16","2026-12-30");
                    slip.Show(host);
                    Application.DoEvents();
                    var grid=(DataGridView)slip.Controls["receipt"];
                    Check((title.Length<40 || grid.Rows[0].Height>70) &&
                        grid.Rows[0].Height+grid.ColumnHeadersHeight<=grid.Height &&
                        grid.Bottom<slip.Controls["done"].Top && !slip.Controls.ContainsKey("printSlip") && slip.Controls["done"].Bottom<slip.Height,
                        "borrowing slip fits title and footer");
                    using(var bmp=new Bitmap(slip.Width,slip.Height)){
                        slip.DrawToBitmap(bmp,slip.ClientRectangle);
                        bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,title.Length>40?"longSlip.png":"slip.png"));
                    }
                    slip.Close();
                }
                using(var slip=new LibraryManagementSystem.UI.Dialogs.BorrowingSlip()){
                    slip.SetLoans(Enumerable.Range(1,30).Select(i=>new Loan{
                        Title="Title "+i,Card="146096",Accession="ACC-"+i,Today=DateTime.Today,Due=DateTime.Today.AddDays(14)
                    }).ToArray());
                    slip.Show(host);
                    Application.DoEvents();
                    var table=(DataGridView)slip.Controls["receipt"];
                    table.FirstDisplayedScrollingRowIndex=29;
                    Check(table.Rows[29].Displayed && slip.Height<=Screen.FromControl(host).WorkingArea.Height &&
                        table.Bottom<slip.Controls["done"].Top && !slip.Controls.ContainsKey("printSlip") && slip.Controls["done"].Bottom<slip.Height,
                        "large slip scrolls to last book with footer visible");
                    slip.Close();
                }
                Shot("empty",935,880);
                CheckOutline("copySearch");
                CheckOutline("borrowerId");
                var books=Find<DataGridView>("availableBooks");
                Check(!books.Columns[3].Visible,"no Add before borrower");
                Check(books.Rows.Cast<DataGridViewRow>().Count(r=>(string)r.Cells[0].Value=="Noli Me Tangere")==1,"one row per title");
                Find<TextBox>("copySearch").Text="ACC-00833";
                Check(books.Rows.Count==1 && (string)books.Rows[0].Cells[1].Value=="ACC-00833","search other copies");
                Find<TextBox>("copySearch").Clear();
                Check(Enumerable.Range(0,3).All(i=>Find<Label>("summary"+i).Text=="—"),"empty summary");
                var search=Find<TextBox>("borrowerId");
                search.Focus();
                search.Text="14609";
                var results=Find<ListBox>("borrowerMatches");
                Check(results.Items.Count>=3 && !books.Columns[3].Visible,"partial ID lists borrowers");
                Shot("borrowerSearch",935,880);
                search.Text="lOjA";
                Check(results.Items.Count==1 && ((MemberDetails)results.Items[0]).MemberId=="146096","live surname search");
                results.Focus();
                Application.DoEvents();
                Check(results.Visible,"dropdown remains visible during mouse selection");
                typeof(ListBox).GetMethod("OnMouseClick",BindingFlags.Instance|BindingFlags.NonPublic)
                    .Invoke(results,new object[]{new MouseEventArgs(MouseButtons.Left,1,20,15,0)});
                Check(search.Text=="146096" && !results.Visible && books.Columns[3].Visible,"mouse selects eligible borrower");
                search.Focus();
                search.Text="Shawn";
                Check(!books.Columns[3].Visible && results.Visible,"editing resets previous borrower");
                foreach(var key in new[]{Keys.Down,Keys.Enter})
                    typeof(TextBox).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic)
                        .Invoke(search,new object[]{new KeyEventArgs(key)});
                Check(search.Text=="146098" && !results.Visible,"keyboard chooses another borrower");
                Find<TextBox>("borrowerId").Text="999999";
                Check(!books.Columns[3].Visible,"unknown borrower");
                Find<TextBox>("borrowerId").Clear();
                host.FormBorderStyle=FormBorderStyle.None;
                host.MaximumSize=new Size(2000,1300);
                Shot("largeEmpty",1648,1033);
                CheckOutline("copySearch");
                CheckOutline("borrowerId");
                Check(Find<Label>("summary2").Bottom<=Find<Label>("summary2").Parent.Height,"remaining limit fits");
                Check(page.ClientSize==new Size(1648,1033),"large checkout at 1648 x 1033");
                Shot("compactEmpty",620,625);
                Find<TextBox>("borrowerId").Text="146096";
                Check(books.Columns[3].Visible,"eligible borrower can add");
                var add=books.GetCellDisplayRectangle(3,0,false);
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                books.CurrentCell=books[3,0];
                typeof(DataGridView).GetMethod("OnMouseMove",flags).Invoke(books,new object[]{
                    new MouseEventArgs(MouseButtons.None,0,add.Left+add.Width/2,add.Top+add.Height/2,0)});
                using(var image=new Bitmap(books.Width,books.Height)){
                    books.DrawToBitmap(image,books.ClientRectangle);
                    Check(image.GetPixel(4,add.Top+5).ToArgb()==Surface.Sand.ToArgb(),"hover over Add shades book row");
                    Click("availableBooks",0,3);
                    books.CurrentCell=books[0,0];
                    typeof(DataGridView).GetMethod("OnMouseLeave",flags).Invoke(books,new object[]{EventArgs.Empty});
                    books.DrawToBitmap(image,books.ClientRectangle);
                    Check(image.GetPixel(4,add.Top+5).ToArgb()==Surface.Cream.ToArgb(),"no lingering highlight after Add");
                }
                Click("availableBooks",1,3);
                Click("borrowingCart",0,1);
                Click("availableBooks",0,3);
                Shot("cart");
                Shot("small",620,625);
                Shot("wide",1500,930);
                Shot("cart2");
                Check(Find<Button>("processSelection").Text=="Check out 2 books","cart count");
                Process(false);
                Check(App.Circulation.OpenLoans("146096","").Count==2,"cancellation preserved loans");
                Process(true);
                Check(App.Circulation.OpenLoans("146096","").Count==4,"multi checkout");
                Find<Button>("renew").PerformClick();
                Find<TextBox>("loanSearch").Text="146098";
                Find<Button>("backToMembers").PerformClick();
                var renewMembers=Find<DataGridView>("matchingMembers");
                Check(Find<TextBox>("loanSearch").Text=="" && renewMembers.RowCount>1 &&
                    !Find<Button>("processSelection").Enabled,"Renew Back restores member list");
                Click("matchingMembers",renewMembers.Rows.Cast<DataGridViewRow>().First(r=>(string)r.Cells[0].Value=="146096").Index,0);
                Check(Find<Button>("backToMembers").Visible && Find<TextBox>("loanSearch").Text=="146096" &&
                    Find<DataGridView>("currentLoans").RowCount==4,"Renew shows the newly selected member's loans");
                LoanClick(0,0);
                LoanClick(0,5,false);
                Check(!Find<Button>("processSelection").Enabled,"Renew ignores row and padding clicks");
                LoanClick(0);
                LoanClick(0,2);
                Check((bool)Find<DataGridView>("currentLoans")[5,0].Value,"Renew stays checked after date click");
                LoanClick(1);
                Shot("renew");
                CheckOutline("loanSearch");
                Process(true);
                Check(App.Circulation.OpenLoans("146096","").Count(l=>l.Renewals==1)==2,"multi renewal");
                Find<Button>("returns").PerformClick();
                Find<TextBox>("loanSearch").Text="146096";
                var back=Find<Button>("backToMembers");
                back.PerformClick();
                var members=Find<DataGridView>("matchingMembers");
                Check(!back.Visible && members.RowCount>1 && Find<TextBox>("loanSearch").Text=="" &&
                    !Find<Button>("processSelection").Enabled && App.Circulation.OpenLoans("146096","").Count==4,
                    "Back restores member list without returning loans");
                Click("matchingMembers",members.Rows.Cast<DataGridViewRow>().First(r=>(string)r.Cells[0].Value=="146096").Index,0);
                Check(back.Visible,"Back reappears after selecting member");
                var loans=Find<DataGridView>("currentLoans");
                LoanClick(0,0);
                Check(!(bool)loans[5,0].Value,"title click ignored");
                LoanClick(0,5,false);
                Check(!(bool)loans[5,0].Value,"checkbox padding ignored");
                LoanClick(0);
                Check((bool)loans[5,0].Value,"checkbox selected");
                LoanClick(0);
                Check(!(bool)loans[5,0].Value,"checkbox cleared");
                LoanClick(0);
                LoanClick(1);
                Shot("returns",620,625);
                CheckOutline("loanSearch");
                Check(Find<DataGridView>("currentLoans").Columns[5].Displayed,"selection visible");
                Process(true);
                Check(App.Circulation.OpenLoans("146096","").Count==2,"multi return");
                Find<TextBox>("loanSearch").Text="146097";
                LoanClick(0);
                Shot("overdue");
                Process(true);
                Check(App.Fine.Charges().Any(c=>c.Balance==20m),"overdue fine");
                Find<Button>("reservationsTab").PerformClick();
                Shot("queueWide",1648,940);
                var policy=Find<Label>("pickupPolicy");
                Check(policy.Width>=policy.PreferredWidth && !page.Controls.Find("processSelection",true)[0].Visible,"pickup label fits and checkout action hidden");
                Shot("queue",620,625);
                Check(policy.Width>=policy.PreferredWidth,"compact pickup label fits");
                Check(Find<Button>("checkout").Bottom<Find<DataGridView>("reservationQueues").Parent.Top,"tabs above queue");
                Find<Button>("checkout").PerformClick();
                Find<TextBox>("borrowerId").Text="146097";
                Check(!Find<Button>("processSelection").Enabled,"outstanding fine blocks checkout");
                Find<TextBox>("copySearch").Text="ACC-00831";
                Check(Find<DataGridView>("availableBooks").Rows.Count==1,"accession search");
                var service=App.Circulation;
                bool failed=false;
                try{service.IssueCart("146096",new[]{"ACC-00831","ACC-00725"},DateTime.Today.AddDays(14));}
                catch(LibraryException){failed=true;}
                Check(failed && service.OpenLoans("146096","").Count==2,"rollback on invalid second copy");
            }
            return 0;
        }
        catch(Exception error){ Console.WriteLine(error);return 1; }
    }
}
