using System;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        // Database keys can be sparse, particularly after imports or rolled-back inserts.
        private int NextId(string table) => checked(Rows(table).Select(r=>(int)r[0]).DefaultIfEmpty().Max()+1);

        private void LoadCatalog(Repository db)
        {
            foreach(DataRow r in db.Query(@"SELECT t.*,c.name category,p.name publisher,
                (SELECT GROUP_CONCAT(a.display_name ORDER BY tc.credit_order SEPARATOR '; ')
                 FROM TitleCredit tc JOIN Contributor a USING(contributor_id)
                 WHERE tc.title_id=t.title_id AND tc.credit_role='Author') author
                FROM Title t JOIN Category c USING(category_id)
                LEFT JOIN Publisher p USING(publisher_id) ORDER BY title_id").Rows)
            {
                var book=new CatalogTitle {
                    Id=(int)r["title_id"],Title=(string)r["title"],Author=r["author"].ToString(),
                    Category=(string)r["category"],ResourceType=(string)r["resource_type"],
                    ISBN=r["isbn"].ToString(),CallNumber=r["call_number"].ToString(),
                    Publisher=r["publisher"].ToString(),PublicationYear=r["published_year"].ToString(),
                    Subtitle=r["subtitle"].ToString(),Edition=r["edition"].ToString(),
                    Language=r["language"].ToString(),Pages=r["page_count"].ToString(),
                    PhysicalDescription=r["description"].ToString(),CoverImage=r["cover_uri"].ToString(),
                    EbookDownloadURL=r["download_uri"].ToString(),Archived=!r.IsNull("archived_at"),
                    Circulation=Convert.ToBoolean(r["reference_only"])?"Reference":"Circulating"
                };
                titles.Add(book);
                data.Tables["catalogDates"].Rows.Add(book.Id,r["added_at"]);
            }
            var byId=titles.ToDictionary(t=>t.Id);
            foreach(DataRow r in db.Query(@"SELECT b.*,
                (SELECT MAX(verified_at) FROM StockCheck s WHERE s.copy_id=b.copy_id) verified
                FROM BookCopy b ORDER BY copy_id").Rows)
            {
                int id=(int)r["copy_id"];
                byId[(int)r["title_id"]].Copies.Add(new CatalogCopy {
                    CopyId=id,Accession=(string)r["accession_number"],Shelf=(string)r["shelf"],
                    Status=!r.IsNull("withdrawn_at")?"Withdrawn":(string)r["condition"]=="Pending"?"Pending verification":(string)r["condition"]
                });
                data.Tables["stock"].Rows.Add(id,r["acquired_on"],r["verified"],r["withdrawal_reason"]);
            }
        }

        private void LoadActivity(Repository db)
        {
            foreach(DataRow r in db.Query("SELECT * FROM LoanDetails ORDER BY loan_id").Rows)
                data.Tables["loans"].Rows.Add(r["loan_id"],r["member_id"],r["copy_id"],r["title_id"],
                    r["card_number"],r["title"],r["accession_number"],r["checked_out_at"],r["due_on"],
                    r["returned_at"],Convert.ToInt32(r["renewals"]),r["daily_rate_at_issue"],r["fine_cap_at_issue"]);

            foreach(DataRow r in db.Query(@"SELECT loan_id,approved_at,new_due_on,
                COALESCE(LAG(new_due_on) OVER w,initial_due_on) prior_due,ROW_NUMBER() OVER w seq
                FROM Renewal JOIN Loan USING(loan_id)
                WINDOW w AS (PARTITION BY loan_id ORDER BY approved_at,renewal_id)
                ORDER BY approved_at,renewal_id").Rows)
                data.Tables["renewalEvents"].Rows.Add(r["loan_id"],r["approved_at"],r["prior_due"],
                    r["new_due_on"],Convert.ToInt32(r["seq"]));

            foreach(DataRow r in db.Query(@"SELECT r.*,t.title FROM Reservation r JOIN Title t USING(title_id)
                ORDER BY placed_at,reservation_id").Rows)
                data.Tables["holds"].Rows.Add(r["reservation_id"],r["member_id"],r["title_id"],r["title"],
                    r["placed_at"],r["status"],r["assigned_copy_id"],r["pickup_deadline"],
                    r.IsNull("closed_at")?DBNull.Value:r["status"],r["ready_at"]);

            foreach(DataRow r in db.Query("SELECT account_id,notification_key FROM NotificationRead").Rows)
                data.Tables["noticeReads"].Rows.Add(r.ItemArray);
        }

        private void LoadLedger(Repository db)
        {
            foreach(DataRow r in db.Query(@"SELECT b.*,l.title,l.due_on,l.daily_rate_at_issue,
                DATEDIFF(COALESCE(l.returned_at,b.assessed_at),l.due_on) late_days,
                (SELECT SUM(amount) FROM PaymentAllocation WHERE charge_id=b.charge_id) paid
                FROM Balances b LEFT JOIN LoanDetails l USING(loan_id)
                ORDER BY b.assessed_at,b.charge_id").Rows)
            {
                string label=(string)r["charge_type"];
                var charge=data.Tables["charges"].Rows.Add(r["charge_id"],r["member_id"],r["accession_number"],
                    r["assessed_at"],r["balance"],r["amount"],r.IsNull("title")?label:r["title"]+" · "+label);
                charge["paid_amount"]=r["paid"];
                if(label=="Overdue" && !r.IsNull("late_days"))
                {
                    charge["days_overdue"]=Math.Max(0,Convert.ToInt32(r["late_days"]));
                    charge["due_on"]=r["due_on"];
                    charge["daily_rate"]=r["daily_rate_at_issue"];
                }
            }

            foreach(DataRow r in db.Query(@"SELECT a.*,c.member_id,u.display_name,c.amount+
                SUM(a.amount_delta) OVER (PARTITION BY a.charge_id ORDER BY approved_at,adjustment_id)
                -a.amount_delta prior_amount
                FROM Adjustment a JOIN Charge c USING(charge_id) JOIN UserAccount u ON u.account_id=a.approved_by
                ORDER BY approved_at,adjustment_id").Rows)
            {
                Find("charges",(int)r["charge_id"])["reason"]=r["reason"];
                data.Tables["adjustments"].Rows.Add(r["member_id"],r["approved_at"],r["prior_amount"],
                    r["amount_delta"],r["reason"],r["display_name"]);
            }

            // A single receipt can settle several charges. Compute its balance at the payment date.
            foreach(DataRow r in db.Query(@"SELECT p.*,u.display_name,
                COALESCE((SELECT SUM(c.amount) FROM Charge c WHERE c.member_id=p.member_id
                    AND c.assessed_at<=p.received_at),0)
                +COALESCE((SELECT SUM(a.amount_delta) FROM Adjustment a JOIN Charge c USING(charge_id)
                    WHERE c.member_id=p.member_id AND a.approved_at<=p.received_at),0)
                -SUM(p.amount) OVER (PARTITION BY p.member_id ORDER BY p.received_at,p.payment_id) remaining
                FROM Payment p JOIN UserAccount u ON u.account_id=p.received_by
                ORDER BY p.received_at,p.payment_id").Rows)
                data.Tables["payments"].Rows.Add(r["member_id"],r["receipt_number"],r["received_at"],
                    r["amount"],r["method"],r["display_name"],r["remaining"],r["cash_received"]);
        }
    }
}
