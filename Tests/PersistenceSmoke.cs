using System;
using System.Linq;
using System.Data;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using MySql.Data.MySqlClient;

// Runs in two processes against a disposable v2 database. Never use the installed settings.
static class PersistenceSmoke
{
    const string admin="s.ochavillo.146096.tc@umindanao.edu.ph";
    const string email="a.member.200001.tc@umindanao.edu.ph";
    static void Check(bool ok,string message){
        if(!ok)throw new Exception(message);
        Console.WriteLine("PASS "+message);
    }
    static void Rejected(Action action,string label){
        try{action();}catch(LibraryException e){if(e.InnerException!=null)throw;Check(true,label);return;}
        throw new Exception("Expected rejection: "+label);
    }
    static CatalogTitle Book()=>App.Catalog.Catalog().Single(t=>t.Title=="Database test");
    static FineCharge[] Charges()=>App.Fine.Charges().Where(c=>c.MemberId=="146099").ToArray();
    static void Write()
    {
        var a=App.Administration;
        a.SaveEmployee(0,"220001","desk@umindanao.edu.ph","Alex","B","Desk","Library Staff","Active","TestPassword123!");
        var employee=a.Accounts().AsEnumerable().Single(r=>Equals(r["um_id"],"220001"));
        a.SaveEmployee((int)employee[0],"220001","desk@umindanao.edu.ph","Alex","C","Desk","Library Staff","Inactive",null);
        a.SavePolicy("Student",new[]{"5","14","2","5","500","Yes","0","2"});
        var m=new MemberDetails {MemberId="200001",FullName="A Member",MemberType="Student",Email=email,
            Registered=DateTime.Today.ToString("yyyy-MM-dd"),Expires=DateTime.Today.AddYears(1).ToString("yyyy-MM-dd")};
        string temp=App.Member.SaveMember(m);
        var beforeMembers=App.Member.Members().Count;
        var beforeAccounts=a.Accounts().Rows.Count;
        void Duplicate(string schoolId,string address,string expected)
        {
            var draft=new MemberDetails { MemberId=schoolId, Email=address, FullName="Another Member",
                MemberType="Student", Registered=m.Registered, Expires=m.Expires };
            var result=App.Member.TrySaveMember(draft);
            Check(draft.Id==0 && result.Password==null && result.Warning!=null &&
                result.Warning.Contains(expected),"registration warning for "+expected);
        }
        Duplicate("200002",email.ToUpperInvariant(),"email address");
        Duplicate("200001","other@umindanao.edu.ph","school ID");
        Duplicate("200001",email,"school ID and email");
        Duplicate("220001","other@umindanao.edu.ph","school ID");
        Duplicate("200002","desk@umindanao.edu.ph","email address");
        Check(App.Member.Members().Count==beforeMembers && a.Accounts().Rows.Count==beforeAccounts,
            "duplicates create no records");
        m.Status="Active";
        m.Email="desk@umindanao.edu.ph";
        Check(App.Member.TrySaveMember(m).Warning!=null && App.Member.Members().Single(x=>x.Id==m.Id).Email==email,
            "duplicate edit leaves existing member unchanged");
        m.Email=email;
        m.Address="Davao";m.Status="Active";
        App.Member.SaveMember(m);
        Check(App.Member.Members().Any(p=>p.Address=="Davao"),"member update");
        var book=new CatalogTitle{Title="Initial",Category="Fiction",Author="A Writer; B Writer",ResourceType="Book",Publisher="Press"};
        int id=App.Catalog.SaveCatalogEntry(book,2);
        book.Id=id;book.Title="Database test";
        App.Catalog.SaveCatalogEntry(book,1);
        var copies=Book().Copies;
        Check(copies.Count==3 && copies.All(c=>c.Status=="Pending verification"),"catalog and pending copies");
        App.Catalog.WithdrawCopies(id,new[]{copies[1].CopyId,copies[2].CopyId},"Damaged");
        var code=copies[0].Accession;
        App.Catalog.Verify(code,"D8","Available");
        App.Catalog.Archive(id,true);
        Check(Book().Archived,"archived");
        App.Catalog.Archive(id,false);
        var circ=App.Circulation;
        Rejected(()=>circ.IssueCart("200001",new[]{code,code},DateTime.Today.AddDays(14)),"batch rejection");
        Check(!circ.OpenLoans("200001",null).Any(),"rollback");
        var loan=circ.Checkout("200001",code,true);
        Rejected(()=>App.Catalog.WithdrawCopies(id,new[]{copies[0].CopyId},"Reason"),"borrowed withdrawal blocked");
        circ.Renew(loan);
        Rejected(()=>circ.Renew(loan),"stale renewal");
        Check(circ.OpenLoans("200001",null).Single().Renewals==1,"renewal");
        var fine=circ.Return(circ.OpenLoans("146099",null).Single());
        Check(fine!=null && Charges().Length==2,"late return");
        var stale=Charges();
        App.Fine.AdjustTotal("146099",stale,22,"Test adjustment");
        Rejected(()=>App.Fine.Settle("146099",stale,100),"stale payment blocked");
        App.Fine.AdjustTotal("146099",Charges(),24,"Correction");
        var items=Charges();
        Check(items.Sum(c=>c.Balance)==24m,"signed adjustments");
        App.Fine.Settle("146099",items,50);
        Rejected(()=>App.Fine.Settle("146099",items,50),"double payment blocked");
        circ.MarkRead(circ.Notifications());
        Check(!circ.Notifications().Any(n=>n.Unread),"notification read");
        Check(App.Auth.Login(email,temp).Temporary,"new login");
        App.Auth.ChangePassword("MemberPass123!");
        circ.Reserve(3);
        circ.CancelReservation((int)circ.Reservations().Rows[0]["reservation_id"]);
        circ.Reserve(3);
        Check(circ.Reservations().Rows.Count==2,"reservation and cancellation");
        Check(App.Auth.Login(admin,"Preview123!")!=null,"admin sign in");
        circ.Return(circ.OpenLoans(null,"ACC-00913").Single());
        Check(circ.ReservationQueue().AsEnumerable().Any(r=>Equals(r["card_number"],"200001") &&
            Equals(r["accession"],"ACC-00913") && (DateTime)r["pickup_by"]>DateTime.Now.AddHours(47)),"automatic hold");
    }
    static void Read()
    {
        Check(App.Administration.Accounts().AsEnumerable().Any(r=>Equals(r["um_id"],"220001") && Equals(r["status"],"Inactive")),"employee restart");
        Check((int)App.Administration.Policy("Student").Rows[0]["pickup_days"]==2,"policy restart");
        var book=Book();
        Check(book.Author=="A Writer; B Writer" && book.Copies.Count(c=>c.Status=="Withdrawn")==2 &&
            book.Copies.Any(c=>c.Status=="Borrowed" && c.Verified.HasValue && c.Shelf=="D8"),"inventory restart");
        Check(Charges().Length==0,"payment restart");
        var db=new Repository();
        int mark=(int)db.Borrower("146099")[0];
        var payment=db.Activity(mark).Payments.Rows[0];
        Check((decimal)payment["amount"]==24m && (decimal)payment["cash_received"]==50m,"receipt restart");
        foreach(string report in ReportRows.Headers.Keys)App.Report.ReadPreview(report,DateTime.Today.AddYears(-2),DateTime.Today);
        Check(App.Auth.Login(email,"MemberPass123!")!=null,"password restart");
        var activity=App.Circulation.MyActivity();
        Check(activity.Reservations.Rows.Count==2 && activity.Loans.Rows.Count==1,"loan and reservation restart");
        Rejected(()=>App.Administration.Accounts(),"role restriction");
    }
    static int Main(string[] args)
    {
        try{
            var settings=new MySqlConnectionStringBuilder(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")??"");
            if(settings.Server!="127.0.0.1" || !settings.Database.StartsWith("lms_test_") || settings.Port==3306)
                throw new Exception("Disposable instance required.");
            Check(App.Auth.Login(admin,"Preview123!")!=null,"admin");
            bool write=args[0]=="write";
            if(args.Length>1 && !string.IsNullOrWhiteSpace(args[1]))
            {
                var titles=CatalogImport.Read(args[1]);
                if(write)App.Catalog.SaveTitles(titles);
                var saved=App.Catalog.Catalog();
                foreach(var row in titles)
                {
                    var book=saved.Single(t=>t.Title==row.Title && t.ISBN==(row.ISBN??""));
                    if(book.Author!=row.Author || book.Category!=row.Category || book.ResourceType!=row.ResourceType ||
                        book.CallNumber!=(row.CallNumber??"") || book.Publisher!=(row.Publisher??"") ||
                        book.PublicationYear!=(row.PublicationYear??"") || book.Copies.Count!=row.ImportedCopies ||
                        book.Copies.Any(c=>c.Status!="Pending verification"))
                        throw new Exception("Import mismatch: "+row.Title);
                }
                Check(saved.SelectMany(t=>t.Copies).Select(c=>c.Accession).Distinct().Count()==saved.Sum(t=>t.Copies.Count),
                    (write?"Import":"Restart")+" with "+titles.Count+" titles and "+titles.Sum(t=>t.ImportedCopies)+" copies");
            }
            if(write)Write();else Read();
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
