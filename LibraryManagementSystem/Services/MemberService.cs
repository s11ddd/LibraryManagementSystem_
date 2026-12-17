using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal sealed class MemberSaveResult
    {
        internal string Password { get; set; }
        internal string Warning { get; set; }
    }

    internal interface IMemberService
    {
        List<MemberDetails> Members();
        string SaveMember(MemberDetails member);
        MemberSaveResult TrySaveMember(MemberDetails member);
    }

    // SRP - Register members and maintain their profiles.
    internal sealed class MemberService : LibraryService, IMemberService
    {
        internal MemberService(IStore store, IUserSession auth) : base(store, auth) { }

        internal DataTable MyLoans() => Run((db, u) => db.Loans(u.MemberId), Access.Member);

        internal static string Date(object value) => value == DBNull.Value ? "" : Convert.ToDateTime(value).ToString("yyyy-MM-dd");

        internal int LoanLimit(string memberType) =>
            Run((db, u) => Convert.ToInt32(db.Policy(memberType).Rows[0]["max_loans"]));

        public List<MemberDetails> Members() => Run((db, u) =>
        {
            var list = db.Members().AsEnumerable().ToDictionary(r => (int)r["member_id"], r => new MemberDetails
            {
                Id = (int)r["member_id"],
                MemberId = (string)r["card_number"],
                CardNumber = (string)r["card_number"],
                FullName = (string)r["full_name"],
                MemberType = (string)r["type_name"],
                Email = (string)r["email"],
                ContactNumber = r["phone"].ToString(),
                Address = r["address"].ToString(),
                Status = (string)r["status"],
                Registered = Date(r["registered_on"]),
                Expires = Date(r["expires_on"]),
                Outstanding = Convert.ToDecimal(r["outstanding"]),
                Standing = $"Due {r["outstanding"]:0.00}"
            });
            foreach (DataRow r in db.Loans().Rows)
            {
                if (!list.TryGetValue((int)r["member_id"], out var m)) continue;
                bool open = r.IsNull("returned_at");
                var loan = new MemberLoan
                {
                    Title = (string)r["title"],
                    Accession = (string)r["accession_number"],
                    CheckedOut = Date(r["checked_out_at"]),
                    Returned = Date(r["returned_at"]),
                    DueDate = Date(r["due_on"]) + (open ? " (open)" : " (returned)")
                };
                m.BorrowingHistory.Add(loan);
                if (open && (DateTime)r["due_on"] < DateTime.Today) m.OverdueLoans.Add(loan);
            }
            return list.Values.ToList();
        });

        public string SaveMember(MemberDetails m)
        {
            var result = TrySaveMember(m);
            if (result.Warning != null) throw new LibraryException(result.Warning);
            return result.Password;
        }

        public MemberSaveResult TrySaveMember(MemberDetails m)
        {
#if UI_PREVIEW && !TEST_FIXTURES
            if (!AuthenticationService.IsUniversityEmail(m.Email))
                return new MemberSaveResult { Warning = AuthenticationService.EmailGuidance };
#endif
            if (string.IsNullOrWhiteSpace(m.FullName) || string.IsNullOrWhiteSpace(m.MemberId)
                || string.IsNullOrWhiteSpace(m.MemberType) || !System.Text.RegularExpressions.Regex.IsMatch(m.Email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return new MemberSaveResult { Warning = "Enter a name, member ID, configured type and valid email." };
            if (!DateTime.TryParse(m.Registered, out var start) || !DateTime.TryParse(m.Expires, out var end) || end < start)
                return new MemberSaveResult { Warning = "Check registration and expiry dates (yyyy-MM-dd)." };
            if (m.Id != 0 && !new[] { "Active", "Inactive", "Suspended" }.Contains(m.Status))
                return new MemberSaveResult { Warning = "Use Active, Inactive or Suspended." };
            string warning = null;
#if UI_PREVIEW
            // Skip password hashing for duplicates. Recheck under the save lock.
            if (m.Id == 0)
            {
                warning = Run((db, u) => db.MemberConflict(m));
                if (warning != null) return new MemberSaveResult { Warning = warning };
            }
#endif
            string password = m.Id == 0 ? AuthenticationService.Generate() : null;
            string hash = password == null ? null : AuthenticationService.Hash(password);
            int savedId = Run((db, u) =>
            {
#if UI_PREVIEW
                warning = db.MemberConflict(m);
                if (warning != null) return 0;
#endif
                var id = db.SaveMember(m, start, end);
                if (hash != null) db.CreateAccount(m.Email, hash, "Library Member", true, id, m.FullName);
                return id;
            });
            if (warning != null) return new MemberSaveResult { Warning = warning };
            m.Id = savedId;
            return new MemberSaveResult { Password = password };
        }
    }
}
