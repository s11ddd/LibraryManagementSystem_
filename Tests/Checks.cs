using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

class Checks
{
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    static void Reject(Action action, string name)
    {
        try { action(); }
        catch (LibraryException ex) when (ex.InnerException == null || ex.Message.Contains("already exists"))
        { Check(true, name); return; }
        throw new Exception(name);
    }

    static void Main()
    {
        var auth = App.Auth;
        var key = Guid.NewGuid().ToString("N").Substring(0, 8);
        const string pw = "Library123!";
        Check(auth.Login("staff@library.test", "wrong") == null, "invalid password");
        Check(auth.Login("librarian@library.test", pw).Role == "Librarian", "login");
        Check(App.Administration.Accounts().Rows.Count >= 5 && App.Administration.Policy("Student").Rows.Count == 1, "accounts and policy");
        var m = new MemberDetails
        {
            MemberId = key,
            FullName = "Test",
            MemberType = "Student",
            Email = key + "@library.test",
            Registered = "2026-01-01",
            Expires = "2099-01-01"
        };
        var temp = App.Member.SaveMember(m);
        m.FullName = "Renamed";
        m.Status = "Active";
        App.Member.SaveMember(m);
        Check(App.Member.Members().Single(x => x.MemberId == key).FullName == "Renamed", "edit member");
        Check(App.Member.Members().Any(x => x.MemberId == key), "registration");
        Check(auth.Login(m.Email, temp).Temporary, "temporary login");
        Reject(() => App.Member.Members(), "temporary user denied");
        auth.ChangePassword("newPassword!" + key);
        Check(auth.Login(m.Email, temp) == null, "temporary password retired");
        Check(!auth.Login(m.Email, "newPassword!" + key).Temporary, "new password login");
        Reject(() => App.Administration.Accounts(), "member denied administration");
        auth.Logout();
        Reject(() => App.Member.Members(), "sign out");
        auth.Login("staff@library.test", pw);
        var csv = System.IO.Path.Combine(System.IO.Path.GetTempPath(), key + ".csv");
        var excel = System.IO.Path.ChangeExtension(csv, "xlsx");
        try
        {
            System.IO.File.WriteAllText(csv, "Title,Author,Category,ResourceType\n\"Test, Book\",Someone,Fiction,Book");
            Check(CatalogImport.Read(csv).Single().Title == "Test, Book", "quoted CSV");
            System.IO.File.WriteAllText(csv, "Title,Author,Category,ResourceType\nBad,,Fiction,Book");
            Reject(() => CatalogImport.Read(csv), "invalid import");
            using (var stream = System.IO.File.Create(excel))
            using (var zip = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Create))
            using (var writer = new System.IO.StreamWriter(zip.CreateEntry("xl/worksheets/sheet1.xml").Open()))
            {
                writer.Write("<worksheet xmlns='http://schemas.openxmlformats.org/spreadsheetml/2006/main'><sheetData>");
                int number = 0;
                foreach (var line in new[] { "Title,Author,Category,ResourceType", "Excel,Writer,Fiction,Book" })
                {
                    number++;
                    writer.Write("<row>");
                    char col = 'A';
                    foreach (var value in line.Split(','))
                        writer.Write($"<c r='{col++}{number}' t='inlineStr'><is><t>{value}</t></is></c>");
                    writer.Write("</row>");
                }
                writer.Write("</sheetData></worksheet>");
            }
            Check(CatalogImport.Read(excel).Single().Title == "Excel", "XLSX inline cells");
        }
        finally { System.IO.File.Delete(csv); System.IO.File.Delete(excel); }
        Reject(() => App.Administration.Accounts(), "staff denied administration");
        var t = new CatalogTitle { Title = key, Author = "One; Two", Category = "Fiction", ResourceType = "Book", Publisher = "Demo" };
        t.Copies.Add(new CatalogCopy { Accession = key, Shelf = "A", Status = "Available" });
        App.Catalog.SaveTitles(new[] { t });
        t = App.Catalog.Catalog().Single(x => x.Title == key);
        Check(t.Author == "One; Two", "title and credits");
        t.Pages = "200";
        App.Catalog.SaveTitles(new[] { t });
        App.Catalog.Verify(key, "B", "Available");
        Check(App.Catalog.Catalog().Single(x => x.Id == t.Id).Copies.Single().Shelf == "B", "inventory");
        App.Catalog.Archive(t.Id, true);
        Check(App.Catalog.Catalog().Single(x => x.Id == t.Id).Archived, "archive");
        App.Catalog.Archive(t.Id, false);
        Reject(() => App.Catalog.Archive(1, true), "active loan archive");
        Reject(() => App.Catalog.Verify("ACC-001", "B", "Available"), "borrowed inventory");
        var bad = new CatalogTitle { Title = "rollback" + key, Author = "One", Category = "Fiction", ResourceType = "Book" };
        bad.Copies.Add(new CatalogCopy { Accession = key, Shelf = "A", Status = "Available" });
        Reject(() => App.Catalog.SaveTitles(new[] { bad }), "duplicate copy");
        Check(!App.Catalog.Catalog().Any(x => x.Title == bad.Title), "rollback");
        Reject(() => App.Circulation.Checkout("M-1180", key, true), "overdue member");
        int issued = 0;
        System.Threading.Tasks.Parallel.For(0, 2, i =>
        {
            try { App.Circulation.Checkout("M-1201", key, true); System.Threading.Interlocked.Increment(ref issued); }
            catch (LibraryException e) when (e.Message.Contains("unavailable")) { }
        });
        Check(issued == 1, "simultaneous checkout");
        Reject(() => App.Circulation.Checkout("M-1042", key, true), "duplicate loan");
        var loan = App.Circulation.OpenLoans("", key).Single();
        App.Circulation.Renew(loan);
        Reject(() => App.Circulation.Renew(loan), "stale renewal");
        loan = App.Circulation.OpenLoans("", key).Single();
        Check(loan.Renewals == 1, "renewal");
        auth.Login("member@library.test", pw);
        Reject(() => App.Circulation.Renew(loan), "member renewal");
        App.Circulation.Reserve(t.Id);
        Reject(() => App.Circulation.Reserve(t.Id), "duplicate reservation");
        Check(App.Circulation.Reservations().AsEnumerable().Any(x => (int)x["title_id"] == t.Id), "reservation");
        auth.Login("staff@library.test", pw);
        Reject(() => App.Circulation.Renew(loan), "reserved renewal");
        Check(App.Circulation.Return(loan) == null, "on-time return");
        Reject(() => App.Circulation.Return(loan), "duplicate return");
        Reject(() => App.Circulation.Checkout("M-1201", key, true), "reservation queue");
        App.Circulation.Checkout("M-1042", key, true);
        App.Circulation.Return(App.Circulation.OpenLoans("", key).Single());
        App.Circulation.Checkout("M-1201", key, true);
        loan = App.Circulation.OpenLoans("", key).Single();
        App.Circulation.Renew(loan);
        loan = App.Circulation.OpenLoans("", key).Single();
        App.Circulation.Renew(loan);
        App.Circulation.Renew(App.Circulation.OpenLoans("", key).Single());
        loan = App.Circulation.OpenLoans("", key).Single();
        Reject(() => App.Circulation.Renew(loan), "renewal limit");
        App.Circulation.Return(loan);
        Check(App.Circulation.OpenLoans("M-1180", "ACC-004").Single().Fine > 0, "overdue assessment");
        Reject(() => App.Report.Totals(), "staff reports");
        var charge = App.Circulation.Return(App.Circulation.OpenLoans("M-1180", "ACC-004").Single());
        Check(charge.Balance > 0, "return creates fine");
        Reject(() => App.Fine.Pay(charge.Id, 0, "Cash"), "zero payment");
        Reject(() => App.Fine.Pay(charge.Id, charge.Balance + 1, "Cash"), "overpayment");
        Check(App.Fine.Pay(charge.Id, 1, "Cash").StartsWith("P-"), "partial payment");
        Reject(() => App.Fine.Waive(charge.Id, 1, "test"), "staff waiver");
        auth.Login("librarian@library.test", pw);
        App.Fine.Waive(charge.Id, 1, "test");
        Check(App.Fine.Charges().Single(c => c.Id == charge.Id).Balance == charge.Balance - 2, "adjustment");
        App.Fine.Pay(charge.Id, charge.Balance - 2, "Cash");
        Check(!App.Fine.Charges().Any(c => c.Id == charge.Id), "full payment");
        Check(App.Report.Totals().Length == 7, "dashboard");
        foreach (var report in new[] { "Overdue loans", "Active members", "Stock by status", "Library usage" })
            Check(App.Report.Generate(report, null, null, null, null).Columns.Count == 3, report);
        Reject(() => App.Report.Generate("Library usage", null, null, "invalid", null), "date validation");
        App.Administration.SavePolicy(key, new[] { "3", "10", "1", "2", "30", "Yes", "0" });
        Check((int)App.Administration.Policy(key).Rows[0][1] == 10, "save policy");
        App.Administration.SaveAccount(0, key, "Library Staff", "Active", pw);
        int id = (int)App.Administration.Accounts().AsEnumerable().Single(r => (string)r[1] == key)[0];
        App.Administration.SaveAccount(id, key, "Librarian", "Inactive");
        Check(auth.Login(key, pw) == null, "disabled login");
        auth.Login("member@library.test", pw);
        Check(App.Member.MyLoans().AsEnumerable().All(r => (int)r["member_id"] == 1) && App.Fine.Charges().All(c => c.MemberId == "M-1042"), "member scope");
    }
}
