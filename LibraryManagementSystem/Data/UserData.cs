using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal DataRow Login(string email) =>
            Query("SELECT * FROM UserAccount WHERE login_email=@p0 AND enabled", email).AsEnumerable().SingleOrDefault();

        internal bool Active(User user) =>
            Query(@"SELECT account_id FROM UserAccount WHERE account_id=@p0 AND role=@p1 AND enabled
                AND NOT must_change AND COALESCE(member_id,0)=@p2 LOCK IN SHARE MODE", user.Id, user.Role, user.MemberId).Rows.Count == 1;

        internal void ChangePassword(int id, string hash, string previous)
        {
            One("SELECT account_id FROM UserAccount WHERE account_id=@p0 AND enabled AND must_change AND password_hash=@p1 FOR UPDATE", id, previous);
            Execute("UPDATE UserAccount SET password_hash=@p1,must_change=0 WHERE account_id=@p0", id, hash);
        }

        internal int CreateAccount(string name, string hash, string role, bool enabled, int? member = null, string display = null) =>
            Execute(@"INSERT INTO UserAccount(login_email,display_name,password_hash,role,enabled,member_id,must_change)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1)", name, display ?? name, hash, role, enabled, member);

        internal DataTable Accounts() =>
            Query(@"SELECT account_id,login_email,role,IF(enabled,'Active','Inactive') status
                FROM UserAccount WHERE role IN (@p0,@p1) ORDER BY login_email", "Librarian", "Library Staff");

        internal int UpdateAccount(int id, string email, string role, bool enabled)
        {
            if (role != "Librarian" && role != "Library Staff")
                throw new LibraryException("Employee accounts must remain Librarian or Library Staff.");
            var row = One("SELECT member_id FROM UserAccount WHERE account_id=@p0 FOR UPDATE", id);
            if (!row.IsNull(0)) throw new LibraryException("Member logins are managed from Members.");
            return Execute("UPDATE UserAccount SET login_email=@p0,role=@p1,enabled=@p2 WHERE account_id=@p3", email, role, enabled, id);
        }

        internal DataTable Policy(string type) =>
            Query(@"SELECT max_loans,loan_days,max_renewals,daily_fine,fine_cap,IF(can_reserve,'Yes','No'),allowed_balance
                FROM MemberType WHERE type_name=@p0", type);

        internal int SavePolicy(string type, int max, int days, int renew, decimal rate, decimal cap, bool reserve, decimal limit) =>
            Execute(@"INSERT INTO MemberType(type_name,max_loans,loan_days,max_renewals,daily_fine,fine_cap,can_reserve,allowed_balance)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7) ON DUPLICATE KEY UPDATE max_loans=@p1,loan_days=@p2,
                max_renewals=@p3,daily_fine=@p4,fine_cap=@p5,can_reserve=@p6,allowed_balance=@p7", type, max, days, renew, rate, cap, reserve, limit);
    }
}
