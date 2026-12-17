using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Models
{
    internal enum NoticeTarget { Members, Inventory, Reservations, Loans, Fines }

    internal sealed class Notice
    {
        internal string Key,Title,Message;
        internal DateTime When;
        internal NoticeTarget Target;
        internal bool Unread;
    }
}

namespace LibraryManagementSystem.Services
{
    internal sealed partial class CirculationService
    {
        internal List<Notice> Notifications()=>Run((db,user)=>db.Notifications(user),Access.Everyone);

        internal void MarkRead(IEnumerable<Notice> items)=>Run((db,user)=>{
            db.MarkRead(user.Id,items.Where(n=>n.Unread).Select(n=>n.Key));
            return true;
        },Access.Everyone);
    }
}

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private HashSet<string> ReadKeys(int account)=>new HashSet<string>(
            Rows("noticeReads").Where(r=>Equals(r[0],account)).Select(r=>(string)r[1]));

        internal void MarkRead(int account,IEnumerable<string> keys)
        {
            var read=ReadKeys(account);
            foreach(string key in keys)
                if(read.Add(key)){
                    if(connection!=null)Execute("INSERT INTO NotificationRead(account_id,notification_key) VALUES(@p0,@p1)",account,key);
                    data.Tables["noticeReads"].Rows.Add(account,key);
                }
        }

        internal List<Notice> Notifications(User user)
        {
            var result=new List<Notice>();
            var read=ReadKeys(user.Id);
            int member=user.MemberId;
            bool employee=member==0;
            bool Mine(DataRow row)=>Equals(row["member_id"],member);
            void Add(string title,object id,DateTime date,string message,NoticeTarget target)
            {
                string key=title+"/"+id+"/"+date.Ticks;
                result.Add(new Notice{Key=key,Title=title,When=date,Message=message,Target=target,Unread=!read.Contains(key)});
            }
            foreach(var hold in Rows("holds").Where(h=>employee || Mine(h)))
            {
                var book=hold["title"].ToString();
                var name=Person(hold)["full_name"];
                var placed=(DateTime)hold["placed_at"];
                if(Equals(hold["closed"],"Expired"))
                    Add("Reservation expired",hold[0],(DateTime)hold["deadline"],
                        "The pickup period for "+book+" has ended.",NoticeTarget.Reservations);
                if(!hold.IsNull("closed"))continue;
                if(!hold.IsNull("ready_at"))
                    Add("Ready for pickup",hold[0],(DateTime)hold["ready_at"],
                        (employee?name.ToString():"You")+" can collect "+book+" by "+
                        ((DateTime)hold["deadline"]).ToString("dd MMM, h:mm tt")+".",NoticeTarget.Reservations);
                Add(employee?"New reservation":"Reservation confirmed",hold[0],placed,
                    employee?name+" joined the queue for "+book+".":"Your reservation for "+book+" is confirmed.",
                    NoticeTarget.Reservations);
            }

            var open=Rows("loans").Where(l=>l.IsNull("returned_at"));
            if(employee)
            {
                foreach(var group in open.Where(l=>(DateTime)l["due_on"]<Today).GroupBy(l=>l["member_id"]))
                {
                    int count=group.Count();
                    Add("Overdue books",string.Join("-",group.Select(l=>l[0])),group.Max(l=>(DateTime)l["due_on"]).Date.AddDays(1),
                        Person(group.First())["full_name"]+" has "+count+(count==1?" overdue book.":" overdue books."),NoticeTarget.Members);
                }
                foreach(var loan in open.Where(l=>Equals(l["due_on"],Today)))
                    Add("Due today",loan[0],Today,loan["title"]+" is due today.",NoticeTarget.Members);
                foreach(var title in titles.Where(t=>!t.Archived))
                {
                    var pending=title.Copies.Where(c=>c.Status=="Pending verification").ToArray();
                    if(pending.Length>0)
                        Add("Pending shelving",string.Join("-",pending.Select(c=>c.CopyId)),
                            pending.Max(c=>(DateTime)Find("stock",c.CopyId)["acquired"]),
                            pending.Length+(pending.Length==1?" copy of ":" copies of ")+title.Title+
                            (pending.Length==1?" needs a shelf.":" need a shelf."),NoticeTarget.Inventory);
                    foreach(var copy in title.Copies.Where(c=>c.Status=="Damaged" || c.Status=="Missing"))
                    {
                        var stock=Find("stock",copy.CopyId);
                        Add(copy.Status+" copy",copy.CopyId,stock["verified"] as DateTime? ?? (DateTime)stock["acquired"],
                            title.Title+" · "+copy.Accession+" was marked "+copy.Status.ToLowerInvariant()+".",NoticeTarget.Inventory);
                    }
                }
            }
            else
            {
                foreach(var loan in open.Where(Mine))
                {
                    var due=((DateTime)loan["due_on"]).Date;
                    string book=(string)loan["title"];
                    Add("Checkout confirmed",loan[0],(DateTime)loan["checked_out_at"],"You borrowed "+book+".",NoticeTarget.Loans);
                    if(due<Today)Add("Overdue book",loan[0],due.AddDays(1),book+" was due on "+due.ToString("dd MMM")+".",NoticeTarget.Loans);
                    else if(due<=Today.AddDays(2))
                        Add(due==Today?"Due today":due==Today.AddDays(1)?"Due tomorrow":"Due soon",loan[0],
                            Today,book+" is due on "+due.ToString("dd MMM")+".",NoticeTarget.Loans);
                }
                foreach(var renewal in Rows("renewalEvents"))
                {
                    var loan=Find("loans",(int)renewal[0]);
                    if(Mine(loan) && loan.IsNull("returned_at"))
                        Add("Renewal confirmed",loan[0],(DateTime)renewal["renewed_at"],
                            loan["title"]+" was renewed until "+((DateTime)renewal["new_due"]).ToString("dd MMM")+".",NoticeTarget.Loans);
                }
                foreach(var fine in Rows("charges").Where(Mine))
                    Add("Fine issued",fine[0],(DateTime)fine["assessed_at"],
                        "A "+Cash((decimal)fine["original"])+" fine was added to your account.",NoticeTarget.Fines);
                foreach(var payment in Rows("payments").Where(Mine))
                    Add("Payment recorded",payment["receipt"],(DateTime)payment["paid_at"],
                        "Your "+Cash((decimal)payment["amount"])+" payment was recorded.",NoticeTarget.Fines);
            }
            return result.OrderByDescending(n=>n.When).ToList();
        }
    }
}