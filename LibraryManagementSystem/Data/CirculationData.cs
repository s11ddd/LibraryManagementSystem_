using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private const string BorrowerFacts = @"SELECT m.*,p.*,CURDATE() today,
                (SELECT COUNT(*) FROM Loan WHERE member_id=m.member_id AND returned_at IS NULL) borrowed,
                EXISTS(SELECT 1 FROM LoanDetails WHERE member_id=m.member_id AND returned_at IS NULL AND due_on<CURDATE()) overdue,
                COALESCE((SELECT SUM(balance) FROM Balances WHERE member_id=m.member_id),0) outstanding
                FROM Member m JOIN MemberType p USING(member_type_id)";

        internal DataRow FindBorrower(string card) =>
            Query(BorrowerFacts + " WHERE m.card_number=@p0", card).AsEnumerable().SingleOrDefault();

        internal DataRow Borrower(string card, int id = 0)
        {
            var member = One(@"SELECT member_id FROM Member WHERE card_number=@p0 OR member_id=@p1 FOR UPDATE", card ?? "", id);
            return One(BorrowerFacts + " WHERE m.member_id=@p0", member[0]);
        }

        internal DataTable OpenLoans(string card, string accession) =>
            Query(@"SELECT l.*,p.loan_days,p.max_renewals,CURDATE() today,
                EXISTS(SELECT 1 FROM Reservation WHERE pending_title=l.title_id AND member_id<>l.member_id) waiting
                FROM LoanDetails l JOIN Member m USING(member_id) JOIN MemberType p USING(member_type_id)
                WHERE returned_at IS NULL AND (@p0='' OR l.card_number=@p0) AND (@p1='' OR accession_number=@p1)", card, accession);

        internal DataRow FirstReservation(int title) =>
            Query("SELECT * FROM Reservation WHERE pending_title=@p0 ORDER BY reservation_id LIMIT 1", title).AsEnumerable().FirstOrDefault();

        internal int Issue(DataRow member, DataRow copy, DateTime due, int user, DataRow reservation)
        {
            int loan = Execute(@"INSERT INTO Loan(member_id,copy_id,issued_by,initial_due_on,daily_rate_at_issue,fine_cap_at_issue)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5)", member["member_id"], copy["copy_id"], user, due, member["daily_fine"], member["fine_cap"]);
            if (reservation != null)
                Execute(@"UPDATE Reservation SET closed_at=NOW(),status='Fulfilled',assigned_copy_id=@p0
                    WHERE reservation_id=@p1", copy["copy_id"], reservation["reservation_id"]);
            return loan;
        }

        internal int Receive(int loan, int user, decimal fine)
        {
            Execute("UPDATE Loan SET returned_at=NOW(),received_by=@p0 WHERE loan_id=@p1 AND returned_at IS NULL", user, loan);
            return fine == 0 ? 0 : Execute("INSERT INTO Charge(loan_id,charge_type,amount) VALUES(@p0,'Overdue',@p1)", loan, fine);
        }

        internal int Renew(int loan, int user, DateTime due) =>
            Execute("INSERT INTO Renewal(loan_id,approved_by,new_due_on) VALUES(@p0,@p1,@p2)", loan, user, due);

        internal DataTable Reservations(int member) =>
            Query(@"SELECT t.title_id,title,placed_at,status FROM Reservation JOIN Title t USING(title_id)
                WHERE member_id=@p0 AND closed_at IS NULL ORDER BY placed_at", member);

        internal bool AllBorrowed(int title) =>
            Convert.ToBoolean(One(@"SELECT COUNT(*)>0 AND COUNT(*)=COUNT(l.loan_id) FROM BookCopy c
                LEFT JOIN Loan l ON l.open_copy=c.copy_id WHERE title_id=@p0 AND withdrawn_at IS NULL", title)[0]);

        internal int Reserve(int member, int title) =>
            Execute("INSERT INTO Reservation(member_id,title_id,status) VALUES(@p0,@p1,'Pending')", member, title);
    }
}
