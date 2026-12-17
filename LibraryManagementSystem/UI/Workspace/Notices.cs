using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Dialogs;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI
{
    internal static class Notices
    {
        internal static void Attach(Control bell)
        {
            if(bell==null)return;
            bell.Cursor=Cursors.Hand;
            bell.AccessibleName="Notifications";
#if UI_PREVIEW
            NotificationMenu.Attach(bell);
#else
            bell.Click+=(sender,args)=>{
                if(App.Auth.Current==null)return;
                var items=Read();
                using(var popup=new Popup("Notifications",530,400))
                {
                    if(items.Count==0)popup.Body.Heading("No pending notices");
                    foreach(string item in items)popup.Body.Add(Caption(item),54);
                    popup.ShowOver(bell);
                }
            };
#endif
        }

        private static List<string> Read()
        {
            var items=new List<string>();
            if(App.Auth.Current.MemberId>0)
            {
                foreach(DataRow row in App.Member.MyLoans().Rows)
                {
                    if(!row.IsNull("returned_at"))continue;
                    var due=(DateTime)row["due_on"];
                    if(due<=DateTime.Today.AddDays(2))
                        items.Add(row["title"]+"   ·   "+(due<DateTime.Today?"Overdue":"Due")+" "+due.ToString("dd MMM yyyy"));
                }
                var total=App.Fine.Charges().Sum(c=>c.Balance);
                if(total>0)items.Add("Outstanding fines   ·   "+Money(total));
                foreach(DataRow row in App.Circulation.Reservations().Rows)
                    items.Add(row["title"]+"   ·   Reservation: "+row["status"]);
            }
            else
            {
                var loans=App.Circulation.OpenLoans("","");
                int late=loans.Count(l=>l.Due<l.Today);
                int today=loans.Count(l=>l.Due==l.Today);
                if(late>0)items.Add("Overdue loans   ·   "+late);
                if(today>0)items.Add("Due today   ·   "+today);
                if(App.Auth.Current.Role=="Librarian")
                {
                    int pending=Convert.ToInt32(App.Report.Totals()[6]);
                    if(pending>0)items.Add("Pending reservations   ·   "+pending);
                }
            }
            return items;
        }
    }
}
