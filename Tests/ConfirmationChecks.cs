using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages;
using LibraryManagementSystem.UI.Pages.CirculationPanels;
using MySql.Data.MySqlClient;

internal static class ConfirmationChecks
{
    private static readonly string Key = Guid.NewGuid().ToString("N").Substring(0, 10);
    private static int passed;

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception(name);
        Console.WriteLine("PASS " + name);
        passed++;
    }

    private static object Field(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(owner);

    private static void Invoke(object owner, string name, params object[] args)
    {
        try { owner.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .Invoke(owner, args); }
        catch (TargetInvocationException e) { throw e.InnerException; }
    }

    private static string Snapshot()
    {
        var settings = Environment.GetEnvironmentVariable("LIBRARY_MYSQL");
        using (var connection = new MySqlConnection(settings))
        {
            connection.Open();
            var names = new List<string>();
            using (var command = new MySqlCommand("SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME", connection))
            using (var rows = command.ExecuteReader())
                while (rows.Read()) names.Add(rows.GetString(0));
            var all = new StringBuilder();
            foreach (var name in names)
            {
                var entries = new List<string>();
                using (var command = new MySqlCommand("SELECT * FROM `" + name.Replace("`", "``") + "`", connection))
                using (var rows = command.ExecuteReader())
                    while (rows.Read())
                    {
                        var row = new StringBuilder();
                        for (int i = 0; i < rows.FieldCount; i++)
                        {
                            string value = rows.IsDBNull(i) ? "<null>" :
                                rows.GetValue(i) is byte[] bytes ? Convert.ToBase64String(bytes) :
                                Convert.ToString(rows.GetValue(i), CultureInfo.InvariantCulture);
                            row.Append(value.Length).Append(':').Append(value);
                        }
                        entries.Add(row.ToString());
                    }
                entries.Sort(StringComparer.Ordinal);
                all.Append(name).Append('\n');
                foreach (var entry in entries) all.Append(entry).Append('\n');
            }
            using (var hash = SHA256.Create())
                return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(all.ToString())));
        }
    }

    private static void WithPage(Control page, Action action)
    {
        using (var host = new Form { Width = 1300, Height = 900, ShowInTaskbar = false })
        {
            Exception failure = null;
            page.Dock = DockStyle.Fill;
            host.Controls.Add(page);
            host.Shown += (sender, args) => host.BeginInvoke((Action)(() =>
            {
                try { action(); }
                catch (Exception error) { failure = error; }
                finally { host.Close(); }
            }));
            Application.Run(host);
            if (failure != null) throw failure;
        }
    }

    private static void WaitUntil(Func<bool> condition, string name)
    {
        var watch = Stopwatch.StartNew();
        while (!condition() && watch.ElapsedMilliseconds < 10000)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
        Check(condition(), name);
    }

    private static void ClickDialog(Type dialogType, bool confirm, Action action, Action<Form> configure = null)
    {
        bool clicked = false;
        using (var timer = new System.Windows.Forms.Timer { Interval = 20 })
        {
            timer.Tick += (sender, args) =>
            {
                var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType() == dialogType);
                if (dialog == null || clicked) return;
                configure?.Invoke(dialog);
                var button = AllControls(dialog).OfType<Button>()
                    .FirstOrDefault(b => b.DialogResult == (confirm ? DialogResult.OK : DialogResult.Cancel) && b.Enabled);
                if (button == null) throw new Exception("Missing " + (confirm ? "Confirm" : "Cancel") + " button in " + dialogType.Name);
                clicked = true;
                button.PerformClick();
            };
            timer.Start();
            action();
            timer.Stop();
        }
        Check(clicked, dialogType.Name + (confirm ? " Confirm clicked" : " Cancel clicked"));
    }

    private static IEnumerable<Control> AllControls(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in AllControls(child)) yield return nested;
        }
    }

    private static void CancelThenConfirm(Type dialogType, Action action, string label, Action<Form> configure = null)
    {
        string before = Snapshot();
        ClickDialog(dialogType, false, action, configure);
        Check(Snapshot() == before, label + " Cancel leaves database unchanged");
        ClickDialog(dialogType, true, action, configure);
        Check(Snapshot() != before, label + " Confirm changes database");
    }

    private static void ExecuteSql(string sql, params object[] values)
    {
        using (var connection = new MySqlConnection(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")))
        {
            connection.Open();
            using (var command = new MySqlCommand(sql, connection))
            {
                for (int i = 0; i < values.Length; i++) command.Parameters.AddWithValue("@p" + i, values[i]);
                command.ExecuteNonQuery();
            }
        }
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        string adminPassword = Environment.GetEnvironmentVariable("LIBRARY_TEST_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(adminPassword)) throw new Exception("Set LIBRARY_TEST_ADMIN_PASSWORD for the isolated database.");
        Check(App.Auth.Login("librarian@library.test", adminPassword)?.Role == "Librarian", "isolated administrator login");

        string titleName = "Dialog " + Key;
        using (var catalog = new Catalog())
            WithPage(catalog, () =>
            {
                catalog.Reload();
                Invoke(catalog, "StartNewTitle");
                var create = Field(catalog, "create");
                ((TextBox)Field(create, "TitleField")).Text = titleName;
                ((TextBox)Field(create, "AuthorOrEditorField")).Text = "Test Author";
                ((TextBox)Field(create, "SubjectField")).Text = "Test";
                ((TextBox)Field(create, "ResourceTypeField")).Text = "Book";
                Invoke(catalog, "ReadNew");
                CancelThenConfirm(typeof(ConfirmationDialog), () => Invoke(catalog, "SaveDraft"), "catalog add");
                Check(App.Catalog.Catalog().Any(t => t.Title == titleName), "catalog title persisted");
                var title = App.Catalog.Catalog().Single(t => t.Title == titleName);
                typeof(Catalog).GetField("selected", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(catalog, title);
                CancelThenConfirm(typeof(ArchiveTitleDialog), () => Invoke(catalog, "ArchiveTitle"), "catalog archive");
                Check(App.Catalog.Catalog().Single(t => t.Title == titleName).Archived, "catalog archive persisted");
                CancelThenConfirm(typeof(RestoreTitleDialog), () => Invoke(catalog, "RestoreTitle", title), "catalog restore");
                Check(!App.Catalog.Catalog().Single(t => t.Title == titleName).Archived, "catalog restore persisted");

                catalog.Reload();
                var editable = App.Catalog.Catalog().Single(t => t.Title == titleName);
                typeof(Catalog).GetField("selected", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(catalog, editable);
                Invoke(catalog, "StartEdit");
                var editor = Field(catalog, "editor");
                ((TextBox)Field(editor, "AuthorField")).Text = "Edited Author";
                Invoke(catalog, "ReadEditor");
                CancelThenConfirm(typeof(ConfirmationDialog), () => Invoke(catalog, "SaveDraft"), "catalog edit");
                Check(App.Catalog.Catalog().Single(t => t.Title == titleName).Author == "Edited Author", "catalog edit persisted");

                editable = App.Catalog.Catalog().Single(t => t.Title == titleName);
                typeof(Catalog).GetField("selected", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(catalog, editable);
                Invoke(catalog, "StartEdit");
                string beforeCopy = Snapshot();
                ClickDialog(typeof(AddCopyDialog), false, () => Invoke(catalog, "AddCopy"));
                Check(Snapshot() == beforeCopy, "add-copy Cancel leaves database unchanged");
                ClickDialog(typeof(AddCopyDialog), true, () => Invoke(catalog, "AddCopy"), dialog =>
                {
                    ((TextBox)Field(dialog, "AccessionNumberField")).Text = "ADD-" + Key;
                    ((TextBox)Field(dialog, "ShelfOrSectionField")).Text = "C3";
                });
                Check(Snapshot() == beforeCopy, "add-copy Confirm remains pending until title save");
                ClickDialog(typeof(ConfirmationDialog), true, () => Invoke(catalog, "SaveDraft"));
                Check(App.Catalog.Catalog().Single(t => t.Title == titleName).Copies.Any(c => c.Accession == "ADD-" + Key),
                    "confirmed copy persisted after title save");
            });
        using (var catalog = new Catalog())
            WithPage(catalog, () =>
            {
                Invoke(catalog, "StartNewTitle");
                ((TextBox)Field(Field(catalog, "create"), "TitleField")).Text = "Discard " + Key;
                string before = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false, () => Invoke(catalog, "CancelDraft"));
                Check(Snapshot() == before && catalog.HasChanges, "catalog discard Cancel keeps draft and database");
                ClickDialog(typeof(ConfirmationDialog), true, () => Invoke(catalog, "CancelDraft"));
                Check(Snapshot() == before && !catalog.HasChanges, "catalog discard Confirm clears draft without database write");
            });

        var stock = new CatalogTitle { Title = "Inventory " + Key, Author = "Test Author", Category = "Test", ResourceType = "Book" };
        stock.Copies.Add(new CatalogCopy { Accession = "DLG-" + Key, Shelf = "A1", Status = "Available" });
        App.Catalog.SaveTitles(new[] { stock });
        using (var inventory = new Inventory())
            WithPage(inventory, () =>
            {
                inventory.SetTitles(App.Catalog.Catalog());
                ((TextBox)Field(inventory, "searchField")).Text = "DLG-" + Key;
                ((TextBox)Field(inventory, "shelfField")).Text = "B2";
                CancelThenConfirm(typeof(ConfirmationDialog), () => Invoke(inventory, "SaveSelection", false), "inventory update");
                Check(App.Catalog.Catalog().Single(t => t.Title == stock.Title).Copies.Single().Shelf == "B2", "inventory shelf persisted");
                CancelThenConfirm(typeof(ConfirmationDialog), () => Invoke(inventory, "SaveSelection", true), "stock verification");
                ((TextBox)Field(inventory, "shelfField")).Text = "Unsaved shelf";
                var search = (TextBox)Field(inventory, "searchField");
                string beforeFilter = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false, () => search.Text = "no matching copy");
                Check(Snapshot() == beforeFilter && search.Text == "DLG-" + Key,
                    "inventory filter Cancel keeps edit and database");
                ClickDialog(typeof(ConfirmationDialog), true, () => search.Text = "no matching copy");
                Check(Snapshot() == beforeFilter && ((DataGridView)Field(inventory, "copiesGrid")).Rows.Count == 0,
                    "inventory filter Confirm discards edit without database write");
            });

        var member = new MemberDetails {
            MemberId = "M-DLG-" + Key, FullName = "Dialog Member", MemberType = "Student",
            Email = "dlg-" + Key + "@library.test", Registered = "2026-01-01", Expires = "2099-01-01"
        };
        App.Member.SaveMember(member);
        App.Auth.Logout();
        Check(App.Auth.Login("staff@library.test", adminPassword)?.Role == "Library Staff", "isolated staff login");
        using (var checkout = new CheckoutView())
            WithPage(checkout, () =>
            {
                ((TextBox)Field(checkout, "memberId")).Text = member.MemberId;
                ((TextBox)Field(checkout, "accession")).Text = "DLG-" + Key;
                Invoke(checkout, "IdentifyMember", false);
                Invoke(checkout, "Preview");
                CancelThenConfirm(typeof(ConfirmationDialog), () =>
                    ((Button)Field(checkout, "confirmCheckout")).PerformClick(), "checkout");
                Check(App.Circulation.OpenLoans(member.MemberId, "DLG-" + Key).Count == 1, "checkout loan persisted");
            });
        using (var checkout = new CheckoutView())
            WithPage(checkout, () =>
            {
                var card = (TextBox)Field(checkout, "memberId");
                card.Text = member.MemberId;
                string before = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(checkout, "clear")).PerformClick());
                Check(Snapshot() == before && card.Text == member.MemberId, "clear checkout Cancel keeps form and database");
                ClickDialog(typeof(ConfirmationDialog), true,
                    () => ((Button)Field(checkout, "clear")).PerformClick());
                Check(Snapshot() == before && card.TextLength == 0, "clear checkout Confirm clears form without database write");
            });
        using (var returns = new ReturnView())
            WithPage(returns, () =>
            {
                ((TextBox)Field(returns, "memberId")).Text = member.MemberId;
                var grid = (DataGridView)Field(returns, "loans");
                Check(grid.Rows.Count == 1, "return finds open loan");
                CancelThenConfirm(typeof(ConfirmReturn), () => Invoke(returns, "SelectLoan", grid, new DataGridViewCellEventArgs(0, 0)), "return");
                Check(App.Circulation.OpenLoans(member.MemberId, "DLG-" + Key).Count == 0, "return persisted");
            });

        App.Circulation.Checkout(member.MemberId, "DLG-" + Key, true);
        ExecuteSql(@"UPDATE Loan SET initial_due_on=DATE_SUB(CURDATE(), INTERVAL 3 DAY)
            WHERE copy_id=(SELECT copy_id FROM BookCopy WHERE accession_number=@p0) AND returned_at IS NULL", "DLG-" + Key);
        var overdue = App.Circulation.OpenLoans(member.MemberId, "DLG-" + Key).Single();
        var fine = App.Circulation.Return(overdue);
        Check(fine != null && fine.Balance > 0, "isolated overdue charge created");
        using (var fines = new Fines())
            WithPage(fines, () =>
            {
                fines.OpenCharge(fine);
                ((TextBox)Field(fines, "amountField")).Text = "1.00";
                ((TextBox)Field(fines, "methodField")).Text = "Cash";
                CancelThenConfirm(typeof(ConfirmPayment), () => Invoke(fines, "RecordPayment"), "fine payment");
                Check(App.Fine.Charges().Single(c => c.Id == fine.Id).Balance == fine.Balance - 1, "payment balance persisted");
            });

        App.Auth.Logout();
        Check(App.Auth.Login("librarian@library.test", adminPassword)?.Role == "Librarian", "administrator re-login");
        using (var fines = new Fines())
            WithPage(fines, () =>
            {
                fines.OpenCharge(App.Fine.Charges().Single(c => c.Id == fine.Id));
                CancelThenConfirm(typeof(WaiveFineDialog), () => Invoke(fines, "Waive"), "fine waiver",
                    dialog => ((TextBox)Field(dialog, "reasonField")).Text = "Isolated dialog test");
                Check(!App.Fine.Charges().Any(c => c.Id == fine.Id), "waiver balance persisted");
            });

        using (var administration = new Administration())
            WithPage(administration, () =>
            {
                administration.OpenRules();
                var rules = Field(administration, "rules");
                var days = (TextBox)Field(rules, "loanDaysField");
                int updatedDays = int.Parse(days.Text) + 1;
                days.Text = updatedDays.ToString();
                CancelThenConfirm(typeof(ConfirmationDialog),
                    () => Invoke(administration, "SaveRules", null, EventArgs.Empty), "borrowing rules");
                Check(Convert.ToInt32(App.Administration.Policy("Student").Rows[0][1]) == updatedDays, "borrowing policy persisted");

                days.Text = (updatedDays + 1).ToString();
                string beforeDiscard = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(rules, "cancelButton")).PerformClick());
                Check(Snapshot() == beforeDiscard && days.Text == (updatedDays + 1).ToString(),
                    "rule discard Cancel keeps edits and database");
                ClickDialog(typeof(ConfirmationDialog), true,
                    () => ((Button)Field(rules, "cancelButton")).PerformClick());
                Check(Snapshot() == beforeDiscard && days.Text == updatedDays.ToString(),
                    "rule discard Confirm restores values without database write");

                string accountName = "dialog-" + Key + "@library.test";
                App.Administration.SaveAccount(0, accountName, "Library Staff", "Active", AuthenticationService.Generate());
                Invoke(administration, "ReloadAccounts");
                var accounts = Field(administration, "accounts");
                Invoke(administration, "ShowPanel", accounts, "");
                var grid = (DataGridView)Field(accounts, "accountsGrid");
                var row = grid.Rows.Cast<DataGridViewRow>().Single(r => Convert.ToString(r.Cells[0].Value) == accountName);
                grid.CurrentCell = row.Cells[0];
                Invoke(administration, "LoadSelection");
                row.Cells[2].Value = "Inactive";
                CancelThenConfirm(typeof(ConfirmationDialog),
                    () => Invoke(administration, "SaveAccount", null, EventArgs.Empty), "account update");
                Check(App.Administration.Accounts().AsEnumerable().Single(r => Convert.ToString(r[1]) == accountName)[3].ToString() == "Inactive",
                    "account status persisted");

                string addedAccount = "added-" + Key + "@library.test";
                string beforeAdd = Snapshot();
                Action<Form> fillAccount = dialog =>
                    ((TextBox)Field(dialog, "UsernameField")).Text = addedAccount;
                ClickDialog(typeof(AddUserAccountDialog), false,
                    () => Invoke(administration, "AddAccount", null, EventArgs.Empty), fillAccount);
                Check(Snapshot() == beforeAdd, "add-account Cancel leaves database unchanged");
                ClickDialog(typeof(AddUserAccountDialog), true,
                    () => Invoke(administration, "AddAccount", null, EventArgs.Empty), fillAccount);
                WaitUntil(() => App.Administration.Accounts().AsEnumerable().Any(r => Convert.ToString(r[1]) == addedAccount),
                    "add-account Confirm persisted");
            });

        using (var members = new Member())
            WithPage(members, () =>
            {
                members.ShowDirectory();
                var selectedMember = App.Member.Members().Single(m => m.MemberId == member.MemberId);
                Invoke(members, "OpenRecord", selectedMember);
                var record = Field(members, "record");
                ((Button)Field(record, "edit")).PerformClick();
                var editor = Field(members, "editor");
                ((TextBox)Field(editor, "fullName")).Text = "Edited Dialog Member";
                ((ComboBox)Field(editor, "memberType")).SelectedItem = "Faculty";
                CancelThenConfirm(typeof(ConfirmationDialog),
                    () => ((Button)Field(editor, "save")).PerformClick(), "member edit");
                var savedMember = App.Member.Members().Single(m => m.MemberId == member.MemberId);
                Check(savedMember.FullName == "Edited Dialog Member" && savedMember.MemberType == "Faculty",
                    "member name and type edit persisted");

                selectedMember = App.Member.Members().Single(m => m.MemberId == member.MemberId);
                Invoke(members, "OpenRecord", selectedMember);
                ((Button)Field(record, "edit")).PerformClick();
                ((TextBox)Field(editor, "fullName")).Text = "Discarded Name";
                string beforeDiscard = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(editor, "cancel")).PerformClick());
                Check(Snapshot() == beforeDiscard && members.HasChanges, "member discard Cancel keeps edits and database");
                ClickDialog(typeof(ConfirmationDialog), true,
                    () => ((Button)Field(editor, "cancel")).PerformClick());
                Check(Snapshot() == beforeDiscard && !members.HasChanges,
                    "member discard Confirm leaves database unchanged");
            });

        string registeredCard = "M-NEW-" + Key;
        using (var members = new Member())
            WithPage(members, () =>
            {
                var registration = Field(members, "registration");
                Invoke(registration, "Display", new MemberDetails {
                    MemberId = registeredCard, FullName = "New Dialog Member", MemberType = "Student",
                    Email = "new-" + Key + "@library.test", Registered = "2026-01-01", Expires = "2099-01-01"
                });
                ((ComboBox)Field(registration, "memberType")).SelectedItem = "Faculty";
                Invoke(members, "ShowPanel", registration, "Register member");
                string beforeRegister = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(registration, "saveLogin")).PerformClick());
                Check(Snapshot() == beforeRegister, "member registration Cancel leaves database unchanged");
                bool credentialsShown = false;
                using (var dismissal = new System.Windows.Forms.Timer { Interval = 20 })
                {
                    dismissal.Tick += (sender, args) =>
                    {
                        var dialog = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f is MemberLoginDialog);
                        if (dialog == null) return;
                        credentialsShown = true;
                        ((Button)Field(dialog, "view")).PerformClick();
                    };
                    dismissal.Start();
                    ClickDialog(typeof(ConfirmationDialog), true,
                        () => ((Button)Field(registration, "saveLogin")).PerformClick());
                    WaitUntil(() => Field(members, "selected") != null, "member registration Confirm persisted");
                    dismissal.Stop();
                }
                Check(credentialsShown, "member temporary-credential screen shown");
                Check(App.Member.Members().Any(m => m.MemberId == registeredCard && m.MemberType == "Faculty"),
                    "registered Faculty member persisted");
            });

        using (var members = new Member())
            WithPage(members, () =>
            {
                var registration = Field(members, "registration");
                Invoke(registration, "Display", new MemberDetails {
                    MemberId = "M-DISC-" + Key, FullName = "Discard Me", MemberType = "Student",
                    Email = "discard-" + Key + "@library.test", Registered = "2026-01-01", Expires = "2099-01-01"
                });
                Invoke(members, "ShowPanel", registration, "Register member");
                ((TextBox)Field(registration, "fullName")).Text = "Edited Discard";
                string before = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(registration, "cancel")).PerformClick());
                Check(Snapshot() == before && members.HasChanges, "registration discard Cancel keeps edits and database");
                ClickDialog(typeof(ConfirmationDialog), true,
                    () => ((Button)Field(registration, "cancel")).PerformClick());
                Check(Snapshot() == before && !members.HasChanges,
                    "registration discard Confirm leaves database unchanged");
            });

        using (var catalog = new Catalog())
            WithPage(catalog, () =>
            {
                string importName = "Imported " + Key;
                catalog.SetImportPreview(new[] { new CatalogTitle {
                    Title = importName, Author = "Import Author", Category = "Test", ResourceType = "Book"
                } });
                var importView = Field(catalog, "importView");
                Invoke(catalog, "ShowPanel", importView, "Import titles");
                string beforeImport = Snapshot();
                ClickDialog(typeof(ConfirmationDialog), false,
                    () => ((Button)Field(importView, "ImportTitlesButton")).PerformClick());
                Check(Snapshot() == beforeImport, "catalog import Cancel leaves database unchanged");
                ClickDialog(typeof(ConfirmationDialog), true,
                    () => ((Button)Field(importView, "ImportTitlesButton")).PerformClick());
                WaitUntil(() => App.Catalog.Catalog().Any(t => t.Title == importName), "catalog import Confirm persisted");
            });

        var reserved = new CatalogTitle { Title = "Reserve " + Key, Author = "Test Author", Category = "Test", ResourceType = "Book" };
        reserved.Copies.Add(new CatalogCopy { Accession = "RES-" + Key, Shelf = "R1", Status = "Available" });
        App.Catalog.SaveTitles(new[] { reserved });
        string reserveEmail = "reserve-" + Key + "@library.test";
        string reserveTemp = App.Member.SaveMember(new MemberDetails {
            MemberId = "M-RES-" + Key, FullName = "Reservation Member", MemberType = "Student",
            Email = reserveEmail, Registered = "2026-01-01", Expires = "2099-01-01"
        });
        App.Auth.Logout();
        Check(App.Auth.Login("staff@library.test", adminPassword)?.Role == "Library Staff", "staff login for reservation setup");
        App.Circulation.Checkout(member.MemberId, "RES-" + Key, true);
        App.Auth.Logout();
        Check(App.Auth.Login(reserveEmail, reserveTemp)?.Temporary == true, "reservation member temporary login");
        string reservePassword = AuthenticationService.Generate();
        App.Auth.ChangePassword(reservePassword);
        App.Auth.Logout();
        Check(App.Auth.Login(reserveEmail, reservePassword)?.Role == "Library Member", "reservation member normal login");
        using (var account = new MyAccount())
            WithPage(account, () =>
            {
                var selectedTitle = App.Catalog.Catalog().Single(t => t.Title == reserved.Title);
                typeof(MyAccount).GetField("selectedTitle", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(account, selectedTitle);
                CancelThenConfirm(typeof(ConfirmReservation),
                    () => Invoke(account, "ConfirmSelectedReservation", null, EventArgs.Empty), "reservation");
                Check(App.Circulation.Reservations().AsEnumerable().Any(r => (int)r["title_id"] == selectedTitle.Id),
                    "reservation persisted");
            });

        string beforeSignOut = Snapshot();
        using (var main = MainForm.CreateMember())
        {
            main.Show();
            Application.DoEvents();
            ClickDialog(typeof(ConfirmationDialog), false, main.RequestSignOut);
            Check(Snapshot() == beforeSignOut && !main.IsDisposed, "sign-out Cancel keeps session and database");
            ClickDialog(typeof(ConfirmationDialog), true, main.RequestSignOut);
            Check(Snapshot() == beforeSignOut && !main.Visible, "sign-out Confirm closes session without database write");
        }

        App.Auth.Logout();
        Check(App.Auth.Login("staff@library.test", adminPassword)?.Role == "Library Staff", "staff login for navigation checks");
        using (var main = new MainForm(true))
        {
            main.Show();
            Application.DoEvents();
            var circulation = Field(main, "circulation");
            var checkout = Field(circulation, "checkoutView");
            var card = (TextBox)Field(checkout, "memberId");
            card.Text = member.MemberId;
            string beforeNavigation = Snapshot();
            ClickDialog(typeof(ConfirmationDialog), false,
                () => Invoke(main, "ShowPage", Field(main, "members")));
            Check(Snapshot() == beforeNavigation && ((Control)circulation).Visible,
                "page navigation Cancel keeps checkout and database");
            ClickDialog(typeof(ConfirmationDialog), true,
                () => Invoke(main, "ShowPage", Field(main, "members")));
            Check(Snapshot() == beforeNavigation && !((Control)circulation).Visible,
                "page navigation Confirm discards checkout without database write");
            Invoke(main, "ShowPage", circulation);
            card.Text = member.MemberId;
            string beforeExit = Snapshot();
            ClickDialog(typeof(ConfirmationDialog), false, main.Close);
            Check(Snapshot() == beforeExit && !main.IsDisposed, "exit Cancel keeps application and database");
            ClickDialog(typeof(ConfirmationDialog), true, main.Close);
            Check(Snapshot() == beforeExit && !main.Visible, "exit Confirm closes application without database write");
        }
        Console.WriteLine("TOTAL PASS " + passed);
    }
}
