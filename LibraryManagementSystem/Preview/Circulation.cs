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
            int id=connection==null?NextId("loans"):Execute(@"INSERT INTO Loan
                (member_id,copy_id,issued_by,initial_due_on,daily_rate_at_issue,fine_cap_at_issue)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",member["member_id"],copy["copy_id"],user,due,member["daily_fine"],member["fine_cap"]);
            data.Tables["loans"].Rows.Add(id,member["member_id"],copy["copy_id"],copy["title_id"],member["card_number"],
                copy["title"],copy["accession_number"],DateTime.Now,due,null,0,member["daily_fine"],member["fine_cap"]);
            if (reservation!=null) reservation["closed"]="Claimed";
            return id;
        }

        internal int Receive(int loan,int user,decimal fine)
        {
            var row=Find("loans",loan);
            var returned = DateTime.Now;
            if(!row.IsNull("returned_at"))throw new LibraryException("This copy was already returned.");
            if(connection!=null)Execute("UPDATE Loan SET returned_at=@p1,received_by=@p2 WHERE loan_id=@p0",loan,returned,user);
            row["returned_at"]=returned;
            if (fine==0) return 0;
            int id=connection==null?NextId("charges"):Execute(@"INSERT INTO Charge
                (member_id,loan_id,charge_type,amount,assessed_at) VALUES(@p0,@p1,'Overdue',@p2,@p3)",
                row["member_id"],loan,fine,returned);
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
            if(connection!=null)Execute("INSERT INTO Renewal(loan_id,approved_by,new_due_on) VALUES(@p0,@p1,@p2)",loan,user,due);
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
            int id=connection==null?NextId("holds"):Execute(@"INSERT INTO Reservation(member_id,title_id,status)
                VALUES(@p0,@p1,'Pending')",member,title);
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
        internal void SettleCash(FineCharge[] items,decimal cash,string receipt,int user)
        {
            int member=(int)Find("charges",items[0].Id)["member_id"];
            int payment=CreateReceipt(member,items.Sum(c=>c.Balance),cash,receipt,user);
            foreach(var item in items)ApplyPayment(item.Id,item.Balance,receipt,user,payment,cash);
        }

        private int CreateReceipt(int member,decimal amount,decimal cash,string receipt,int user)
        {
            if(amount<=0 || cash<amount)throw new LibraryException("Check the cash received.");
            return connection==null?0:Execute(@"INSERT INTO Payment
                (member_id,receipt_number,amount,cash_received,received_by) VALUES(@p0,@p1,@p2,@p3,@p4)",
                member,receipt,amount,cash,user);
        }

        internal int Pay(int id,decimal amount,string method,string receipt,int user)
        {
            if(method!="Cash")throw new LibraryException("Only cash payments are supported.");
            int payment=CreateReceipt((int)Find("charges",id)["member_id"],amount,amount,receipt,user);
            return ApplyPayment(id,amount,receipt,user,payment,amount);
        }

        private int ApplyPayment(int id,decimal amount,string receipt,int user,int paymentId,decimal cash)
        {
            const string method="Cash";
            var row=Find("charges",id);
            if(amount<=0 || amount>Balance(id))throw new LibraryException("The balance has changed.");
            if(connection!=null)Execute(@"INSERT INTO PaymentAllocation(payment_id,charge_id,member_id,amount)
                VALUES(@p0,@p1,@p2,@p3)",paymentId,id,row["member_id"],amount);
            row["paid_amount"]=(row["paid_amount"] as decimal? ?? 0m)+amount;
            row["receipt"]=receipt;
            row["method"]=method;
            Reduce(id,amount);
            int member=(int)row["member_id"];
            decimal remaining=Rows("charges").Where(c=>Equals(c["member_id"],member)).Sum(c=>(decimal)c["balance"]);
            var payment=Rows("payments").FirstOrDefault(p=>Equals(p["receipt"],receipt));
            if(payment==null)
                data.Tables["payments"].Rows.Add(member,receipt,DateTime.Now,amount,method,Find("users",user)["role"],remaining,cash);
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
                ApplyAdjustment(items[0].Id,difference,reason,user);
                return;
            }
            // Apply a reduction to the oldest balances first.
            foreach(var item in items)
            {
                var reduction=Math.Min(item.Balance,-difference);
                ApplyAdjustment(item.Id,-reduction,reason,user);
                difference+=reduction;
                if(difference==0)break;
            }
        }
        internal int Adjust(int id,decimal amount,string reason,int user)
        {
            data.Tables["adjustments"].Rows.Add(Find("charges",id)["member_id"],DateTime.Now,
                Balance(id),-amount,reason,Find("users",user)["role"]);
            ApplyAdjustment(id,-amount,reason,user);
            return id;
        }

        private void ApplyAdjustment(int id,decimal delta,string reason,int user)
        {
            if(Balance(id)+delta<0)throw new LibraryException("The adjustment exceeds the balance.");
            if(connection!=null)Execute(@"INSERT INTO Adjustment(charge_id,amount_delta,reason,approved_by)
                VALUES(@p0,@p1,@p2,@p3)",id,delta,reason,user);
            Find("charges",id)["reason"]=reason;
            Reduce(id,-delta);
        }

        private int Reduce(int id,decimal amount)
        {
            Find("charges",id)["balance"]=Balance(id)-amount;
            return id;
        }
    }
}
