using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Circulation
    {
        private readonly TextBox loanSearch=Input();
        private readonly Label loanMember=Caption("",15,true), loanHeading=Caption("Current loans",18,true),
            selectedCount=Caption("",15,true), selectionValue=Caption("",14,true);
        private readonly Panel summary=new Panel{BackColor=Sand};
        private readonly DataGridView choices=Grid("School ID","Name","Type"),
            loanGrid=Grid("Title","Accession","Due date","Overdue","Fine");
        private readonly HashSet<int> marked=new HashSet<int>();
        private Panel loanField;
        private Button backToMembers;
        private List<Loan> current=new List<Loan>();

        private void InitializeLoans()
        {
            loanField=Field("Search by name or school ID",loanSearch,labelGap:8);
            loanSearch.Name="loanSearch";
            loanGrid.Name="currentLoans";
            choices.Name="matchingMembers";
            backToMembers=Btn("← Back",()=>{
                if(DeskDirty && !ConfirmClear())return;
                loanSearch.Clear();
                loanSearch.Focus();
            });
            backToMembers.Name="backToMembers";
            backToMembers.AccessibleName="Back to member list";
            backToMembers.Visible=false;
            loansCard.Controls.Add(backToMembers);
            loansCard.Controls.AddRange(new Control[]{loanField,loanMember,loanHeading,choices,loanGrid,summary});
            summary.Controls.AddRange(new Control[]{selectedCount,selectionValue});
            selectionValue.ForeColor=Wine;
            selectionValue.TextAlign=ContentAlignment.MiddleRight;
            RoundedCorners.Apply(summary,8);
            ChevronColumn(choices);
            RowClick(choices,i=>loanSearch.Text=((MemberDetails)choices.Rows[i].Tag).MemberId);
            loanGrid.Columns.Add(new DataGridViewCheckBoxColumn {HeaderText="Selection",MinimumWidth=88,
                FillWeight=92,SortMode=DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle=new DataGridViewCellStyle {Alignment=DataGridViewContentAlignment.MiddleCenter,Padding=Padding.Empty}});
            loanGrid.Columns[2].MinimumWidth=102;
            loanGrid.Columns[3].MinimumWidth=95;
            loanGrid.Columns[4].MinimumWidth=80;
            loanGrid.CellFormatting+=(s,e)=>{
                if(e.RowIndex<0)return;
                e.CellStyle.SelectionBackColor=e.CellStyle.BackColor=e.RowIndex==hoveredLoanRow?Sand:Cream;
                e.CellStyle.SelectionForeColor=e.CellStyle.ForeColor;
            };
            loanGrid.MouseMove+=(s,e)=>{
                var hit=loanGrid.HitTest(e.X,e.Y);
                HoverLoan(hit.RowIndex);
                loanGrid.Cursor=OverLoanBox(hit,e.Location)?Cursors.Hand:Cursors.Default;
            };
            loanGrid.MouseLeave+=(s,e)=>HoverLoan(-1);
            loanGrid.Scroll+=(s,e)=>HoverLoan(-1);
            loanGrid.MouseClick+=(s,e)=>{
                if(e.Button!=MouseButtons.Left)return;
                var hit=loanGrid.HitTest(e.X,e.Y);
                if(OverLoanBox(hit,e.Location))ToggleLoan(hit.RowIndex);
            };
            loanGrid.CellPainting+=(s,e)=>{
                if(e.RowIndex<0 || e.ColumnIndex<0)return;
                if(e.ColumnIndex!=5 || !(e.Value is bool selected))
                {
                    e.Paint(e.CellBounds,e.PaintParts & ~DataGridViewPaintParts.Focus);
                    e.Handled=true;
                    return;
                }
                e.PaintBackground(e.CellBounds,false);
                var r=LoanBox(e.CellBounds);
                using(var pen=new Pen(Wine))
                using(var brush=new SolidBrush(Wine))
                {
                    if(selected)
                    {
                        e.Graphics.FillRectangle(brush,r);
                        TextRenderer.DrawText(e.Graphics,"✓",e.CellStyle.Font,r,Color.White,
                            TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter|TextFormatFlags.NoPadding);
                    }
                    else e.Graphics.DrawRectangle(pen,r);
                }
                e.Handled=true;
            };
            loanGrid.KeyDown+=(s,e)=>{
                if(e.KeyCode!=Keys.Enter && e.KeyCode!=Keys.Space)return;
                e.SuppressKeyPress=true;
                var cell=loanGrid.CurrentCell;
                if(cell!=null && cell.ColumnIndex==5)ToggleLoan(cell.RowIndex);
            };
            loanSearch.TextChanged+=(s,e)=>{if(!resetting)LoadMemberLoans();};
            loanSearch.KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Enter && choices.Visible && choices.CurrentRow!=null){
                    e.SuppressKeyPress=true;
                    loanSearch.Text=((MemberDetails)choices.CurrentRow.Tag).MemberId;
                }
            };
        }

        private int hoveredLoanRow=-1;

        private static Rectangle LoanBox(Rectangle cell) =>
            new Rectangle(cell.Left+(cell.Width-18)/2,cell.Top+(cell.Height-18)/2,18,18);

        private bool OverLoanBox(DataGridView.HitTestInfo hit,Point point) =>
            hit.ColumnIndex==5 && hit.RowIndex>=0 && loanGrid[5,hit.RowIndex].Value is bool &&
            LoanBox(loanGrid.GetCellDisplayRectangle(5,hit.RowIndex,false)).Contains(point);

        private void HoverLoan(int row)
        {
            if(hoveredLoanRow==row)return;
            int old=hoveredLoanRow;
            hoveredLoanRow=row;
            if(old>=0 && old<loanGrid.RowCount)loanGrid.InvalidateRow(old);
            if(row>=0)loanGrid.InvalidateRow(row);
        }

        private void ToggleLoan(int i)
        {
            var loan=(Loan)loanGrid.Rows[i].Tag;
            if(activeTab==renew && (loan.Restriction!=null || terms.Blocked!=null))return;
            if(!marked.Add(loan.Id))marked.Remove(loan.Id);
            loanGrid.Rows[i].Cells[5].Value=marked.Contains(loan.Id);
            LoanSummary();
        }

        private void ArrangeLoans()
        {
            int w=loansCard.Width-48,h=loansCard.Height;
            bool compact=w<650;
            var widths=compact ? new[]{70,82,81,77,65,72} : new[]{110,100,103,103,85,95};
            for(int i=0;i<widths.Length;i++) loanGrid.Columns[i].MinimumWidth=widths[i];
            loanGrid.DefaultCellStyle.Padding=compact?new Padding(2,9,1,9):new Padding(6,12,4,12);
            loanGrid.ColumnHeadersDefaultCellStyle.Padding=compact?new Padding(2,8,1,8):new Padding(6,9,4,9);
            loanField.SetBounds(24,20,w*58/100,loanField.Height);
            loanMember.SetBounds(loanField.Right+22,23,w-loanField.Width-22,64);
            backToMembers.Location=new Point(24,101);
            int offset=borrower!=null?backToMembers.Width+12:0;
            loanHeading.SetBounds(24+offset,100,Math.Max(1,w-offset),39);
            choices.SetBounds(24,151,w,h-175);
            loanGrid.SetBounds(24,151,w,h-255);
            summary.SetBounds(24,h-84,w,60);
            selectedCount.SetBounds(14,0,w*42/100-14,60);
            selectionValue.SetBounds(w*42/100,0,w-w*42/100-14,60);
        }

        private void LoadMemberLoans()
        {
            marked.Clear();
            string query=loanSearch.Text.Trim();
            var matches=directory.Where(m=>Surface.Matches(query,m.FullName,m.MemberId)).ToList();
            borrower=matches.FirstOrDefault(m=>string.Equals(m.MemberId,query,StringComparison.OrdinalIgnoreCase));
            if(borrower==null && matches.Count==1 && query.Length>0)borrower=matches[0];
            backToMembers.Visible=borrower!=null;
            choices.Visible=borrower==null;
            summary.Visible=loanGrid.Visible=borrower!=null;
            choices.Rows.Clear();
            hoveredLoanRow=-1;
            loanGrid.Rows.Clear();
            loanGrid.Cursor=Cursors.Default;
            loanGrid.SelectionMode=DataGridViewSelectionMode.CellSelect;
            current.Clear();
            terms=null;
            loanMember.Text="";
            if(borrower==null)
            {
                loanHeading.Text=matches.Count==0?"No matching member":"Select a member";
                foreach(var m in matches)choices.Rows[choices.Rows.Add(m.MemberId,m.FullName,m.MemberType)].Tag=m;
                choices.ClearSelection();
                UpdateAction(0,false);
                return;
            }
            bool extending=activeTab==renew;
            terms=App.Circulation.TermsFor(borrower.MemberId,false);
            current=App.Circulation.OpenLoans(borrower.MemberId,"");
            loanMember.Text=borrower.FullName+"\n"+borrower.MemberType+"   ·   "+borrower.MemberId;
            loanHeading.Text=current.Count==0?"No current loans":"Current loans";
            loanGrid.Columns[3].HeaderText=extending?"New due date":"Overdue";
            loanGrid.Columns[4].HeaderText=extending?"Renewals":"Fine";
            foreach(var loan in current)
            {
                var days=(loan.Today-loan.Due).Days;
                var restriction=extending ? loan.Restriction ?? (terms.Blocked==null?null:"Blocked") : null;
                string change=extending ? (restriction==null?loan.Proposed.ToString("dd MMM yyyy"):"—") :
                    days>0 ? days+(days==1?" day":" days") : "—";
                var row=loanGrid.Rows[loanGrid.Rows.Add(loan.Title,loan.Accession,loan.Due.ToString("dd MMM yyyy"),
                    change,extending?loan.Renewals+" of "+terms.Renewals:Money(loan.Fine),false)];
                row.Tag=loan;
                if(restriction!=null)row.Cells[5]=new DataGridViewTextBoxCell {Value=restriction,Style=new DataGridViewCellStyle {
                    ForeColor=Wine,SelectionForeColor=Wine,Alignment=DataGridViewContentAlignment.MiddleCenter}};
                if(days>0)foreach(int col in new[]{3,4})row.Cells[col].Style.ForeColor=Wine;
            }
            loanGrid.ClearSelection();
            LoanSummary();
        }

        private void LoanSummary()
        {
            selectedCount.Text=CountBooks(marked.Count)+" selected";
            selectionValue.Text=activeTab==returns ? "Total fine    "+Money(current.Where(l=>marked.Contains(l.Id)).Sum(l=>l.Fine)) :
                terms.Blocked ?? "Extension per loan    "+terms.Days+" days";
            UpdateAction(marked.Count,true);
        }

        private void CommitLoans()
        {
            var selected=current.Where(l=>marked.Contains(l.Id)).ToArray();
            bool extending=activeTab==renew;
            var info=extending?terms.Days+" days":Money(selected.Sum(l=>l.Fine));
            if(selected.Length==0 || !Review(extending?"Renew":"Return",selected,info))return;
            var charges=App.Circulation.ProcessLoans(borrower.MemberId,selected,extending);
            deskCharge=charges.FirstOrDefault();
            LoadMemberLoans();
            Receipt(extending?"Renewal complete":"Return complete",selected,info,false);
        }

        private static void FormatLoanDialog(Popup dialog,DataGridView grid,bool extending,string value)
        {
            grid.MinimumSize=Size.Empty;
            grid.DefaultCellStyle.SelectionBackColor=Cream;
            grid.CellPainting+=(s,e)=>{
                if(e.RowIndex<0)return;
                e.Paint(e.CellBounds,e.PaintParts & ~DataGridViewPaintParts.Focus);
                e.Handled=true;
            };
            var strip=dialog.Body.Add(new Panel{BackColor=Sand,Padding=new Padding(12,0,12,0)},46);
            var label=Caption(extending?"Extension per loan":"Total fine",14,true);
            var amount=Caption(value,15,true);
            amount.ForeColor=Wine;
            amount.TextAlign=ContentAlignment.MiddleRight;
            amount.Width=amount.PreferredWidth+8;
            amount.Dock=DockStyle.Right;
            label.Dock=DockStyle.Fill;
            strip.Controls.Add(label);
            strip.Controls.Add(amount);
            RoundedCorners.Apply(strip,8);
            // Measure wrapped rows after layout. Long lists scroll inside the table.
            dialog.Load+=(s,e)=>{
                grid.ClearSelection();
                int rows=grid.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
                int content=grid.ColumnHeadersHeight+rows+2;
                int limit=Screen.FromControl(dialog).WorkingArea.Height-40;
                int height=dialog.Height-grid.Height+Math.Min(content,370);
                dialog.Height=Math.Min(limit,height);
            };
        }

        private bool Review(string verb,Loan[] items,string info)
        {
            bool extending=verb=="Renew";
            Popup popup=null;
            using(popup=new Popup(verb+" "+CountBooks(items.Length)+"?",670,420,
                Btn("Confirm "+(verb=="Check out"?"checkout":extending?"renewal":"return"),()=>popup.DialogResult=DialogResult.OK,true)))
            {
                popup.Body.Add(Caption(borrower.FullName+"   ·   "+borrower.MemberId,15,true),32);
                var grid=popup.Body.Add(Grid("Title","Accession",extending?"New due date":verb=="Return"?"Fine":"Shelf"));
                foreach(var item in items)grid.Rows.Add(item.Title,item.Accession,extending?item.Proposed.ToString("dd MMM yyyy"):
                    verb=="Return"?Money(item.Fine):item.Shelf);
                if(verb=="Check out")popup.Body.Add(Caption(info,15,true),36);
                else FormatLoanDialog(popup,grid,extending,info);
                popup.ShowOver(this);
                return popup.DialogResult==DialogResult.OK;
            }
        }

        private void Receipt(string title,Loan[] items,string info,bool issued)
        {
            bool pay=false;
            using(var dialog=new Popup(title,665,414))
            {
                string member=issued?"School ID "+items[0].Card:borrower.FullName+"   ·   "+items[0].Card;
                dialog.Body.Add(Caption(member+"   ·   "+CountBooks(items.Length),15,true),34);
                var table=dialog.Body.Add(Grid("Title","Accession",issued?"Due date":activeTab==renew?"New due date":"Fine"));
                foreach(var l in items)table.Rows.Add(l.Title,l.Accession,issued?l.Due.ToString("dd MMM yyyy"):
                    activeTab==renew?l.Proposed.ToString("dd MMM yyyy"):Money(l.Fine));
                if(issued)dialog.Body.Add(Caption(info,15,true),35);
                else FormatLoanDialog(dialog,table,activeTab==renew,info);
                if(issued)dialog.Body.Add(Buttons(Btn("View borrowing slip",()=>{
                    using(var slip=new Dialogs.BorrowingSlip()){
                        slip.SetLoans(items);
                        DialogBackdrop.Show(dialog,slip.ShowDialog);
                    }
                })),42);
                else if(deskCharge!=null)dialog.Body.Add(Buttons(Btn("Go to fines",()=>{pay=true;dialog.Close();},true)),42);
                dialog.ShowOver(this);
            }
            if(pay) PaymentRequested?.Invoke(this,EventArgs.Empty);
        }
    }
}
