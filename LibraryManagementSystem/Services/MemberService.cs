using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal interface IMemberService
    {
        List<MemberDetails> Members();
        string SaveMember(MemberDetails member);
    }

    internal sealed class MemberService : LibraryService, IMemberService
    {
        internal MemberService(IStore store, IAuthenticationService auth) : base(store, auth) { }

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
            Require(!string.IsNullOrWhiteSpace(m.FullName) && !string.IsNullOrWhiteSpace(m.MemberId)
                && !string.IsNullOrWhiteSpace(m.MemberType) && System.Text.RegularExpressions.Regex.IsMatch(m.Email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"),
                "Enter a name, member ID, configured type and valid email.");
            if (!DateTime.TryParse(m.Registered, out var start) || !DateTime.TryParse(m.Expires, out var end) || end < start)
                throw new LibraryException("Check registration and expiry dates (yyyy-MM-dd).");
            Require(m.Id == 0 || new[] { "Active", "Inactive", "Suspended" }.Contains(m.Status), "Use Active, Inactive or Suspended.");
            string password = m.Id == 0 ? AuthenticationService.Generate() : null;
            string hash = password == null ? null : AuthenticationService.Hash(password);
            m.Id = Run((db, u) =>
            {
                var id = db.SaveMember(m, start, end);
                if (hash != null) db.CreateAccount(m.Email, hash, "Library Member", true, id, m.FullName);
                return id;
            });
            return password;
        }
    }
}
