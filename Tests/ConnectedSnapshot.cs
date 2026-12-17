using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Data;

static class ConnectedSnapshot
{
    static void Check(bool ok,string field)
    {
        if(!ok)throw new Exception("Unexpected "+field);
    }
    static int Main(string[] args)
    {
        try
        {
            // Use the real Preview read path. No password changes or application writes.
            var db=new Repository();
            Console.WriteLine("Pickup period column: "+db.SupportsPickupPeriod);
            if(args.Contains("--directory"))
                foreach(DataRow r in db.Accounts().Rows)
                    Console.WriteLine("{0} {1} {2}",r["role"],r["login_email"],r["status"]);
            db.Allocate(DateTime.Now);
            var members=db.Members().AsEnumerable().ToArray();
            var titles=db.Catalog(false);
            var copies=titles.SelectMany(t=>t.Copies).ToList();
            var charges=db.Charges(0);
            var loans=db.OpenLoans(null,null);
            Console.WriteLine("Accounts {0}, members {1}, titles {2}, copies {3}, open loans {4}, outstanding {5}",
                db.Accounts().Rows.Count,members.Length,titles.Count,copies.Count,loans.Rows.Count,charges.Sum(c=>c.Balance));
            foreach(var person in members)db.Activity((int)person["member_id"]);
            foreach(var report in LibraryManagementSystem.Services.ReportRows.Headers.Keys)
                db.ReadReport(report,DateTime.Today.AddYears(-2),DateTime.Today);
            Console.WriteLine("PASS member histories and reports");
            if(!args.Contains("--fresh-seed"))return 0;
            Check(members.Length==6 && db.Accounts().Rows.Count==8,"directory");
            Check(titles.Count==8 && copies.Count==16 && copies.Count(c=>c.Status=="Borrowed")==7,"catalog");
            Check(loans.Rows.Count==7 && db.Queue().Rows.Count==1,"circulation");
            Check(charges.Count==3 && charges.Sum(c=>c.Balance)==125m,"balance");
            Check(charges.Single(c=>c.MemberId=="146099").DaysOverdue==6,"Mark overdue days");
            Check(charges.Single(c=>c.MemberId=="146100").DaysOverdue==9,"Nikki overdue days");
            var joe=db.Activity((int)members.Single(r=>r["card_number"].ToString()=="146101")["member_id"]);
            Check(joe.Payments.Rows.Count==1 && (decimal)joe.Payments.Rows[0]["amount"]==30m &&
                (decimal)joe.Payments.Rows[0]["remaining"]==0m && joe.Fines.Rows.Count==2,"paid receipt");
            Console.WriteLine("PASS connected Preview");
            return 0;
        }catch(Exception ex){
            Console.WriteLine(ex.GetBaseException().Message);
            Console.WriteLine(ex.GetBaseException().StackTrace);
            return 1;
        }
    }
}
