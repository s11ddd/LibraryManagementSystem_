using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private static bool Between(DateTime value,DateTime start,DateTime end) => value.Date>=start.Date && value.Date<=end.Date;

        internal DataRow Totals() => Table("issued returned open overdue members titles reservations").Rows.Add(
            Rows("loans").Count(r=>((DateTime)r["checked_out_at"]).Date==Today),
            Rows("loans").Count(r=>!r.IsNull("returned_at") && ((DateTime)r["returned_at"]).Date==Today),
            Rows("loans").Count(r=>r.IsNull("returned_at")),
            Rows("loans").Count(r=>r.IsNull("returned_at") && (DateTime)r["due_on"]<Today),
            ActiveMembers(DateTime.MinValue,DateTime.MaxValue).Rows.Count,titles.Count(t=>!t.Archived),ActiveHolds.Count());

        internal DataTable Overdue(DateTime start,DateTime end,string type)
        {
            var result=Table("full_name title due_on");
            foreach (DataRow r in OpenLoans("","").Rows)
            {
                var person=Find("people",(int)r["member_id"]);
                var due=(DateTime)r["due_on"];
                if (due<Today && Between(due,start,end) && (type=="All types"||Same(type,(string)person["type_name"])))
                    result.Rows.Add(person["full_name"],r["title"],due);
            }
            return result;
        }

        internal DataTable ActiveMembers(DateTime start,DateTime end)
        {
            var result=Table("full_name type_name status");
            foreach (var r in Rows("people"))
                if ((string)r["status"]=="Active" && Between(Today,(DateTime)r["registered_on"],(DateTime)r["expires_on"])
                    && Between((DateTime)r["registered_on"],start,end))
                    result.Rows.Add(r["full_name"],r["type_name"],r["status"]);
            return result;
        }

        internal DataTable Collection(DateTime start,DateTime end)
        {
            var result=Table("stock count verified");
            foreach (var group in Catalog(true).SelectMany(t=>t.Copies)
                .Where(c=>Between((DateTime)Find("stock",c.CopyId)["acquired"],start,end)).GroupBy(c=>c.Status))
                result.Rows.Add(group.Key,group.Count(),group.Max(c=>Find("stock",c.CopyId)["verified"] as DateTime?));
            return result;
        }

        internal DataTable Usage(DateTime start,DateTime end)
        {
            var result=Table("day_value issued received");
            var issued=Rows("loans").Select(r=>((DateTime)r["checked_out_at"]).Date).ToList();
            var received=Rows("loans").Where(r=>!r.IsNull("returned_at")).Select(r=>((DateTime)r["returned_at"]).Date).ToList();
            foreach (var day in issued.Union(received).Where(d=>Between(d,start,end)).OrderBy(d=>d))
                result.Rows.Add(day,issued.Count(d=>d==day),received.Count(d=>d==day));
            return result;
        }
    }
}
