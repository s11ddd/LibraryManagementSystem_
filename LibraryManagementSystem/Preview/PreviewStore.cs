using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal interface IStore
    {
        T Run<T>(Func<Repository, T> action);
    }

    // Tests use a disposable copy. Desktop requests use a fresh transactional view.
    internal sealed class PreviewStore : IStore
    {
#if TEST_FIXTURES
        private readonly object gate = new object();
        private Repository state;

        public T Run<T>(Func<Repository, T> action)
        {
            lock (gate)
            {
                if (state == null) state = new Repository();
                var next = new Repository(state);
                next.Allocate(DateTime.Now);
                T result = action(next);
                next.Allocate(DateTime.Now);
                state = next;
                return result;
            }
        }
#else
        private readonly MySqlHelper mysql = new MySqlHelper();

        public T Run<T>(Func<Repository,T> action) => mysql.ReadSnapshot(db => {
            db.LoadForRequest();
            db.Allocate(DateTime.Now);
            var result = action(db);
            db.Allocate(DateTime.Now);
            db.SaveReservations();
            return result;
        });
#endif
    }

    internal sealed partial class Repository
    {
        private readonly DataSet data = new DataSet();
        private static DateTime Today => DateTime.Today;
        private static bool Same(string a, string b) => string.Equals(a,b,StringComparison.OrdinalIgnoreCase);
        private static DataTable Table(string fields)
        {
            var table = new DataTable();
            foreach (string key in fields.Split(' ')) table.Columns.Add(key, typeof(object));
            return table;
        }

        private void Define(string name, string fields)
        {
            var table = Table(fields);
            table.TableName = name;
            data.Tables.Add(table);
        }

        private EnumerableRowCollection<DataRow> Rows(string name) => data.Tables[name].AsEnumerable();
        private DataRow Find(string name, int id) => Rows(name).FirstOrDefault(r => (int)r[0] == id)
            ?? throw new LibraryException("Record unavailable. Check the identifier.");

        internal Repository(Repository other)
        {
            data = other.data.Copy();
            titles = other.titles.Select(CloneTitle).ToList();
        }

        private void DefineTables()
        {
            Define("users","account_id login_email role status password_hash member_id must_change um_id first_name middle_name last_name");
            Define("rules","max_loans loan_days max_renewals daily_fine fine_cap can_reserve allowed_balance type_name pickup_days");
            Define("people","member_id card_number full_name type_name email phone address registered_on expires_on status outstanding");
            Define("loans","loan_id member_id copy_id title_id card_number title accession_number checked_out_at due_on returned_at renewals daily_rate_at_issue fine_cap_at_issue today loan_days max_renewals waiting");
            Define("noticeReads","account_id event_key");
            Define("holds","reservation_id member_id title_id title placed_at status copy_id deadline closed ready_at");
            Define("charges","charge_id member_id accession_number assessed_at balance original description reason receipt method days_overdue daily_rate due_on paid_amount");
            Define("renewalEvents","loan_id renewed_at old_due new_due number");
            Define("payments","member_id receipt paid_at amount method processor remaining cash_received");
            Define("adjustments","member_id adjusted_at original difference reason approver");
            Define("catalogDates","title_id created");
            Define("stock","copy_id acquired verified withdrawal_reason");
        }

        internal Repository()
        {
            DefineTables();
#if TEST_FIXTURES
            LoadTestFixtures();
#else
            new MySqlHelper().ReadSnapshot(db=>{ LoadFrom(db); return true; });
#endif
        }

        private bool hasPickupDays;
        internal bool SupportsPickupPeriod => hasPickupDays;
        internal void LoadForRequest()
        {
            DefineTables();
            // Serialize decisions about shared stock, loan limits and cash before the
            // first consistent read. MySQL releases these locks on commit or rollback.
            Query("SELECT member_type_id FROM MemberType ORDER BY member_type_id FOR UPDATE");
            LoadFrom(this);
            data.AcceptChanges();
        }

        private void LoadFrom(Repository db)
        {
                var rules=db.Query("SELECT * FROM MemberType");
                hasPickupDays=rules.Columns.Contains("pickup_days");
                foreach(DataRow r in rules.Rows)
                    LoadPolicy((string)r["type_name"],(int)r["max_loans"],(int)r["loan_days"],
                        (int)r["max_renewals"],(decimal)r["daily_fine"],(decimal)r["fine_cap"],
                        Convert.ToBoolean(r["can_reserve"]),(decimal)r["allowed_balance"],hasPickupDays?(int)r["pickup_days"]:1);
                foreach(DataRow r in db.Query(@"SELECT member_id,card_number,full_name,type_name,email,phone,
                    address,registered_on,expires_on,status FROM Member JOIN MemberType USING(member_type_id)").Rows)
                    data.Tables["people"].Rows.Add(r["member_id"],r["card_number"],r["full_name"],r["type_name"],
                        r["email"],r["phone"].ToString(),r["address"].ToString(),r["registered_on"],r["expires_on"],r["status"],0m);
                foreach(DataRow r in db.Query(@"SELECT account_id,login_email,role,enabled,member_id,must_change,
                    um_id,display_name FROM UserAccount").Rows)
                {
                    var parts=r["display_name"].ToString().Split(' ');
                    data.Tables["users"].Rows.Add(r["account_id"],r["login_email"],r["role"],
                        Convert.ToBoolean(r["enabled"])?"Active":"Inactive",DBNull.Value,r["member_id"],
                        Convert.ToBoolean(r["must_change"]),r["um_id"],parts[0],string.Join(" ",parts.Skip(1).Take(Math.Max(0,parts.Length-2))),parts.Length>1?parts.Last():"");
                }
                LoadCatalog(db);
                LoadActivity(db);
                LoadLedger(db);

        }
    }
}
