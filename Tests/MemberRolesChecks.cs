using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.UI.Pages.MemberPanels;
using MySql.Data.MySqlClient;

internal static class MemberRolesChecks
{
    private static int passed;
    private static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        Console.WriteLine("PASS " + label);
        passed++;
    }

    private static object Field(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(owner);

    private static DataRow Query(string sql, params object[] values)
    {
        using (var connection = new MySqlConnection(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")))
        using (var command = new MySqlCommand(sql, connection))
        {
            for (int i = 0; i < values.Length; i++) command.Parameters.AddWithValue("@p" + i, values[i]);
            connection.Open();
            using (var adapter = new MySqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table.Rows.Count == 0 ? null : table.Rows[0];
            }
        }
    }

    private static void Reject(Action action, string label)
    {
        try { action(); }
        catch (LibraryException) { Check(true, label); return; }
        throw new Exception(label);
    }

    private static MemberDetails Draft(string key, string type) => new MemberDetails {
        MemberId = "M-TYPE-" + key, FullName = "Type Test " + type,
        MemberType = type, Email = "type-" + key + "@library.test",
        Registered = DateTime.Today.ToString("yyyy-MM-dd"),
        Expires = DateTime.Today.AddYears(1).ToString("yyyy-MM-dd")
    };

    private static string CreateFromRegistration(MemberDetails draft, string expectedType)
    {
        using (var view = new MemberRegistrationView())
        {
            view.Display(draft);
            var type = (ComboBox)Field(view, "memberType");
            Check(type.DropDownStyle == ComboBoxStyle.DropDownList, expectedType + " registration blocks typing");
            Check(type.Items.Cast<string>().SequenceEqual(new[] { "Student", "Faculty" }),
                expectedType + " registration options come from MySQL");
            if (expectedType == "Student")
                Check(type.SelectedItem?.ToString() == "Student", "Student is registration default");
            else type.SelectedItem = "Faculty";
            var saved = new MemberDetails();
            view.CopyTo(saved);
            Check(saved.MemberType == expectedType, expectedType + " selected in registration");
            string temporary = App.Member.SaveMember(saved);
            Check(!string.IsNullOrWhiteSpace(temporary), expectedType + " temporary password generated");
            var row = Query(@"SELECT m.member_type_id,t.type_name,u.role,u.must_change,u.member_id
                FROM Member m JOIN MemberType t USING(member_type_id)
                JOIN UserAccount u USING(member_id) WHERE m.card_number=@p0", saved.MemberId);
            Check(row != null && (string)row["type_name"] == expectedType &&
                (string)row["role"] == "Library Member" && Convert.ToBoolean(row["must_change"]) &&
                (int)row["member_id"] == saved.Id, expectedType + " member type ID and account persisted");
            Check(App.Member.Members().Any(m => m.MemberId == saved.MemberId), expectedType + " visible in Members");
            return temporary;
        }
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        string seedPassword = Environment.GetEnvironmentVariable("LIBRARY_TEST_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(seedPassword)) throw new Exception("Set LIBRARY_TEST_ADMIN_PASSWORD for the isolated database.");
        var auth = App.Auth;
        Check(auth.Login("librarian@library.test", seedPassword)?.Role == "Librarian", "administrator login");
        var accounts = App.Administration.Accounts();
        Check(accounts.AsEnumerable().All(row => new[] { "Librarian", "Library Staff" }.Contains((string)row["role"])),
            "administration query contains only employee roles");
        Check(Query("SELECT account_id FROM UserAccount WHERE role=@p0 LIMIT 1", "Library Member") != null,
            "member accounts retained in database");
        using (var page = new Administration())
        {
            var details = Field(page, "accounts");
            var roles = (ComboBox)Field(details, "roleField");
            Check(roles.Items.Cast<string>().SequenceEqual(new[] { "Library Staff", "Librarian" }),
                "Account Details dropdown excludes Library Member");
            typeof(Administration).GetMethod("ReloadAccounts", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(page, null);
            var grid = (DataGridView)Field(details, "accountsGrid");
            Check(grid.Rows.Cast<DataGridViewRow>().All(row =>
                new[] { "Librarian", "Library Staff" }.Contains(Convert.ToString(row.Cells[1].Value))),
                "User Accounts grid displays only employee roles");
        }
        using (var dialog = new AddUserAccountDialog())
            Check(dialog.RoleField.Items.Cast<string>().SequenceEqual(new[] { "Library Staff", "Librarian" }),
                "Add Account dropdown excludes Library Member");

        string key = Guid.NewGuid().ToString("N").Substring(0, 9);
        string extraType = "Visitor-" + key;
        App.Administration.SavePolicy(extraType, new[] { "1", "7", "0", "1", "10", "No", "0" });
        Check(Query("SELECT member_type_id FROM MemberType WHERE type_name=@p0", extraType) != null &&
            App.Member.SelectableMemberTypes().SequenceEqual(new[] { "Student", "Faculty" }),
            "additional database member type is excluded from dropdown options");
        using (var page = new Member())
        using (var host = new Form { Width = 1000, Height = 800, ShowInTaskbar = false })
        {
            host.Controls.Add(page);
            page.Dock = DockStyle.Fill;
            host.Show();
            Application.DoEvents();
            ((Button)Field(Field(page, "directory"), "register")).PerformClick();
            var registration = Field(page, "registration");
            var generatedCard = ((TextBox)Field(registration, "identifier")).Text;
            Check(generatedCard.StartsWith("M-") && generatedCard.Length > 2,
                "Register Member still generates a member ID");
            Check(((TextBox)Field(registration, "registered")).Text == DateTime.Today.ToString("yyyy-MM-dd") &&
                ((TextBox)Field(registration, "expires")).Text == DateTime.Today.AddYears(1).ToString("yyyy-MM-dd"),
                "Register Member still sets dates automatically");
            Check(((ComboBox)Field(registration, "memberType")).SelectedItem?.ToString() == "Student",
                "new member screen defaults to Student");
            host.Close();
        }
        var student = Draft(key + "s", null);
        var faculty = Draft(key + "f", "Faculty");
        string studentTemporary = CreateFromRegistration(student, "Student");
        string facultyTemporary = CreateFromRegistration(faculty, "Faculty");
        Check(App.Administration.Accounts().AsEnumerable().All(r =>
            (string)r["login_email"] != student.Email && (string)r["login_email"] != faculty.Email),
            "new member logins stay out of User Accounts");
        Reject(() => App.Member.SaveMember(Draft(key + "x", extraType)), "unapproved member type rejected by service");
        Reject(() => App.Administration.SaveAccount(0, "blocked-" + key + "@library.test",
            "Library Member", "Active", AuthenticationService.Generate()), "employee account creation cannot choose member role");
        string employeeName = "employee-" + key + "@library.test";
        App.Administration.SaveAccount(0, employeeName, "Library Staff", "Active", AuthenticationService.Generate());
        var employee = App.Administration.Accounts().AsEnumerable().Single(r => (string)r["login_email"] == employeeName);
        Reject(() => App.Administration.SaveAccount((int)employee["account_id"], employeeName,
            "Library Member", "Active"), "employee account cannot convert to member role");
        Check((string)Query("SELECT role FROM UserAccount WHERE account_id=@p0", employee["account_id"])["role"] == "Library Staff",
            "employee role preserved after rejection");

        var studentRecord = App.Member.Members().Single(m => m.MemberId == student.MemberId);
        using (var editor = new EditMemberView())
        {
            editor.Display(studentRecord);
            var type = (ComboBox)Field(editor, "memberType");
            Check(type.DropDownStyle == ComboBoxStyle.DropDownList &&
                type.Items.Cast<string>().SequenceEqual(new[] { "Student", "Faculty" }),
                "edit dropdown has only database Student and Faculty types");
            Check(type.SelectedItem?.ToString() == "Student", "edit selects existing Student type");
            type.SelectedItem = "Faculty";
            var changed = new MemberDetails {
                Id = studentRecord.Id, MemberId = studentRecord.MemberId, Registered = studentRecord.Registered
            };
            editor.CopyTo(changed);
            App.Member.SaveMember(changed);
        }
        var edited = Query(@"SELECT t.type_name,m.member_type_id,u.role
            FROM Member m JOIN MemberType t USING(member_type_id)
            JOIN UserAccount u USING(member_id) WHERE m.card_number=@p0", student.MemberId);
        Check((string)edited["type_name"] == "Faculty" && (string)edited["role"] == "Library Member",
            "member edit updates member_type_id and preserves member account role");
        var copy = new CatalogTitle { Title = "Policy " + key, Author = "Test", Category = "Test", ResourceType = "Book" };
        copy.Copies.Add(new CatalogCopy { Accession = "TYPE-" + key, Shelf = "T1", Status = "Available" });
        App.Catalog.SaveTitles(new[] { copy });
        var preview = App.Circulation.Checkout(student.MemberId, "TYPE-" + key, false);
        int facultyDays = Convert.ToInt32(App.Administration.Policy("Faculty").Rows[0]["loan_days"]);
        Check(preview.Due.Date == preview.Today.Date.AddDays(facultyDays),
            "edited Faculty type applies Faculty borrowing policy");

        Check(auth.Login(student.Email, studentTemporary)?.Temporary == true, "new Student account authenticates");
        Check(auth.Login(faculty.Email, facultyTemporary)?.Temporary == true, "new Faculty account authenticates");
        Check(auth.Login("member@library.test", seedPassword)?.Role == "Library Member", "existing member login still works");
        Check(auth.Login("staff@library.test", seedPassword)?.Role == "Library Staff", "staff login for shared member screens");
        using (var registration = new MemberRegistrationView())
        {
            registration.Display(Draft(key + "staff", null));
            Check(((ComboBox)Field(registration, "memberType")).Items.Cast<string>()
                .SequenceEqual(new[] { "Student", "Faculty" }), "staff registration loads the same MySQL member types");
        }
        using (var editor = new EditMemberView())
        {
            editor.Display(App.Member.Members().Single(m => m.MemberId == faculty.MemberId));
            Check(((ComboBox)Field(editor, "memberType")).SelectedItem?.ToString() == "Faculty",
                "staff edit screen selects existing Faculty type");
        }
        Console.WriteLine("TOTAL PASS " + passed);
    }
}
