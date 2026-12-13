using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal DataTable Members(int? id = null) => Query(@"SELECT m.*,type_name,
            COALESCE((SELECT SUM(balance) FROM Balances WHERE member_id=m.member_id),0) outstanding
            FROM Member m JOIN MemberType USING(member_type_id)
            WHERE @p0 IS NULL OR member_id=@p0 ORDER BY full_name", id);

        internal DataTable Loans(int? member = null) => Query(@"SELECT l.* FROM LoanDetails l
            WHERE @p0 IS NULL OR l.member_id=@p0 ORDER BY checked_out_at DESC", member);

        internal DataTable SelectableMemberTypes() =>
            Query(@"SELECT type_name FROM MemberType WHERE type_name IN (@p0,@p1)
                ORDER BY CASE type_name WHEN @p0 THEN 0 ELSE 1 END", "Student", "Faculty");

        internal int SaveMember(MemberDetails m, DateTime registered, DateTime expires)
        {
            var type = One(@"SELECT member_type_id FROM MemberType
                WHERE type_name=@p0 AND type_name IN (@p1,@p2)", m.MemberType, "Student", "Faculty")[0];
            if (m.Id == 0)
                return Execute(@"INSERT INTO Member(card_number,member_type_id,full_name,email,phone,address,registered_on,expires_on,status)
                    VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,'Active')", m.MemberId, type, m.FullName, m.Email, m.ContactNumber, m.Address, registered, expires);
            Execute(@"UPDATE Member SET member_type_id=@p1,full_name=@p2,email=@p3,phone=@p4,address=@p5,
                expires_on=@p6,status=@p7 WHERE member_id=@p0", m.Id, type, m.FullName, m.Email, m.ContactNumber, m.Address, expires, m.Status);
            Execute("UPDATE UserAccount SET login_email=@p1,display_name=@p2 WHERE member_id=@p0", m.Id, m.Email, m.FullName);
            return m.Id;
        }
    }
}
