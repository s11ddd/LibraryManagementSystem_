using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal DataTable Loans(int? member=null)
        {
            var result=data.Tables["loans"].Clone();
            foreach (var r in Rows("loans").Where(x=>member==null || (int)x["member_id"]==member)
                .OrderByDescending(x=>(DateTime)x["checked_out_at"]))
            {
                var row=result.Rows.Add(r.ItemArray);
                var person=Find("people",(int)r["member_id"]);
                var policy=Rule((string)person["type_name"]);
                row["card_number"]=person["card_number"];
                row["title"]=Title((int)r["title_id"]).Title;
                row["today"]=Today;
                row["loan_days"]=policy["loan_days"];
                row["max_renewals"]=policy["max_renewals"];
                row["waiting"]=ActiveHolds.Any(h=>Equals(h["title_id"],r["title_id"]) && !Equals(h["member_id"],r["member_id"]));
            }
            return result;
        }

        internal DataTable OpenLoans(string card,string accession)
        {
            var result=data.Tables["loans"].Clone();
            foreach (DataRow row in Loans().Rows)
                if (row.IsNull("returned_at") && (string.IsNullOrEmpty(card)||Same(card,(string)row["card_number"])) &&
                    (string.IsNullOrEmpty(accession)||Same(accession,(string)row["accession_number"])))
                    result.Rows.Add(row.ItemArray);
            return result;
        }

        internal int Issue(DataRow member,DataRow copy,DateTime due,int user,DataRow reservation)
        {
            int id=Rows("loans").Count()+1;
            data.Tables["loans"].Rows.Add(id,member["member_id"],copy["copy_id"],copy["title_id"],member["card_number"],
                copy["title"],copy["accession_number"],DateTime.Now,due,null,0,member["daily_fine"],member["fine_cap"]);
            if (reservation!=null) reservation["closed"]="Claimed";
            return id;
        }

        internal int Receive(int loan,int user,decimal fine)
        {
            var row=Find("loans",loan);
            var returned = DateTime.Now;
            row["returned_at"]=returned;
            if (fine==0) return 0;
            int id=Rows("charges").Count()+1;
            int days = Math.Max(0, (returned.Date - ((DateTime)row["due_on"]).Date).Days);
            var charge = data.Tables["charges"].Rows.Add(id,row["member_id"],row["accession_number"],
                returned,fine,fine,row["title"]+" · Overdue");
            charge["days_overdue"] = days;
            charge["due_on"] = row["due_on"];
            charge["daily_rate"] = row["daily_rate_at_issue"];
            return id;
        }

        internal int Renew(int loan,int user,DateTime due)
        {
            var row=Find("loans",loan);
            data.Tables["renewalEvents"].Rows.Add(loan,DateTime.Now,row["due_on"],due,(int)row["renewals"]+1);
            row["due_on"]=due;
            row["renewals"]=(int)row["renewals"]+1;
            return loan;
        }

        internal DataRow FirstReservation(int title) => ActiveHolds.FirstOrDefault(r=>(int)r["title_id"]==title);
        internal bool AllBorrowed(int title)
        {
            var copies=Title(title).Copies.Where(c=>c.Status!="Withdrawn");
            return copies.Any() && copies.All(c=>CurrentLoan(c.CopyId)!=null);
        }

        internal DataTable Reservations(int member) => Queue(member);

        internal int Reserve(int member,int title)
        {
            if (ActiveHolds.Any(h=>(int)h["member_id"]==member && (int)h["title_id"]==title))
                throw new LibraryException("You already reserved this title.");
            int id=Rows("holds").Select(h=>(int)h[0]).DefaultIfEmpty().Max()+1;
            data.Tables["holds"].Rows.Add(id,member,title,Title(title).Title,DateTime.Now,"Pending");
            return id;
        }

        internal List<FineCharge> Charges(int member) => Rows("charges")
            .Where(r=>(member==0 || (int)r["member_id"]==member) && (decimal)r["balance"]>0)
            .Select(r=>new FineCharge {
                Id=(int)r[0], MemberId=(string)Find("people",(int)r["member_id"])["card_number"],
                Description=(string)r["description"], OriginalAmount=(decimal)r["original"],
                DaysOverdue=r["days_overdue"] as int?,
                DueDate=r["due_on"] as DateTime?,
                DailyFine=r["daily_rate"] as decimal?,
                AdjustmentReason=r["reason"] as string, Assessed=((DateTime)r["assessed_at"]).ToString("yyyy-MM-dd"),
                Balance=(decimal)r["balance"] }).ToList();

        internal decimal Balance(int id) => (decimal)Find("charges",id)["balance"];
        internal int Pay(int id,decimal amount,string method,string receipt,int user)
        {
            var row=Find("charges",id);
            row["receipt"]=receipt;
            row["method"]=method;
            Reduce(id,amount);
            int member=(int)row["member_id"];
            decimal remaining=Rows("charges").Where(c=>Equals(c["member_id"],member)).Sum(c=>(decimal)c["balance"]);
            var payment=Rows("payments").FirstOrDefault(p=>Equals(p["receipt"],receipt));
            if(payment==null)
                data.Tables["payments"].Rows.Add(member,receipt,DateTime.Now,amount,method,Find("users",user)["role"],remaining);
            else
            {
                payment["amount"]=(decimal)payment["amount"]+amount;
                payment["remaining"]=remaining;
            }
            return id;
        }

        internal void AdjustTotal(FineCharge[] items,decimal difference,string reason,int user)
        {
            data.Tables["adjustments"].Rows.Add(Find("charges",items[0].Id)["member_id"],DateTime.Now,
                items.Sum(c=>c.Balance),difference,reason,Find("users",user)["role"]);
            if(difference>0)
            {
                var first=Find("charges",items[0].Id);
                data.Tables["charges"].Rows.Add(Rows("charges").Count()+1,first["member_id"],null,
                    Today,difference,difference,"Adjustment",reason);
                return;
            }
            // Apply a reduction to the oldest balances first.
            foreach(var item in items)
            {
                var reduction=Math.Min(item.Balance,-difference);
                Find("charges",item.Id)["reason"]=reason;
                Reduce(item.Id,reduction);
                difference+=reduction;
                if(difference==0)break;
            }
        }
        internal int Adjust(int id,decimal amount,string reason,int user)
        {
            data.Tables["adjustments"].Rows.Add(Find("charges",id)["member_id"],DateTime.Now,
                Balance(id),-amount,reason,Find("users",user)["role"]);
            return Reduce(id,amount);
        }

        private int Reduce(int id,decimal amount)
        {
            Find("charges",id)["balance"]=Balance(id)-amount;
            return id;
        }
    }
}
