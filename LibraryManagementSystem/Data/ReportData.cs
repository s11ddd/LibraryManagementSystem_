using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal DataRow Totals() => One(@"SELECT
            (SELECT COUNT(*) FROM Loan WHERE checked_out_at>=CURDATE()),
            (SELECT COUNT(*) FROM Loan WHERE returned_at>=CURDATE()),
            (SELECT COUNT(*) FROM Loan WHERE returned_at IS NULL),
            (SELECT COUNT(*) FROM LoanDetails WHERE returned_at IS NULL AND due_on<CURDATE()),
            (SELECT COUNT(*) FROM Member WHERE status='Active' AND CURDATE() BETWEEN registered_on AND expires_on),
            (SELECT COUNT(*) FROM Title WHERE archived_at IS NULL),
            (SELECT COUNT(*) FROM Reservation WHERE closed_at IS NULL)");

        internal DataTable Overdue(DateTime start, DateTime end, string type) =>
            Query(@"SELECT l.full_name,l.title,l.due_on FROM LoanDetails l JOIN Member m USING(member_id)
                JOIN MemberType p USING(member_type_id) WHERE returned_at IS NULL AND due_on<CURDATE()
                AND due_on BETWEEN @p0 AND @p1 AND (@p2='All types' OR type_name=@p2) ORDER BY due_on", start, end, type);

        internal DataTable ActiveMembers(DateTime start, DateTime end) =>
            Query(@"SELECT full_name,type_name,status FROM Member JOIN MemberType USING(member_type_id)
                WHERE status='Active' AND CURDATE() BETWEEN registered_on AND expires_on
                AND registered_on BETWEEN @p0 AND @p1 ORDER BY full_name", start, end);

        internal DataTable Collection(DateTime start, DateTime end) =>
            Query(@"SELECT IF(l.loan_id IS NULL,c.condition,'Borrowed') stock,COUNT(*),
                MAX((SELECT MAX(verified_at) FROM StockCheck WHERE copy_id=c.copy_id)) verified
                FROM BookCopy c JOIN Title t USING(title_id) LEFT JOIN Loan l ON open_copy=c.copy_id
                WHERE archived_at IS NULL AND acquired_on BETWEEN @p0 AND @p1 GROUP BY stock", start, end);

        internal DataTable Usage(DateTime start, DateTime end) =>
            Query(@"SELECT day_value,SUM(issued),SUM(received) FROM
                (SELECT DATE(checked_out_at) day_value,1 issued,0 received FROM Loan
                UNION ALL SELECT DATE(returned_at),0,1 FROM Loan WHERE returned_at IS NOT NULL) activity
                WHERE day_value BETWEEN @p0 AND @p1 GROUP BY day_value ORDER BY day_value", start, end);
    }
}
