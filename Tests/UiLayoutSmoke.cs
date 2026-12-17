using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using LibraryManagementSystem.UI;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.Models;
static class UiLayoutSmoke
{
 static object Get(object o,string n)=>o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(o);
 static void Call(object o,string n,params object[] args)=>o.GetType().GetMethod(n,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,args);
 static int violations;
 static bool HasButton(Control parent,string caption) =>
  parent.Controls.Cast<Control>().Any(c=>c.Visible && ((c is Button && c.Text==caption)||HasButton(c,caption)));
 static void InspectModal(Form host,string name,Action open){
  bool found=false;
  host.BeginInvoke(new Action(()=>{
   var popup=Application.OpenForms.OfType<Popup>().LastOrDefault();
   if(popup==null)return;
   try{
    Check(popup);
    if((name=="onloan"||name=="available") && HasButton(popup,"Reserve")!=(name=="onloan"))
     throw new Exception("Unexpected reservation action in "+name);
    var close=popup.Controls.Find("close",true).OfType<Button>().Single();
    if(!close.Visible||close.Image==null||close.Image.Width<8)throw new Exception("Missing close icon in "+name);
    using(var bmp=new Bitmap(popup.Width,popup.Height)){
     popup.DrawToBitmap(bmp,popup.ClientRectangle);
     bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+".png"));
    }
    found=true;
   }finally{popup.DialogResult=DialogResult.Cancel;}
  }));
  open();
  if(!found)throw new Exception("Missing modal "+name);
  Console.WriteLine("PASS "+name);
 }
 static void Check(Control parent){
  foreach(Control c in parent.Controls){
   if(!c.Visible)continue;
   if((c is Button||c is Label||c is TextBox||c is ComboBox||c is DataGridView) && (c.Right>parent.ClientSize.Width+2||c.Bottom>parent.ClientSize.Height+2||c.Left<0||c.Top<0))
    {violations++;Console.WriteLine("Bounds: "+parent.Name+" "+parent.ClientSize+" "+c.Name+" "+c.Bounds);}
   Check(c);
  }
 }
 [STAThread] static int Main(){
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
  try{
   Environment.SetEnvironmentVariable("LIBRARY_MYSQL","InvalidFixtureOption=true");
   if(LibraryManagementSystem.Services.App.Auth.Login("librarian@library.test","Preview123!")==null)
    throw new Exception("Fixture librarian login failed.");
   using(var form=new MainForm()){
    form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-5000,-5000);
    form.Show();Application.DoEvents();
    var member=new MemberDetails{MemberId="146096",FullName="Joe Loja",MemberType="Student",Status="Active",Email="joe@example.org"};
    var title=new CatalogTitle{Title="The Woman Who Had Two Novels",Category="Fiction",Author="Nick Joaquin"};
    title.Copies.Add(new CatalogCopy{Accession="ACC-00386",Shelf="C3",Status="Available"});
    var account=new MyAccount{Dock=DockStyle.Fill,Visible=false};((Control)Get(form,"pageHost")).Controls.Add(account);
    foreach(string name in new[]{"dashboard","members","registration","editor","catalog","inventory","circulation","reports","administration","fines","account","history","reservations","membercatalog"}){
     var page=name=="registration"||name=="editor"?(Control)Get(form,"members"):new[]{"account","history","reservations","membercatalog"}.Contains(name)?account:(Control)Get(form,name);
     Call(form,"ShowPage",page);
     if(name=="members")((Member)page).SetMembers(new[]{member});
     if(name=="registration"||name=="editor"){var view=Get(page,name);Call(view,"Display",member);Call(page,"ShowPanel",view,name=="editor"?"Edit member":"Register member");}
     if(name=="inventory")((Inventory)page).SetTitles(new[]{title});
     if(name=="catalog")((Catalog)page).SetTitles(new[]{title});
     if(page==account){
      if(name=="account"){
       LibraryManagementSystem.Services.App.Auth.Logout();
       if(LibraryManagementSystem.Services.App.Auth.Login("member@library.test","Preview123!")==null)
        throw new Exception("Fixture member login failed.");
      }
      Call(account,"ShowMemberTab",name=="account"?0:name=="history"?1:name=="reservations"?2:4);
     }
     if(name=="members"){
      member.BorrowingHistory.Add(new MemberLoan{Title=title.Title,Accession="ACC-00386",DueDate="2026-12-25 (open)",CheckedOut="2026-12-11"});
      InspectModal(form,"profile",()=>Call(page,"ShowProfile",member));
      InspectModal(form,"editmember",()=>Call(page,"EditProfile",form));
     }
     if(name=="inventory"){
      var copy=title.Copies[0];
      InspectModal(form,"checkcopy",()=>Call(page,"CheckCopy",copy));
      if(copy.Status!="Available"||copy.Shelf!="C3")throw new Exception("Copy mutated on cancel");
     }
     if(name=="catalog"){
      InspectModal(form,"newtitle",()=>Call(page,"StartNewTitle"));
     }
     if(name=="membercatalog"){
      InspectModal(form,"available",()=>Call(account,"TitlePopup",title));
      title.Copies[0].Status="Borrowed";
      InspectModal(form,"onloan",()=>Call(account,"TitlePopup",title));
      title.Copies[0].Status="Available";
     }
     foreach(var size in new[]{new Size(920,685),new Size(1440,1024),new Size(1080,768)}){
      form.Size=size;Application.DoEvents();
      Console.WriteLine(name+" "+size.Width+" "+page.Size);Check(page);
      using(var bitmap=new Bitmap(page.Width,page.Height)){
       page.DrawToBitmap(bitmap,page.ClientRectangle);
       bitmap.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name+size.Width+".png"));
      }
     }
    }
   }
   Console.WriteLine("Bounds violations "+violations);return violations==0?0:1;
  }catch(Exception e){Console.WriteLine(e);return 1;}
 }
}