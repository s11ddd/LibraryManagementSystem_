using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
#if !TEST_FIXTURES
        internal DataRow Login(string email) =>
            Query("SELECT * FROM UserAccount WHERE login_email=@p0 AND enabled", email).AsEnumerable().SingleOrDefault();

        internal void ChangePassword(int id, string hash, string previous)
        {
            One("SELECT account_id FROM UserAccount WHERE account_id=@p0 AND enabled AND must_change AND BINARY password_hash=@p1 FOR UPDATE", id, previous);
            Execute("UPDATE UserAccount SET password_hash=@p1,must_change=0 WHERE account_id=@p0", id, hash);
        }

#endif
        internal bool SetupAccounts(string[] emails,string[] hashes)
        {
            // Start only on an unused account directory. Existing records are never reset.
            if(Query("SELECT account_id FROM UserAccount LIMIT 1 FOR UPDATE").Rows.Count!=0 ||
                Query("SELECT member_id FROM Member LIMIT 1 FOR UPDATE").Rows.Count!=0)
                throw new LibraryException("Existing accounts or members found. No accounts were overwritten.");
            var policy=Query("SELECT member_type_id FROM MemberType WHERE type_name='Faculty' FOR UPDATE");
            int type=policy.Rows.Count==0 ? Execute(@"INSERT INTO MemberType
                (type_name,max_loans,loan_days,max_renewals,can_reserve,daily_fine,fine_cap,allowed_balance)
                VALUES ('Faculty',10,30,3,1,2,500,0)") : (int)policy.Rows[0][0];
            var member=Execute(@"INSERT INTO Member
                (card_number,member_type_id,full_name,email,registered_on,expires_on,status)
                VALUES ('146134',@p0,'R. Torres',@p1,CURDATE(),CURDATE()+INTERVAL 1 YEAR,'Active')",type,emails[2]);
            var roles=new[]{"Librarian","Library Staff","Library Member"};
            var names=new[]{"S. Ochavillo","J. Landim","R. Torres"};
            for(int i=0;i<3;i++)
            {
                Execute(@"INSERT INTO UserAccount
                    (member_id,um_id,login_email,display_name,password_hash,role,enabled,must_change)
                    VALUES (@p0,@p1,@p2,@p3,@p4,@p5,1,1)",i==2?(int?)member:null,
                    emails[i].Split('.')[2],emails[i],names[i],hashes[i],roles[i]);
                var row=One("SELECT role,password_hash,member_id FROM UserAccount WHERE login_email=@p0 AND enabled",emails[i]);
                if((string)row["role"]!=roles[i] || (string)row["password_hash"]!=hashes[i] ||
                    (i==2 ? (int)row["member_id"]!=member : !row.IsNull("member_id")))
                    throw new LibraryException("Account verification failed. Changes rolled back.");
            }
            return true;
        }
    }
}
