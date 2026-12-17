using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    // ISP - The screen needs only formatted report rows.
    internal interface IReportReader
    {
        ReportRows ReadPreview(string report, DateTime from, DateTime to);
    }

    // ISP - Report builders need queries only.
    internal interface IReportSource
    {
        IEnumerable<DataRow> Rows(string table);
        DataRow Find(string table, int id);
        CatalogTitle Title(int id);
        IEnumerable<CatalogTitle> ActiveCatalog();
        DataRow CurrentLoan(int copy);
        int LoanLimit(string type);
        decimal Balance(int member);
    }

    // SRP (Single Responsibility) - Format one report from a single snapshot.
    internal sealed class ReportReader
    {
        private readonly IReportSource source;
        private readonly DateTime from, to;
        private readonly string report;
        private readonly ReportRows result = new ReportRows();
        private static DateTime Today => DateTime.Today;

        private ReportReader(IReportSource source, string report, DateTime from, DateTime to)
        {
            this.source = source;
            this.report = report;
            this.from = from;
            this.to = to;
        }

        internal static ReportRows Build(IReportSource source, ReportDefinition definition, DateTime from, DateTime to)
        {
            var reader = new ReportReader(source, definition.Name, from, to);
            definition.Populate(reader);
            return reader.result;
        }

        internal void Add(params string[] cells) => result.Add(cells);
        internal IEnumerable<DataRow> Rows(string table) => source.Rows(table);
        private bool Within(object value) => value is DateTime date && date.Date >= from.Date && date.Date <= to.Date;
        private DataRow Person(DataRow row) => source.Find("people", (int)row["member_id"]);
        internal static string Cash(decimal value) => "₱" + value.ToString("N2");
        private static string Difference(decimal value)=>(value>0?"+":value<0?"−":"")+Cash(Math.Abs(value));
        private static string Stamp(object date)=>((DateTime)date).ToString("dd MMM yyyy");
        private static string Identity(DataRow person)=>person["full_name"]+" · "+person["card_number"];

        internal void Loans()
        {
            foreach(var loan in Rows("loans").Reverse())
            {
                var name=(string)Person(loan)["full_name"];
                var title=(string)loan["title"];
                var due=(DateTime)loan["due_on"];
                if(report=="Borrowed books" && Within(loan["checked_out_at"]))
                    result.Add(title,(string)loan["card_number"],name,Stamp(loan["checked_out_at"]),Stamp(due));
                if(report=="Returned books" && Within(loan["returned_at"]))
                    result.Add(title,name,Stamp(due),Stamp(loan["returned_at"]),
                        ((DateTime)loan["returned_at"]).Date>due.Date?"Late":"On time");
                if(report=="Overdue books" && Within(due) && loan.IsNull("returned_at") && due<Today)
                {
                    int days=(Today-due.Date).Days;
                    decimal fine=Math.Min((decimal)loan["fine_cap_at_issue"],days*(decimal)loan["daily_rate_at_issue"]);
                    result.Add(title,name,Stamp(due),days.ToString(),Cash(fine));
                }
            }
        }

        internal void Renewals()
        {
            foreach(var change in Rows("renewalEvents").Where(r=>Within(r["renewed_at"])).Reverse())
            {
                var loan=source.Find("loans",(int)change["loan_id"]);
                result.Add((string)loan["title"],(string)Person(loan)["full_name"],Stamp(change["old_due"]),
                    Stamp(change["new_due"]),change["number"].ToString());
            }
        }

        internal void Reservations()
        {
            var positions=new Dictionary<int,int>();
            foreach(var hold in Rows("holds"))
            {
                int id=(int)hold["title_id"];
                positions.TryGetValue(id,out int position);
                bool active=hold.IsNull("closed");
                if(active)positions[id]=++position;
                if(!Within(hold["placed_at"]))continue;
                string state=!active?(string)hold["closed"]:!hold.IsNull("copy_id")?"Ready for pickup":"Waiting";
                result.Add(source.Title(id).Title,(string)Person(hold)["full_name"],Stamp(hold["placed_at"]),
                    active?position.ToString():"—",state);
            }
        }

        internal void Members()
        {
            foreach(var person in Rows("people"))
            {
                string card=(string)person["card_number"], name=(string)person["full_name"], type=(string)person["type_name"];
                var expires=(DateTime)person["expires_on"];
                if(report=="Expired memberships")
                {
                    if(expires<Today && Within(expires))result.Add(card,name,type,Stamp(expires),"Expired");
                    continue;
                }
                if(!Within(person["registered_on"]))continue;
                if(report=="Registered members")result.Add(card,name,type,Stamp(person["registered_on"]));
                if(report=="Active members" && expires>=Today && (DateTime)person["registered_on"]<=Today && (string)person["status"]=="Active")
                    result.Add(card,name,type,Stamp(expires),"Active");
                if(report=="Member status")
                {
                    var open=Rows("loans").Where(r=>Equals(r["member_id"],person[0]) && r.IsNull("returned_at")).ToArray();
                    result.Add(card,name,type,open.Length+"/"+source.LoanLimit(type),
                        open.Count(r=>(DateTime)r["due_on"]<Today).ToString(),Cash(source.Balance((int)person[0])));
                }
            }
        }

        internal void Collection()
        {
            foreach(var book in source.ActiveCatalog())
            {
                var copies=book.Copies.Where(c=>c.Status!="Withdrawn").ToList();
                if(report=="All books")
                {
                    if(Within(source.Find("catalogDates",book.Id)["created"]))
                        result.Add(book.Title,book.Author,book.Category,copies.Count.ToString());
                    continue;
                }
                foreach(var c in copies)
                {
                    string a=c.Accession;
                    if(report=="Available copies" && c.Status=="Available" && Within(source.Find("stock",c.CopyId)["acquired"]))
                        result.Add(a,book.Title,c.Shelf,"Available");
                    if(report=="Borrowed copies" && c.Status=="Borrowed")
                    {
                        var loan=source.CurrentLoan(c.CopyId);
                        if(Within(loan["checked_out_at"]))result.Add(a,book.Title,(string)Person(loan)["full_name"],Stamp(loan["due_on"]));
                    }
                    if(!Within(c.Verified))continue;
                    string date=Stamp(c.Verified);
                    if(report=="Damaged books" && c.Status=="Damaged")result.Add(a,book.Title,"Damaged",date);
                    if(report=="Lost books" && (c.Status=="Lost" || c.Status=="Missing"))
                    {
                        var last=Rows("loans").LastOrDefault(l=>Equals(l["copy_id"],c.CopyId));
                        result.Add(a,book.Title,last==null?"—":(string)Person(last)["full_name"],date);
                    }
                    if(report=="Stock verification")
                    {
                        var status=source.Title(book.Id).Copies.First(x=>x.CopyId==c.CopyId).Status;
                        result.Add(a,book.Title,c.Shelf,status=="Available"?"Good":status,date);
                    }
                }
            }
        }

        // Group activity by day, week or month.
        internal void Activity()
        {
            var counts=new SortedDictionary<DateTime,int[]>();
            void Count(string table,string column,int index)
            {
                foreach(var entry in Rows(table))
                {
                    if(!(entry[column] is DateTime date) || !Within(date))continue;
                    var key=date.Date;
                    if(report=="Weekly activity")key=from.AddDays((date.Date-from).Days/7*7);
                    if(report=="Monthly activity")key=new DateTime(date.Year,date.Month,1);
                    if(!counts.ContainsKey(key))counts[key]=new int[4];
                    counts[key][index]++;
                }
            }
            Count("loans","checked_out_at",0);
            Count("loans","returned_at",1);
            Count("renewalEvents","renewed_at",2);
            Count("holds","placed_at",3);
            foreach(var pair in counts)
            {
                var start=pair.Key;
                string period=report=="Monthly activity"?start.ToString("MMMM yyyy"):Stamp(start);
                if(report=="Weekly activity")period=start.ToString("dd MMM")+" – "+Stamp(start.AddDays(Math.Min(6,(to-start).Days)));
                result.Add(new[]{period}.Concat(pair.Value.Select(n=>n.ToString())).ToArray());
            }
        }

        // Build payment, adjustment and outstanding balance reports.
        internal void Fines()
        {
            decimal total=0;
            if(report=="Collected payments")
            {
                foreach(var p in Rows("payments").Where(r=>Within(r["paid_at"])).Reverse())
                {
                    var person=Person(p);
                    string id=(string)p["receipt"], date=Stamp(p["paid_at"]), paid=Cash((decimal)p["amount"]);
                    total+=(decimal)p["amount"];
                    result.Add(id,(string)person["full_name"],paid,(string)p["method"],(string)p["processor"],date);
                    result.Detail("Payment receipt",Identity(person),"Receipt",id,"Payment date",date,"Amount paid",paid,
                        "Payment method",(string)p["method"],"Processed by",(string)p["processor"],"Remaining balance",Cash((decimal)p["remaining"]));
                }
                if(result.Lines.Count>0)result.Total("Total","",Cash(total),"","","");
                return;
            }
            if(report=="Fine adjustments")
            {
                foreach(var a in Rows("adjustments").Where(r=>Within(r["adjusted_at"])).Reverse())
                {
                    var person=Person(a);
                    decimal before=(decimal)a["original"], delta=(decimal)a["difference"];
                    string reason=(string)a["reason"], approver=(string)a["approver"];
                    result.Add((string)person["full_name"],Cash(before),Cash(before+delta),Difference(delta),reason,approver);
                    result.Detail("Fine adjustment",Identity(person),"Original fine",Cash(before),"Adjusted total",Cash(before+delta),
                        "Difference",Difference(delta),"Reason",reason,"Approved by",approver,"Status",before+delta==0?"Waived":"Adjusted");
                }
                return;
            }
            var end=to>Today?Today:to;
            foreach(var person in Rows("people"))
            {
                bool Included(DataRow r,string date)=>Equals(r["member_id"],person[0]) && ((DateTime)r[date]).Date<=end;
                decimal original=Rows("charges").Where(r=>Included(r,"assessed_at")).Sum(r=>(decimal)r["original"]);
                decimal adjustment=Rows("adjustments").Where(r=>Included(r,"adjusted_at")).Sum(r=>(decimal)r["difference"]);
                decimal paid=Rows("payments").Where(r=>Included(r,"paid_at")).Sum(r=>(decimal)r["amount"]);
                decimal balance=original+adjustment-paid;
                if(balance<=0)continue;
                total+=balance;
                result.Add((string)person["full_name"],Cash(original),Difference(adjustment),Cash(paid),Cash(balance));
                result.Detail("Outstanding fine",Identity(person),"As of",Stamp(end),"Original fine",Cash(original),
                    "Adjustment",Difference(adjustment),"Paid",Cash(paid),"Remaining balance",Cash(balance),"Status",paid>0?"Partly paid":"Unpaid");
            }
            if(result.Lines.Count>0)result.Total("Total","","","",Cash(total));
        }
    }
}
