using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class MyAccount
    {
        private FlowLayoutPanel memberTabs;
        private Panel memberDivider;
        private Sheet memberCard, paymentCard;
        private MemberActivity activity;
        private string queryText="",categoryText="All categories";
        private static readonly Color Muted=Color.FromArgb(121,92,96);
        private static readonly Color Success=Color.FromArgb(230,241,234);
        private static readonly string[] Sections={"Current loans","Borrowing history","Reservations","Fines"};
        private static readonly string[] CardNames={"currentLoans","history","reservations","fines","catalogSearch"};

        internal void OpenNotice(NoticeTarget target)=>
            ShowMemberTab(target==NoticeTarget.Reservations?2:target==NoticeTarget.Fines?3:0);

        private void InitializeMemberDesk()
        {
            foreach(Control old in new Control[]{currentLoans,history,fines,reservations,catalogSearch,
                titleDetails,reserveTitle,reservationConfirmed})old.Dispose();
            AutoScroll=true;
            heading.Font=Face(37,true);
            bell.Name="bell";
            bell.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            Notices.Attach(bell);
            memberTabs=Buttons();
            for(int i=0;i<Sections.Length;i++)
            {
                int index=i;
                var tab=Btn(Sections[i],()=>ShowMemberTab(index));
                tab.ForeColor=Cream;
                tab.MinimumSize=new Size(64,40);
                tab.Padding=new Padding(7,0,7,0);
                tab.FlatAppearance.MouseOverBackColor=tab.FlatAppearance.MouseDownBackColor=Wine;
                memberTabs.Controls.Add(tab);
            }
            memberDivider=new Panel{BackColor=Cream};
            Controls.AddRange(new Control[]{memberTabs,memberDivider});
            SizeChanged+=(s,e)=>ArrangeMember();
        }

        private void ArrangeMember()
        {
            if(memberCard==null)return;
            bool catalog=memberCard.Name=="catalogSearch";
            int pad=ClientSize.Width<850?18:38;
            int width=Math.Max(Math.Max(620,memberTabs.PreferredSize.Width+16),ClientSize.Width-2*pad);
            int x=AutoScrollPosition.X+pad,y=AutoScrollPosition.Y;
            bool tall=ClientSize.Height>=795;
            heading.Location=new Point(x-2,y+(tall?45:28));
            bell.Location=new Point(x+width-60,heading.Top+6);
            int top=y+(tall?124:96);
            int tabsWidth=memberTabs.PreferredSize.Width;
            memberTabs.Location=new Point(x+width-tabsWidth-10,top);
            memberDivider.SetBounds(x+width-tabsWidth-16,top+memberTabs.PreferredSize.Height+9,tabsWidth+16,2);
            if(!catalog)top=memberDivider.Bottom+12;
            int height=ClientSize.Height-(top-y)-(tall?50:24);
            if(paymentCard==null)
            {
                memberCard.SetBounds(x,top,width,Math.Max(340,height));
                return;
            }
            const int gap=20;
            if(width>=840)
            {
                int left=(width-gap)/2;
                var padding=width<1100?new Padding(14,20,14,12):new Padding(24,24,24,16);
                memberCard.Padding=paymentCard.Padding=padding;
                memberCard.SetBounds(x,top,left,Math.Max(340,height));
                paymentCard.SetBounds(x+left+gap,top,width-left-gap,memberCard.Height);
            }
            else
            {
                memberCard.Padding=paymentCard.Padding=new Padding(18,10,18,2);
                int first=Math.Max(242,(height-gap)/2);
                memberCard.SetBounds(x,top,width,first);
                paymentCard.SetBounds(x,top+first+gap,width,Math.Max(first,height-gap-first));
            }
        }

        private void ShowMemberTab(int index)
        {
            activity=App.Circulation.MyActivity();
            bool catalog=index==4;
            SuspendLayout();
            try
            {
                AutoScrollPosition=Point.Empty;
                paymentCard?.Dispose();
                paymentCard=null;
                memberCard?.Dispose();
                memberCard=new Sheet{Name=CardNames[index],Padding=new Padding(26,24,26,16)};
                Controls.Add(memberCard);
                RoundedCorners.Apply(memberCard,13);
                if(index==3)
                {
                    paymentCard=new Sheet{Name="memberPayments"};
                    Controls.Add(paymentCard);
                    RoundedCorners.Apply(paymentCard,13);
                }
                memberTabs.Visible=memberDivider.Visible=!catalog;
                for(int i=0;i<Sections.Length;i++)
                    memberTabs.Controls[i].BackColor=index==i?Wine:Color.Transparent;
                heading.Text=catalog?"Catalog":"My account";
                ArrangeMember();
                if(!catalog)
                {
                    var who=Caption(activity.Profile["full_name"]+"  ·  "+activity.Profile["card_number"],14);
                    who.TextAlign=ContentAlignment.MiddleRight;
                    who.ForeColor=Muted;
                    var titleLine=memberCard.Add(Line(Caption(index==3?"Fine history":Sections[index],19,true),who),36);
                    if(index==3)
                        titleLine.ColumnStyles[0]=new ColumnStyle(SizeType.Absolute,145);
                }
                switch(index)
                {
                    case 0:case 1:DisplayLoans(index==1);break;
                    case 2:DisplayHolds();break;
                    case 3:DisplayPayments();break;
                    case 4:DisplayCatalog();break;
                }
            }
            finally { ResumeLayout(true); }
            CatalogSelectionChanged?.Invoke(catalog);
        }

        private static DataGridView MemberGrid(string name,params string[] columns)
        {
            var g=Catalog.CatalogGrid(columns);
            g.Name=name;
            g.DefaultCellStyle.Font=Face(14);
            g.RowTemplate.MinimumHeight=56;
            g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            foreach(DataGridViewColumn c in g.Columns){
                c.SortMode=DataGridViewColumnSortMode.NotSortable;
                c.FillWeight=c.Index==0?160:100;
            }
            g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            g.Columns[0].DefaultCellStyle.Font=Face(14,true);
            return g;
        }

        private static void LinkRows(DataGridView grid,Action<DataGridViewRow> open)
        {
            ChevronColumn(grid);
            void SelectRow(int index){
                if(index>=0 && grid.Rows[index].Tag!=null)open(grid.Rows[index]);
            }
            grid.CellClick+=(s,e)=>SelectRow(e.RowIndex);
            grid.KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;SelectRow(grid.CurrentCell?.RowIndex??-1);}
            };
        }

        private static string Day(object value)=>((DateTime)value).ToString("dd MMM yyyy");

        private void DisplayLoans(bool past)
        {
            if(!past)
            {
                int max=(int)activity.Profile["max_loans"],count=(int)activity.Profile["borrowed"];
                int left=Math.Max(0,max-count);
                var info=memberCard.Add(Caption(count+" of "+max+" books on loan   ·   "+left+
                    (left==1?" more book allowed":" more books allowed"),14,true),42);
                info.Padding=new Padding(12,0,0,0);
                info.BackColor=Success;
                info.ForeColor=Green;
                RoundedCorners.Apply(info,7);
            }
            var grid=memberCard.Add(past?MemberGrid("loanHistory","Title","Borrowed","Returned","Status"):
                MemberGrid("activeLoans","Title","Accession","Due date","Status"));
            foreach(DataRow r in activity.Loans.Rows)
            {
                if(past && !r.IsNull("returned_at"))grid.Rows.Add(r["title"],Day(r["checked_out_at"]),Day(r["returned_at"]),"Returned");
                if(!past && r.IsNull("returned_at"))grid.Rows.Add(r["title"],r["accession_number"],Day(r["due_on"]),
                    (DateTime)r["due_on"]<DateTime.Today?"Overdue":"On loan");
            }
            grid.ClearSelection();
        }

        private int PickupHours=>(int)activity.Profile["pickup_days"]*24;

        private void DisplayHolds()
        {
            var grid=memberCard.Add(MemberGrid("memberHolds","Title","Placed","Status","Pickup by"));
            LinkRows(grid,row=>CancelHold((DataRow)row.Tag));
            foreach(var r in activity.Reservations.AsEnumerable().OrderByDescending(r=>r["placed_at"]))
            {
                var row=grid.Rows[grid.Rows.Add(r["title"],Day(r["placed_at"]),r["status"],
                    r.IsNull("pickup_by")?"—":((DateTime)r["pickup_by"]).ToString("dd MMM yyyy, h:mm tt"))];
                if((bool)r["active"])row.Tag=r;
                else row.Cells[4]=new DataGridViewTextBoxCell{Value=""};
            }
            grid.ClearSelection();
            memberCard.Add(Caption("Pickup period",16,true),25);
            memberCard.Add(Caption("Collect a held copy within "+PickupHours+" hours. Unclaimed copies go to the next person in line.",14),42).ForeColor=Muted;
        }

        private void CancelHold(DataRow r)
        {
            using(var d=new Popup("Cancel reservation?",548,248))
            {
                d.Body.Add(Caption(r["title"]+" · "+r["author"],15),42).ForeColor=Muted;
                d.Body.Add(new Panel{BackColor=Sand},1);
                d.Body.Add(Caption("You will lose your place in the waiting list.",15),36);
                if(!ConfirmMember(d,"Keep reservation","Cancel reservation"))return;
            }
            try { App.Circulation.CancelReservation((int)r[0]); }
            catch(LibraryException ex){MessageBox.Show(this,ex.Message,"Reservations");}
            ShowMemberTab(2);
        }

        private bool ConfirmMember(Popup dialog,string cancel,string confirm)
        {
            var bar=Buttons(Btn(confirm,()=>dialog.DialogResult=DialogResult.OK,true),Btn(cancel,dialog.Close));
            bar.AutoSize=false;
            bar.FlowDirection=FlowDirection.RightToLeft;
            dialog.Body.Add(bar,42);
            return DialogBackdrop.Show(this,dialog.ShowDialog)==DialogResult.OK;
        }

        private static void HistorySummary(Sheet card,string title,decimal total,bool clear)
        {
            var value=Caption(Money(total),21,true);
            value.TextAlign=ContentAlignment.MiddleRight;
            var label=Caption(title,15,true);
            var banner=card.Add(Line(label,value),64);
            banner.Padding=new Padding(12,6,12,6);
            banner.BackColor=clear?Success:Sand;
            label.ForeColor=value.ForeColor=clear?Green:Wine;
            RoundedCorners.Apply(banner,9);
        }

        private static void HistoryColumns(DataGridView grid,params int[] widths)
        {
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight=52;
            grid.DefaultCellStyle.Padding=new Padding(2,9,2,9);
            grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(2,9,2,9);
            for(int i=0;i<widths.Length;i++)
            {
                grid.Columns[i].MinimumWidth=widths[i];
                grid.Columns[i].FillWeight=widths[i];
            }
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DisplayPayments()
        {
            decimal total=activity.Fines.AsEnumerable().Sum(r=>(decimal)r["balance"]);
            HistorySummary(memberCard,"Outstanding balance",total,total==0);
            var charges=memberCard.Add(MemberGrid("fineHistory","Book title","Status","Adjusted fine","Balance"));
            HistoryColumns(charges,112,65,88,78);
            foreach(DataRow r in activity.Fines.Rows)
                charges.Rows.Add(r["title"],r["status"],Money((decimal)r["adjusted"]),Money((decimal)r["balance"]));
            charges.ClearSelection();
            ShowEmptyHistory(charges,"No fines recorded.");
            paymentCard.Add(Caption("Payment history",19,true),36);
            HistorySummary(paymentCard,"Total paid",activity.Payments.AsEnumerable().Sum(r=>(decimal)r["amount"]),false);
            var payments=paymentCard.Add(MemberGrid("paymentHistory","Receipt","Payment date","Method","Amount paid"));
            HistoryColumns(payments,125,78,62,72);
            payments.Columns[0].DefaultCellStyle.Font=Face(12,true);
            LinkRows(payments,row=>ShowReceipt((DataRow)row.Tag));
            foreach(DataRow r in activity.Payments.Rows)
                payments.Rows[payments.Rows.Add(r["receipt"],Day(r["paid_at"]),r["method"],Money((decimal)r["amount"]))].Tag=r;
            payments.ClearSelection();
            ShowEmptyHistory(payments,"No payments recorded.");
        }

        private static void ShowEmptyHistory(DataGridView grid,string message)
        {
            if(grid.Rows.Count!=0)return;
            grid.Paint+=(s,e)=>{
                var area=grid.ClientRectangle;
                area.Y+=grid.ColumnHeadersHeight;
                area.Height-=grid.ColumnHeadersHeight;
                TextRenderer.DrawText(e.Graphics,message,grid.DefaultCellStyle.Font,area,Muted,
                    TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
            };
        }

        private void ShowReceipt(DataRow payment)
        {
            using(var d=new Popup("Payment receipt",548,476))
            {
                d.Body.Add(Caption(activity.Profile["full_name"]+" · "+activity.Profile["card_number"],15),35).ForeColor=Muted;
                d.Body.Add(new Panel{BackColor=Sand},1);
                void Pair(string key,string text){
                    var value=Caption(text,15,true);
                    value.TextAlign=ContentAlignment.MiddleRight;
                    d.Body.Add(Line(Caption(key,15),value),34);
                }
                Pair("Receipt",payment["receipt"].ToString());
                Pair("Payment date",Day(payment["paid_at"]));
                Pair("Amount paid",Money((decimal)payment["amount"]));
                if(payment["cash_received"] is decimal cash){
                    Pair("Cash received",Money(cash));
                    Pair("Change",Money(cash-(decimal)payment["amount"]));
                }
                Pair("Payment method",payment["method"].ToString());
                Pair("Processed by",payment["processor"].ToString());
                Pair("Remaining balance",Money((decimal)payment["remaining"]));
                d.ShowOver(this);
            }
        }

        private void DisplayCatalog()
        {
            var books=App.Catalog.Catalog().Where(t=>!t.Archived).ToList();
            var query=new Circulation.CheckoutInput{Name="memberSearch",Hint="Search by title, author or ISBN",Text=queryText};
            var choices=new[]{"All categories"}.Concat(books.Select(t=>t.Category).Where(t=>!string.IsNullOrWhiteSpace(t)).Distinct().OrderBy(t=>t)).ToArray();
            if(!choices.Contains(categoryText))categoryText=choices[0];
            var filter=Options(choices,categoryText);
            var find=Field("Find a title",query,6);
            var category=Field("Category",filter,6);
            find.Margin=new Padding(0,0,20,0);
            category.Margin=Padding.Empty;
            query.Parent.Height=filter.Parent.Height=44;
            var fields=memberCard.Add(Line(find,category),88);
            fields.ColumnStyles[0].Width=71;
            fields.ColumnStyles[1].Width=29;
            var grid=memberCard.Add(MemberGrid("memberTitles","Title","Author","Availability"));
            grid.Columns[0].DefaultCellStyle.Font=Face(14);
            LinkRows(grid,row=>TitlePopup((CatalogTitle)row.Tag));
            grid.CellFormatting+=(s,e)=>{
                if(e.RowIndex>=0 && e.ColumnIndex==2)
                    e.CellStyle.ForeColor=e.CellStyle.SelectionForeColor=Convert.ToString(e.Value).EndsWith(" available")?Green:Wine;
            };
            void Search(){
                queryText=query.Text;
                categoryText=filter.Text;
                grid.Rows.Clear();
                foreach(var book in books)
                {
                    if(filter.SelectedIndex>0 && categoryText!=book.Category)continue;
                    if(!Surface.Matches(queryText.Trim(),book.Title,book.Author,book.ISBN))continue;
                    int count=book.Copies.Count(c=>HasStatus(c,"Available"));
                    string text=count>0?count+" available":Availability(book)=="On loan"?"All on loan":
                        book.Copies.All(c=>HasStatus(c,"Withdrawn"))?"No copies":"Unavailable";
                    grid.Rows[grid.Rows.Add(book.Title,book.Author,text)].Tag=book;
                }
                grid.ClearSelection();
            }
            query.TextChanged+=(s,e)=>Search();
            filter.SelectedIndexChanged+=(s,e)=>Search();
            Search();
        }

        private void TitlePopup(CatalogTitle book)
        {
            bool reserved=activity.Reservations.AsEnumerable().Any(r=>(bool)r["active"] && Equals(r["title_id"],book.Id));
            bool allowed=(bool)activity.Profile["can_reserve"];
            var copies=book.Copies.Where(c=>!HasStatus(c,"Withdrawn")).ToArray();
            using(var d=new Popup(book.Title,740,Math.Min(640,Math.Max(345,250+copies.Length*64))))
            {
                d.Body.Add(Caption(string.Join("   ·   ",new[]{book.Author,book.Category,book.ResourceType}
                    .Where(x=>!string.IsNullOrWhiteSpace(x))),16),38).ForeColor=Muted;
                var grid=d.Body.Add(MemberGrid("titleCopies","Accession","Shelf","Availability"));
                foreach(var c in copies)
                    grid.Rows.Add(c.Accession,string.IsNullOrWhiteSpace(c.Shelf)?"Unassigned":
                        string.IsNullOrWhiteSpace(book.Category)?c.Shelf:book.Category+" · "+c.Shelf,
                        HasStatus(c,"Borrowed")?"On loan":c.Status);
                grid.ClearSelection();
                if(!reserved && allowed && Availability(book)=="On loan"){
                    var footer=d.Body.Add(new Panel(),50);
                    var reserve=Btn("Reserve",()=>d.DialogResult=DialogResult.OK,true);
                    reserve.Dock=DockStyle.Right;
                    reserve.MinimumSize=new Size(125,40);
                    var hint=Caption("All copies are on loan. Join the waiting list.",15);
                    hint.Dock=DockStyle.Fill;
                    hint.ForeColor=Muted;
                    footer.Controls.Add(hint);
                    footer.Controls.Add(reserve);
                }
                else if(reserved || !allowed || copies.Length==0)
                    d.Body.Add(Caption(reserved?"You already have a reservation for this title.":
                        copies.Length==0?"No physical copies.":"Reservations are disabled for your member type.",14),40);
                if(DialogBackdrop.Show(this,d.ShowDialog)!=DialogResult.OK)return;
            }
            using(var d=new Popup("Reserve "+book.Title+"?",550,320))
            {
                d.Body.Add(Caption("All copies are on loan.",15),30).ForeColor=Muted;
                d.Body.Add(new Panel{BackColor=Sand},1);
                var author=Caption(book.Author,15,true);
                author.TextAlign=ContentAlignment.MiddleRight;
                d.Body.Add(Line(Caption("Author",15),author),35);
                d.Body.Add(Caption("You will join the waiting list for the next available copy.",15),36);
                d.Body.Add(Caption("Once your copy is ready, you have "+PickupHours+" hours to pick it up.",15),36).ForeColor=Wine;
                if(!ConfirmMember(d,"Cancel","Reserve title"))return;
            }
            try{App.Circulation.Reserve(book.Id);}
            catch(LibraryException ex){MessageBox.Show(this,ex.Message,"Reservations");ShowMemberTab(4);return;}
            ShowMemberTab(2);
        }
    }
}
