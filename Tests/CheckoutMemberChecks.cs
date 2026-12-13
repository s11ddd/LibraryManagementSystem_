using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages.CirculationPanels;
using MySql.Data.MySqlClient;

internal static class CheckoutMemberChecks
{
    private static readonly string Key = Guid.NewGuid().ToString("N").Substring(0, 8);
    private static int passed;

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS " + label);
        passed++;
    }

    private static object Field(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner);

    private static void Raise(Control control, string name, EventArgs args) =>
        typeof(Control).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(control, new object[] { args });

    private static object Scalar(string sql, params object[] values)
    {
        using (var connection = new MySqlConnection(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")))
        using (var command = new MySqlCommand(sql, connection))
        {
            for (int i = 0; i < values.Length; i++) command.Parameters.AddWithValue("@p" + i, values[i]);
            connection.Open();
            return command.ExecuteScalar();
        }
    }

    private static void Execute(string sql, params object[] values)
    {
        using (var connection = new MySqlConnection(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")))
        using (var command = new MySqlCommand(sql, connection))
        {
            for (int i = 0; i < values.Length; i++) command.Parameters.AddWithValue("@p" + i, values[i]);
            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    private static int Loans() => Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Loan"));

    private static MemberDetails NewMember(string suffix, string type = "Student", string status = "Active",
        DateTime? expires = null)
    {
        var member = new MemberDetails {
            MemberId = "M-CO-" + Key + suffix, FullName = "Checkout " + suffix,
            MemberType = type, Status = status, Email = "checkout-" + Key + suffix + "@library.test",
            Registered = DateTime.Today.AddYears(-1).ToString("yyyy-MM-dd"),
            Expires = (expires ?? DateTime.Today.AddYears(1)).ToString("yyyy-MM-dd")
        };
        App.Member.SaveMember(member);
        return member;
    }

    private static string NewCopy(string suffix)
    {
        var title = new CatalogTitle {
            Title = "Checkout " + Key + suffix, Author = "Test", Category = "Test", ResourceType = "Book"
        };
        string accession = "CO-" + Key + suffix;
        title.Copies.Add(new CatalogCopy { Accession = accession, Shelf = "T1", Status = "Available" });
        App.Catalog.SaveTitles(new[] { title });
        return accession;
    }

    private static void Reject(Action action, string label)
    {
        int before = Loans();
        try { action(); }
        catch (LibraryException) {
            Check(Loans() == before, label + " creates no loan");
            return;
        }
        throw new Exception(label);
    }

    private static void WithCheckout(Action<CheckoutView> action)
    {
        using (var host = new Form { Width = 1100, Height = 700, ShowInTaskbar = false })
        using (var view = new CheckoutView { Dock = DockStyle.Fill })
        {
            host.Controls.Add(view);
            host.Show();
            Application.DoEvents();
            action(view);
            host.Close();
        }
    }

    private static void ScanMember(CheckoutView view, string card)
    {
        var input = (TextBox)Field(view, "memberId");
        input.Text = card;
        input.Focus();
        Raise(input, "OnKeyDown", new KeyEventArgs(Keys.Enter));
        Raise(input, "OnLeave", EventArgs.Empty);
    }

    private static void ScanCopy(CheckoutView view, string accession)
    {
        var input = (TextBox)Field(view, "accession");
        input.Text = accession;
        Raise(input, "OnKeyDown", new KeyEventArgs(Keys.Enter));
        Raise(input, "OnLeave", EventArgs.Empty);
    }

    private static void DialogChoice(bool confirm, Action action)
    {
        bool clicked = false;
        using (var timer = new Timer { Interval = 20 })
        {
            timer.Tick += (sender, args) =>
            {
                var dialog = Application.OpenForms.Cast<Form>()
                    .OfType<ConfirmationDialog>().FirstOrDefault();
                if (dialog == null || clicked) return;
                var button = dialog.Controls.Cast<Control>()
                    .SelectMany(control => control.Controls.Cast<Control>().Concat(new[] { control }))
                    .OfType<Button>()
                    .First(b => b.DialogResult == (confirm ? DialogResult.OK : DialogResult.Cancel));
                clicked = true;
                button.PerformClick();
            };
            timer.Start();
            action();
            timer.Stop();
        }
        Check(clicked, confirm ? "checkout Confirm clicked" : "checkout Cancel clicked");
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        string password = Environment.GetEnvironmentVariable("LIBRARY_TEST_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(password)) throw new Exception("Set LIBRARY_TEST_ADMIN_PASSWORD for the isolated database.");
        Check(App.Auth.Login("staff@library.test", password)?.Role == "Library Staff", "staff login");
        var student = NewMember("student");
        var faculty = NewMember("faculty", "Faculty");
        var expired = NewMember("expired", expires: DateTime.Today.AddDays(-1));
        var inactive = NewMember("inactive", status: "Inactive");
        var overdue = NewMember("overdue");
        var fined = NewMember("fined");
        var limit = NewMember("limit");
        string available = NewCopy("available");
        string borrowed = NewCopy("borrowed");
        string overdueCopy = NewCopy("overdue");
        Execute("UPDATE Member SET status='Inactive' WHERE member_id=@p0", inactive.Id);
        App.Circulation.Checkout(student.MemberId, borrowed, true);
        App.Circulation.Checkout(overdue.MemberId, overdueCopy, true);
        Execute(@"UPDATE Loan SET initial_due_on=DATE_SUB(CURDATE(), INTERVAL 1 DAY)
            WHERE copy_id=(SELECT copy_id FROM BookCopy WHERE accession_number=@p0)
            AND returned_at IS NULL", overdueCopy);
        decimal allowance = Convert.ToDecimal(Scalar(
            "SELECT allowed_balance FROM MemberType WHERE type_name=@p0", "Student"));
        Execute(@"INSERT INTO Charge(direct_member_id,charge_type,amount)
            VALUES(@p0,'Test',@p1)", fined.Id, allowance + 1);
        int maximum = App.Circulation.LookupBorrower(limit.MemberId).MaximumBooks;
        Check(maximum > 0 && maximum <= 20, "Student borrowing limit loaded from MySQL");
        for (int i = 0; i < maximum; i++)
            App.Circulation.Checkout(limit.MemberId, NewCopy("limit" + i), true);

        int beforeLookup = Loans();
        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            string info = ((Label)Field(view, "eligibility")).Text;
            Check(info.Contains(faculty.FullName) && info.Contains("Faculty") && info.Contains("Active") &&
                info.Contains("Eligible") && info.Contains("0 of " + App.Circulation.LookupBorrower(faculty.MemberId).MaximumBooks),
                "Faculty identified from Member ID alone");
            Check(((TextBox)Field(view, "accession")).Focused, "eligible borrower moves focus to accession");
            Check(!((Button)Field(view, "confirmCheckout")).Enabled, "book still required before confirmation");
        });
        WithCheckout(view =>
        {
            ScanMember(view, student.MemberId);
            string info = ((Label)Field(view, "eligibility")).Text;
            Check(info.Contains(student.FullName) && info.Contains("Student") && info.Contains("Active") &&
                info.Contains("Eligible") && info.Contains("1 of " + maximum), "Student identified with live loan count");
        });
        Check(Loans() == beforeLookup, "member lookup creates no loan");

        foreach (var test in new[] {
            new { Card = "M-CO-" + Key + "missing", Message = "Member ID not found", Name = "invalid member" },
            new { Card = expired.MemberId, Message = "Membership has expired", Name = "expired member" },
            new { Card = inactive.MemberId, Message = "Membership is inactive", Name = "inactive member" },
            new { Card = overdue.MemberId, Message = "overdue books", Name = "overdue member" },
            new { Card = fined.MemberId, Message = "Outstanding fines exceed", Name = "fine-blocked member" },
            new { Card = limit.MemberId, Message = "Borrowing limit reached", Name = "limit-reached member" }
        })
            WithCheckout(view =>
            {
                ScanMember(view, test.Card);
                Check(((Label)Field(view, "eligibility")).Text.Contains(test.Message), test.Name + " inline reason");
                Check(!((Button)Field(view, "confirmCheckout")).Enabled, test.Name + " cannot confirm");
            });
        foreach (var blocked in new[] { expired, inactive, overdue, fined, limit })
            Reject(() => App.Circulation.Checkout(blocked.MemberId, available, true),
                blocked.MemberId + " rejected by backend");

        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            int before = Loans();
            ScanCopy(view, available);
            Check(((Button)Field(view, "confirmCheckout")).Enabled &&
                ((DataGridView)Field(view, "copies")).Rows.Count == 1, "valid copy preview enables confirmation");
            Check(Convert.ToString(((DataGridView)Field(view, "copies")).Rows[0].Cells["Title"].Value)
                == "Checkout " + Key + "available", "book title loaded from MySQL");
            Check(((TextBox)Field(view, "checkoutDate")).TextLength > 0 &&
                ((TextBox)Field(view, "dueDate")).TextLength > 0, "checkout and policy due dates displayed");
            int facultyDays = Convert.ToInt32(Scalar(
                "SELECT loan_days FROM MemberType WHERE type_name=@p0", "Faculty"));
            Check(DateTime.Parse(((TextBox)Field(view, "dueDate")).Text).Date ==
                DateTime.Parse(((TextBox)Field(view, "checkoutDate")).Text).Date.AddDays(facultyDays),
                "Faculty due date uses MySQL borrowing policy");
            Check(before == Loans(), "book preview creates no loan");
            ScanMember(view, student.MemberId);
            Check(((TextBox)Field(view, "accession")).TextLength == 0 &&
                ((DataGridView)Field(view, "copies")).Rows.Count == 0 &&
                ((TextBox)Field(view, "dueDate")).TextLength == 0 &&
                !((Button)Field(view, "confirmCheckout")).Enabled &&
                ((Label)Field(view, "eligibility")).Text.Contains(student.FullName),
                "changing borrower clears old copy and borrower details");
        });

        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            ScanCopy(view, borrowed);
            Check(((Label)Field(view, "eligibility")).Text.Contains("unavailable") &&
                !((Button)Field(view, "confirmCheckout")).Enabled, "unavailable copy rejected inline");
        });
        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            ScanCopy(view, available);
            int before = Loans();
            DialogChoice(false, () => ((Button)Field(view, "confirmCheckout")).PerformClick());
            Check(Loans() == before, "cancelled checkout leaves database unchanged");
            DialogChoice(true, () => ((Button)Field(view, "confirmCheckout")).PerformClick());
            Check(Loans() == before + 1 &&
                App.Circulation.OpenLoans(faculty.MemberId, available).Count == 1,
                "confirmed checkout saves one loan");
        });
        string staleMemberCopy = NewCopy("staleMember");
        WithCheckout(view =>
        {
            ScanMember(view, student.MemberId);
            ScanCopy(view, staleMemberCopy);
            Check(((Button)Field(view, "confirmCheckout")).Enabled, "member eligible at preview");
            Execute("UPDATE Member SET status='Inactive' WHERE member_id=@p0", student.Id);
            int before = Loans();
            DialogChoice(true, () => ((Button)Field(view, "confirmCheckout")).PerformClick());
            Check(Loans() == before && !((Button)Field(view, "confirmCheckout")).Enabled &&
                ((Label)Field(view, "eligibility")).Text.Contains("inactive"),
                "checkout rechecks membership before database commit");
        });
        string staleCopy = NewCopy("staleCopy");
        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            ScanCopy(view, staleCopy);
            Check(((Button)Field(view, "confirmCheckout")).Enabled, "copy available at preview");
            App.Circulation.Checkout(faculty.MemberId, staleCopy, true);
            int before = Loans();
            DialogChoice(true, () => ((Button)Field(view, "confirmCheckout")).PerformClick());
            Check(Loans() == before && !((Button)Field(view, "confirmCheckout")).Enabled &&
                ((Label)Field(view, "eligibility")).Text.Contains("unavailable"),
                "checkout rechecks copy availability before database commit");
        });
        Check(App.Auth.Login("librarian@library.test", password)?.Role == "Librarian", "librarian login");
        WithCheckout(view =>
        {
            ScanMember(view, faculty.MemberId);
            Check(((Label)Field(view, "eligibility")).Text.Contains(faculty.FullName) &&
                ((Label)Field(view, "eligibility")).Text.Contains("Eligible"),
                "librarian sees same borrower lookup");
        });
        Console.WriteLine("TOTAL PASS " + passed);
    }
}
