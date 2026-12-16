using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Inventory
    {
        private const string Pending="Pending verification";
        private static readonly string[] Conditions={"Available","Damaged","Repair","Missing"};
        private Sheet stockCard;
        private ComboBox statusFilter;
        private TextBox stockQuery;
        private Label instruction,emptyStock;
        private Button pendingAction;
        private CatalogCopy nextPending;
        private readonly Color muted=Color.FromArgb(118,89,90);

        private void InitializeInventoryDesk()
        {
            workspace.Dispose();
            AutoScroll=true;
            Notices.Attach(bell);
            bell.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            instruction=Caption("Select a copy to check its shelf and condition.",14,true);
            instruction.ForeColor=Cream;
            pendingAction=Btn("Pending shelving",()=>CheckCopy(nextPending),true);
            pendingAction.Visible=false;
            stockCard=new Sheet{Padding=new Padding(24,24,24,14)};
            Controls.AddRange(new Control[]{instruction,pendingAction,stockCard});
            RoundedCorners.Apply(stockCard,13);

            stockQuery=new Circulation.CheckoutInput{Name="searchField",Hint="Enter an accession number or title"};
            statusFilter=Options(new[]{"All statuses","Pending shelving","Available","Borrowed","Damaged","Repair","Missing"});
            statusFilter.Name="stockFilter";
            var find=Field("Find a copy",stockQuery,7);
            var filter=Field("Stock status",statusFilter,7);
            stockQuery.Parent.Height=statusFilter.Parent.Height=44;
            find.Margin=new Padding(0,0,16,0);
            filter.Margin=Padding.Empty;
            var fields=stockCard.Add(Line(find,filter),89);
            fields.ColumnStyles[0].Width=70;
            fields.ColumnStyles[1].Width=30;

            copiesGrid=Catalog.CatalogGrid("Accession","Title","Shelf","Status","Last verified");
            copiesGrid.Name="copiesGrid";
            copiesGrid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            int[] weights={166,272,112,164,165};
            for(int i=0;i<weights.Length;i++) copiesGrid.Columns[i].FillWeight=weights[i];
            copiesGrid.Columns[3].DefaultCellStyle.Font=Face(13,true);
            copiesGrid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            ChevronColumn(copiesGrid);
            stockCard.Add(copiesGrid);
            emptyStock=Caption("No copies match your search.",14);
            emptyStock.ForeColor=muted;
            emptyStock.TextAlign=ContentAlignment.MiddleCenter;
            copiesGrid.Controls.Add(emptyStock);
            void PlaceEmpty() => emptyStock.SetBounds(0,copiesGrid.ColumnHeadersHeight+12,copiesGrid.Width,40);
            copiesGrid.SizeChanged+=(s,e)=>PlaceEmpty();
            PlaceEmpty();
            stockQuery.TextChanged+=(s,e)=>FilterStock();
            statusFilter.SelectedIndexChanged+=(s,e)=>FilterStock();
            copiesGrid.CellClick+=(s,e)=>{
                if(e.RowIndex>=0) CheckCopy(copiesGrid.Rows[e.RowIndex].Tag as CatalogCopy);
            };
            copiesGrid.KeyDown+=(s,e)=>{
                if(e.KeyCode!=Keys.Enter)return;
                e.SuppressKeyPress=true;
                CheckCopy(copiesGrid.CurrentRow?.Tag as CatalogCopy);
            };
            SizeChanged+=(s,e)=>ArrangeStock();
            ArrangeStock();
        }

        private void ArrangeStock()
        {
            int gap=ClientSize.Width<800?18:34;
            int width=Math.Max(620,ClientSize.Width-2*gap);
            bool tall=ClientSize.Height>=795;
            int y=tall?124:96;
            var origin=AutoScrollPosition;
            heading.Location=new Point(origin.X+gap-2,origin.Y+(tall?45:28));
            bell.Location=new Point(origin.X+gap+width-60,heading.Top+6);
            int actionWidth=pendingAction.PreferredSize.Width;
            pendingAction.SetBounds(origin.X+gap+width-actionWidth,origin.Y+y,actionWidth,40);
            instruction.SetBounds(origin.X+gap,origin.Y+y,width-(nextPending==null?0:actionWidth+10),40);
            int top=y+60;
            stockCard.SetBounds(origin.X+gap,origin.Y+top,width,Math.Max(290,ClientSize.Height-top-(tall?50:26)));
        }

        private void LoadStock()
        {
            // Keep special conditions reachable without offering them as manual status changes.
            foreach(var status in new[]{"Reserved","Lost","Withdrawn"})
                if(!statusFilter.Items.Contains(status) && titles.Any(t=>!t.Archived && t.Copies.Any(c=>c.Status==status)))
                    statusFilter.Items.Add(status);
            FilterStock();
        }

        private void FilterStock()
        {
            var query=stockQuery.Text.Trim();
            var filter=statusFilter.Text;
            var results=titles.Where(t=>!t.Archived).SelectMany(t=>t.Copies,
                (t,c)=>new {Book=t,Copy=c,Status=c.Status==Pending?"Pending shelving":c.Status})
                .Where(r=>Matches(r.Copy.Accession,query)||Matches(r.Book.Title,query))
                .OrderByDescending(r=>r.Copy.Status==Pending).ThenByDescending(r=>r.Copy.Verified);
            nextPending=null;
            copiesGrid.SuspendLayout();
            copiesGrid.Rows.Clear();
            foreach(var item in results)
            {
                var copy=item.Copy;
                if(statusFilter.SelectedIndex>0 && filter!=item.Status)continue;
                if(nextPending==null && copy.Status==Pending)nextPending=copy;
                int i=copiesGrid.Rows.Add(copy.Accession,item.Book.Title,string.IsNullOrWhiteSpace(copy.Shelf)?"—":copy.Shelf,
                    item.Status,copy.Verified?.ToString("dd MMM yyyy")??"—");
                copiesGrid.Rows[i].Tag=copy;
            }
            copiesGrid.ClearSelection();
            emptyStock.Visible=copiesGrid.Rows.Count==0;
            copiesGrid.ResumeLayout(true);
            pendingAction.Visible=nextPending!=null;
            ArrangeStock();
        }

        private void InspectStock(CatalogCopy copy)
        {
            var book=titles.First(t=>t.Copies.Contains(copy));
            if(copy.Status=="Borrowed")
            {
                var member=App.Member.Members().FirstOrDefault(m=>m.BorrowingHistory.Any(l=>
                    l.Accession==copy.Accession && string.IsNullOrEmpty(l.Returned)));
                if(member!=null)
                {
                    int count=member.BorrowingHistory.Count(l=>string.IsNullOrEmpty(l.Returned));
                    using(var summary=new Popup(member.FullName,474,215))
                    {
                        summary.Body.Add(Caption("School ID "+member.MemberId,15),26).ForeColor=muted;
                        var info=summary.Body.Add(Caption(member.MemberType+"   ·   "+member.Status+
                            "\n"+count+" of "+App.Member.LoanLimit(member.MemberType)+" books on loan",15),82);
                        info.Padding=new Padding(16,0,16,0);
                        info.BackColor=Sand;
                        RoundedCorners.Apply(info,9);
                        DialogBackdrop.Show(this,summary.ShowDialog,0.25);
                    }
                    return;
                }
            }
            if(copy.Status=="Borrowed" || copy.Status=="Reserved" || copy.Status=="Withdrawn")
            {
                using(var locked=new Popup(copy.Status+" copy",474,235))
                {
                    locked.Body.Add(Caption(book.Title,16,true),46);
                    locked.Body.Add(Caption(copy.Accession+"   ·   "+copy.Shelf),26);
                    locked.Body.Add(Caption(copy.Status=="Reserved"?"Held for pickup. See Circulation → Reservations.":
                        copy.Status=="Borrowed"?"Return this copy before updating its condition.":"This copy has been withdrawn."),42);
                    DialogBackdrop.Show(this,locked.ShowDialog,0.25);
                }
                return;
            }
            bool pending=copy.Status==Pending;
            string condition=pending?"Available":copy.Status;
            var shelf=Input(copy.Shelf);
            var help=Caption(pending?"Confirm only after shelving this copy and checking it is in good condition.":
                "Check the shelf and condition before saving.",13,true);
            help.ForeColor=muted;
            var save=Btn("Verify and save",()=>{},true);
            using(var dialog=new Popup(pending?"Assign shelf and verify copy":"Check copy",660,pending?485:586,save))
            {
                dialog.Header.Height=72;
                dialog.Header.Padding=new Padding(28,9,20,0);
                dialog.Heading.Font=Face(23,true);
                var body=dialog.Body;
                body.Padding=new Padding(32,3,32,0);
                var footer=dialog.Controls.OfType<FlowLayoutPanel>().Single();
                footer.Height=76;
                footer.Padding=new Padding(0,0,32,0);
                var cancel=footer.Controls.OfType<Button>().Last();
                cancel.AutoSize=save.AutoSize=false;
                save.Size=new Size(196,46);
                cancel.Size=new Size(104,46);
                save.Margin=Padding.Empty;
                cancel.Margin=new Padding(0,0,12,0);
                save.Padding=cancel.Padding=Padding.Empty;
                cancel.Font=save.Font=Face(15,true);
                body.Add(Caption(book.Author,14),33).ForeColor=muted;
                body.Add(new Panel{BackColor=Color.FromArgb(235,211,201)},1);
                var name=Caption(book.Title,15,true);
                name.TextAlign=ContentAlignment.MiddleRight;
                name.AutoEllipsis=false;
                int titleWidth=(dialog.ClientSize.Width-body.Padding.Horizontal-SystemInformation.VerticalScrollBarWidth)*81/100;
                int titleHeight=Math.Max(43,name.GetPreferredSize(new Size(titleWidth,0)).Height+8);
                dialog.Height=Math.Min(Screen.FromControl(this).WorkingArea.Height-30,dialog.Height+titleHeight-43);
                var titleRow=body.Add(Line(Caption("Title",14,true),name),titleHeight);
                titleRow.ColumnStyles[0].Width=19;
                titleRow.ColumnStyles[1].Width=81;
                var id=Caption(copy.Accession,15);
                id.TextAlign=ContentAlignment.MiddleRight;
                id.ForeColor=Wine;
                var accession=body.Add(Line(Caption("Accession",14,true),id),42);
                accession.BackColor=Sand;
                accession.Padding=new Padding(12,0,12,0);
                RoundedCorners.Apply(accession,8);
                var entry=Field("Shelf or section",shelf,7);
                entry.Padding=new Padding(0,6,0,0);
                shelf.Parent.Height=50;
                body.Add(entry,90);
                if(!pending)
                {
                    var value=Caption(condition,14,true);
                    var status=body.Add(Line(Caption("Copy status",14,true),value),36);
                    status.ColumnStyles[0].Width=26;
                    status.ColumnStyles[1].Width=74;
                    var buttons=Conditions.Select(c=>Btn(c,()=>{})).ToArray();
                    body.Add(Line(buttons),46);
                    buttons[0].Margin=new Padding(0,0,9,0);
                    buttons[3].Margin=new Padding(9,0,0,0);
                    void SelectStatus(string selected)
                    {
                        condition=value.Text=selected;
                        foreach(var button in buttons)
                        {
                            button.BackColor=button.Text==selected?Wine:Sand;
                            button.ForeColor=button.Text==selected?Cream:Wine;
                        }
                    }
                    foreach(var button in buttons)
                    {
                        button.Font=Face(14,true);
                        button.Padding=Padding.Empty;
                        button.AutoSize=false;
                        button.Click+=(s,e)=>SelectStatus(button.Text);
                    }
                    SelectStatus(condition);
                }
                body.Add(help,50);
                save.Click+=(s,e)=>{
                    if(string.IsNullOrWhiteSpace(shelf.Text))
                    {
                        help.ForeColor=Wine;
                        help.Text="Enter a shelf or section before verifying this copy.";
                        shelf.Focus();
                        return;
                    }
                    try
                    {
                        App.Catalog.Verify(copy.Accession,shelf.Text.Trim(),condition);
                        dialog.DialogResult=DialogResult.OK;
                    }
                    catch(LibraryException ex){help.ForeColor=Wine;help.Text=ex.Message;}
                };
                DialogBackdrop.Show(this,dialog.ShowDialog,0.25);
                if(dialog.DialogResult==DialogResult.OK)SetTitles(App.Catalog.Catalog());
            }
        }
    }
}
