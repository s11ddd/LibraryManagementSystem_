using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private IEnumerable<DataRow> ActiveHolds => Rows("holds").Where(h => h.IsNull("closed"));
        private DataRow HeldCopy(int copy) => ActiveHolds.FirstOrDefault(h => Equals(h["copy_id"],copy));

        // A reservation is for a title. Assign a specific copy only when it becomes lendable.
        // Expire old holds and assign free copies in queue order.
        internal void Allocate(DateTime now)
        {
            foreach (var hold in ActiveHolds.ToArray())
            {
                if (!hold.IsNull("deadline") && (DateTime)hold["deadline"] <= now)
                {
                    hold["closed"]="Expired";
                    continue;
                }
                if (hold.IsNull("copy_id")) continue;
                var copy=Copies.Single(c=>c.CopyId==(int)hold["copy_id"]);
                if (copy.Status!="Available" || CurrentLoan(copy.CopyId)!=null)
                {
                    hold["copy_id"]=DBNull.Value;
                    hold["deadline"]=hold["ready_at"]=DBNull.Value;
                }
            }
            foreach (var hold in ActiveHolds.Where(h=>h.IsNull("copy_id")))
            {
                var copy=Title((int)hold["title_id"]).Copies.FirstOrDefault(c=>
                    c.Status=="Available" && CurrentLoan(c.CopyId)==null && HeldCopy(c.CopyId)==null);
                if (copy==null) continue;
                hold["copy_id"]=copy.CopyId;
                var member=Find("people",(int)hold["member_id"]);
                hold["ready_at"]=now;
                hold["deadline"]=now.AddDays((int)Rule((string)member["type_name"])["pickup_days"]);
            }
        }

        internal void SaveReservations()
        {
            foreach(var hold in Rows("holds").Where(r=>r.RowState!=DataRowState.Unchanged))
            {
                bool closed=!hold.IsNull("closed");
                string status=closed?(string)hold["closed"]:hold.IsNull("copy_id")?"Pending":"Ready for pickup";
                Execute(@"UPDATE Reservation SET status=@p1,assigned_copy_id=@p2,ready_at=@p3,
                    pickup_deadline=@p4,closed_at=IF(@p5,NOW(),NULL) WHERE reservation_id=@p0",
                    hold[0],status,hold["copy_id"],hold["ready_at"],hold["deadline"],closed);
            }
        }

        internal DataRow Pickup(int copy,int? expected)
        {
            var hold=HeldCopy(copy);
            if (expected.HasValue && (hold==null || (int)hold[0]!=expected.Value))
                throw new LibraryException("This hold has changed. Reopen Reservations to refresh the queue.");
            return hold;
        }

        internal DataTable Queue(int member=0)
        {
            var result=Table("reservation_id title_id title author member_id card_number full_name placed_at status pickup_by accession active");
            var positions=new Dictionary<int,int>();
            foreach (var hold in Rows("holds"))
            {
                int id=(int)hold["title_id"];
                bool active=hold.IsNull("closed");
                bool assigned=!hold.IsNull("copy_id");
                positions.TryGetValue(id,out int ahead);
                if (active && !assigned) positions[id]=ahead+1;
                if (member==0 ? !active : (int)hold["member_id"]!=member) continue;
                var person=Find("people",(int)hold["member_id"]);
                var book=Title(id);
                string status=!active ? (string)hold["closed"] : assigned ? "Ready for pickup" :
                    ahead==0 ? "Next in line" : "Waiting · "+(ahead+1);
                var copy=assigned ? book.Copies.Single(c=>c.CopyId==(int)hold["copy_id"]) : null;
                result.Rows.Add(hold[0],id,book.Title,book.Author,person[0],person["card_number"],person["full_name"],
                    hold["placed_at"],status,active?hold["deadline"]:DBNull.Value,copy?.Accession,active);
            }
            return result;
        }
    }
}
