using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal interface ICirculationService
    {
        Loan Checkout(string card, string accession, bool confirm);
        List<Loan> OpenLoans(string card, string accession);
        FineCharge Return(Loan selected);
        void Renew(Loan selected);
    }

    // ISP - Reservation clients need no checkout operations.
    internal interface IReservationService
    {
        DataTable Reservations();
        void Reserve(int title);
    }

    // SRP - Enforce borrowing, return and renewal rules.
    internal sealed partial class CirculationService : LibraryService, ICirculationService, IReservationService
    {
        internal CirculationService(IStore store, IUserSession auth) : base(store, auth) { }

        private static void Eligible(DataRow m, bool checkout)
        {
            var today = (DateTime)m["today"];
            Require((string)m["status"] == "Active" && (DateTime)m["registered_on"] <= today && (DateTime)m["expires_on"] >= today,
                "Membership is inactive or expired.");
            Require(!Convert.ToBoolean(m["overdue"]), "Return overdue books first.");
            Require(Convert.ToDecimal(m["outstanding"]) <= (decimal)m["allowed_balance"], "Unpaid fines exceed the policy limit.");
            if (checkout) Require(Convert.ToInt32(m["borrowed"]) < (int)m["max_loans"], "Borrowing limit reached.");
        }

#if UI_PREVIEW
        internal DataTable ReservationQueue() => Run((db,u) => db.Queue());
        public Loan Checkout(string card, string accession, bool confirm) => Checkout(card,accession,confirm,null);
        internal Loan Checkout(string card, string accession, bool confirm, int? reservationId) => Run((db,u) =>
#else
        public Loan Checkout(string card, string accession, bool confirm) => Run((db, u) =>
#endif
        {
            var m = db.Borrower(card);
            Eligible(m, true);
            var c = db.Copy(accession);
            Require(c.IsNull("archived_at") && !Convert.ToBoolean(c["reference_only"]) &&
                c.IsNull("loan_id") && (string)c["condition"] == "Available", "This copy is unavailable.");
#if UI_PREVIEW
            var hold = db.Pickup((int)c["copy_id"],reservationId);
#else
            var hold = db.FirstReservation((int)c["title_id"]);
#endif
            Require(hold == null || (int)hold["member_id"] == (int)m["member_id"], "Reserved for another member.");
            var today = (DateTime)m["today"];
            var loan = new Loan
            {
                Card = card,
                Accession = accession,
                Title = (string)c["title"],
                Shelf = (string)c["shelf"],
                Today = today,
                Due = today.AddDays((int)m["loan_days"]),
                Proposed = today.AddDays(2 * (int)m["loan_days"])
            };
            if (confirm) loan.Id = db.Issue(m, c, loan.Due, u.Id, hold);
            return loan;
        });

        private static Loan ReadLoan(DataRow r)
        {
            var today = (DateTime)r["today"];
            var due = (DateTime)r["due_on"];
            int count = Convert.ToInt32(r["renewals"]);
            return new Loan
            {
                Id = (int)r["loan_id"],
                Card = (string)r["card_number"],
                Accession = (string)r["accession_number"],
                Title = (string)r["title"],
                Today = today,
                Due = due,
                Proposed = due.AddDays((int)r["loan_days"]),
                Renewals = count,
                Restriction = due < today ? "Overdue" : count >= (int)r["max_renewals"] ? "Limit reached" :
                    Convert.ToBoolean(r["waiting"]) ? "Reserved" : null,
                Fine = Math.Min((decimal)r["fine_cap_at_issue"], Math.Max(0, (today - due).Days) * (decimal)r["daily_rate_at_issue"])
            };
        }

        public List<Loan> OpenLoans(string card, string accession) =>
            Run((db, u) => db.OpenLoans(card, accession).AsEnumerable().Select(ReadLoan).ToList());

        private static Loan Recheck(Repository db, Loan selected)
        {
            var copy = db.Copy(selected.Accession);
            Require(!copy.IsNull("loan_id") && (int)copy["loan_id"] == selected.Id, "Loan changed. Refresh the list.");
            var matches = db.OpenLoans(selected.Card, selected.Accession);
            Require(matches.Rows.Count == 1, "Loan changed. Refresh the list.");
            var loan = ReadLoan(matches.Rows[0]);
            Require(selected.Due == loan.Due && selected.Fine == loan.Fine && selected.Proposed == loan.Proposed, "Terms changed. Refresh the list.");
            return loan;
        }

        public FineCharge Return(Loan selected) => Run((db, u) =>
        {
            db.Borrower(selected.Card);
            var loan = Recheck(db, selected);
            int charge = db.Receive(loan.Id, u.Id, loan.Fine);
            return charge == 0 ? null : new FineCharge
            {
                Id = charge,
                MemberId = loan.Card,
                Description = "Overdue · " + loan.Accession,
                Assessed = MemberService.Date(loan.Today),
                Balance = loan.Fine
            };
        });

        public void Renew(Loan selected) => Run((db, u) =>
        {
            Eligible(db.Borrower(selected.Card), false);
            var loan = Recheck(db, selected);
            Require(loan.Restriction == null, loan.Restriction);
            return db.Renew(loan.Id, u.Id, loan.Proposed);
        });

        public DataTable Reservations() => Run((db, u) => db.Reservations(u.MemberId), Access.Member);

        public void Reserve(int title) => Run((db, u) =>
        {
            var member = db.Borrower(null, u.MemberId);
            Eligible(member, false);
            Require(Convert.ToBoolean(member["can_reserve"]), "Policy does not allow reservations.");
            var t = db.LockTitle(title);
            Require(t.IsNull("archived_at") && !Convert.ToBoolean(t["reference_only"]) && db.AllBorrowed(title),
                "Only titles with all copies on loan can be reserved.");
            return db.Reserve(u.MemberId, title);
        }, Access.Member);
    }
}
