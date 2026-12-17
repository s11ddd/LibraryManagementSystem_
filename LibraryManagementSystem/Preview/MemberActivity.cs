using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal sealed class MemberActivity
    {
        internal DataRow Profile;
        internal DataTable Loans, Reservations, Fines, Payments;
    }

    internal sealed partial class CirculationService
    {
        internal MemberActivity MyActivity()=>Run((db,u)=>db.Activity(u.MemberId),Access.Member);
        internal void CancelReservation(int id)=>Run((db,u)=>{
            db.CancelReservation(u.MemberId,id);
            return true;
        },Access.Member);
    }
}

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal void CancelReservation(int member,int id)
        {
            var hold=ActiveHolds.FirstOrDefault(h=>Equals(h[0],id) && Equals(h["member_id"],member));
            if(hold==null)throw new LibraryException("This reservation is no longer active.");
            hold["closed"]="Cancelled";
            hold["copy_id"]=hold["deadline"]=hold["ready_at"]=DBNull.Value;
            // PreviewStore allocates released copies to the next eligible hold on commit.
        }

        internal Services.MemberActivity Activity(int member)
        {
            var fines=Table("title status adjusted balance");
            var payments=data.Tables["payments"].Clone();
            foreach(var row in Rows("charges").Where(r=>Equals(r["member_id"],member)).Reverse())
            {
                decimal balance=(decimal)row["balance"];
                decimal paid=row["paid_amount"] as decimal? ?? 0m;
                string status=balance==0?(paid>0?"Paid":"Waived"):(paid>0?"Partly paid":"Unpaid");
                string title=(string)row["description"];
                const string suffix=" · Overdue";
                if(title.EndsWith(suffix))title=title.Substring(0,title.Length-suffix.Length);
                fines.Rows.Add(title,status,paid+balance,balance);
            }
            foreach(var row in Rows("payments").Where(r=>Equals(r["member_id"],member)).OrderByDescending(r=>r["paid_at"]))
                payments.ImportRow(row);
            return new Services.MemberActivity{Profile=Borrower(null,member),Loans=Loans(member),
                Reservations=Queue(member),Fines=fines,Payments=payments};
        }
    }
}