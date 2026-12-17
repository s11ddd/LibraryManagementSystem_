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
        private readonly CheckoutInput copySearch=new CheckoutInput(), borrowerId=new CheckoutInput();
        private readonly Dictionary<Loan,int> titleIds=new Dictionary<Loan,int>();
        private readonly Label booksHeading=Caption("Available books",18,true), whoHeading=Caption("Borrower",18,true),
            identity=Caption("",15,true), eligibility=Caption("",13,true), cartHeading=Caption("",18,true);
        private readonly Panel datePanel=new Panel{BackColor=Sand};
        private readonly DataGridView stockGrid=Grid("Title","Accession","Shelf"), cartGrid=Grid("Title");
        private Panel copyField,idField;
        private readonly Panel suggestions=new Panel {Visible=false,BackColor=Color.White,Padding=new Padding(2)};
        private readonly ListBox matches=new ListBox {
            Name="borrowerMatches",AccessibleName="Matching borrowers",Dock=DockStyle.Fill,
            BorderStyle=BorderStyle.None,IntegralHeight=false,TabStop=false,
            DisplayMember=nameof(MemberDetails.FullName),DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=40
        };
        private readonly Font smallTitle=Face(12);
        private readonly List<Loan> stock=new List<Loan>();
        private readonly List<Loan> cart=new List<Loan>();

        private void InitializeCart()
        {
            copySearch.Name="copySearch";
            borrowerId.Name="borrowerId";
            copyField=CheckoutField("Find a copy",copySearch,"Enter a title or accession number");
            idField=CheckoutField("Name or school ID",borrowerId,"Search by name or school ID");
            stockGrid.Name="availableBooks";
            stockGrid.Disposed+=(s,e)=>smallTitle.Dispose();
            cartGrid.Name="borrowingCart";
            Actions(stockGrid,"Add",50);
            EnableStockHover();
            Actions(cartGrid,"Remove",72);
            stockGrid.Columns[0].MinimumWidth=64;
            stockGrid.DefaultCellStyle.Padding=new Padding(3,12,2,12);
            stockGrid.ColumnHeadersDefaultCellStyle.Padding=new Padding(3,9,2,9);
            stockGrid.Columns[1].MinimumWidth=84;
            stockGrid.Columns[2].MinimumWidth=44;
            stockGrid.Columns[2].FillWeight=58;
            cartGrid.Columns[0].MinimumWidth=85;
            cartGrid.ColumnHeadersVisible=false;
            booksCard.Controls.AddRange(new Control[]{booksHeading,copyField,stockGrid});
            borrowerCard.Controls.AddRange(new Control[]{whoHeading,idField,identity,eligibility,cartHeading,cartGrid,cartHint,datePanel});
            borrowerCard.Controls.AddRange(new Control[]{prompt,memberType,emptyTitle,cartSplit});
            memberType.TextAlign=ContentAlignment.MiddleRight;
            prompt.TextAlign=cartHint.TextAlign=ContentAlignment.TopLeft;
            prompt.ForeColor=cartHint.ForeColor=memberType.ForeColor=Muted;
            datePanel.Controls.Add(split);
            for(int i=0;i<3;i++)
            {
                dateLabels[i].ForeColor=Muted;
                dateValues[i].TextAlign=ContentAlignment.MiddleRight;
                dateValues[i].Name="summary"+i;
                datePanel.Controls.Add(dateLabels[i]);
                datePanel.Controls.Add(dateValues[i]);
            }
            stockGrid.RowTemplate.MinimumHeight=55;
            stockGrid.Columns[0].FillWeight=165;
            stockGrid.Columns[2].FillWeight=72;
            eligibility.Padding=new Padding(8,0,6,0);
            RoundedCorners.Apply(datePanel,8);
            RoundedCorners.Apply(eligibility,6);
            RowClick(stockGrid,AddCopy,3);
            RowClick(cartGrid,i=>{cart.RemoveAt(i);FillStock();ShowCart();},1);
            copySearch.TextChanged+=(s,e)=>{if(!resetting)FillStock();};
            copySearch.KeyDown+=(s,e)=>{
                if(e.KeyCode!=Keys.Enter)return;
                e.SuppressKeyPress=true;
                foreach(DataGridViewRow row in stockGrid.Rows)
                    if(string.Equals(((Loan)row.Tag).Accession,copySearch.Text.Trim(),StringComparison.OrdinalIgnoreCase))
                    { AddCopy(row.Index); break; }
            };
            InitializeBorrowerSearch();
        }

        private void InitializeBorrowerSearch()
        {
            suggestions.Controls.Add(matches);
            borrowerCard.Controls.Add(suggestions);
            suggestions.BringToFront();
            suggestions.VisibleChanged+=(s,e)=>prompt.Visible=!suggestions.Visible && borrower==null;
            RoundedCorners.ApplyInput(suggestions);
            matches.Font=borrowerId.Font;
            matches.DrawItem+=(s,e)=>{
                if(e.Index<0 || e.Index>=matches.Items.Count)return;
                var member=(MemberDetails)matches.Items[e.Index];
                var area=e.Bounds;
                using(var fill=new SolidBrush(e.Index==matches.SelectedIndex?Sand:Color.White))
                    e.Graphics.FillRectangle(fill,area);
                area.Inflate(-10,0);
                int idWidth=Math.Min(area.Width/2,TextRenderer.MeasureText(member.MemberId,matches.Font).Width+4);
                var id=new Rectangle(area.Right-idWidth,area.Top,idWidth,area.Height);
                area.Width=Math.Max(1,area.Width-idWidth-8);
                const TextFormatFlags flags=TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
                TextRenderer.DrawText(e.Graphics,member.FullName,matches.Font,area,Ink,flags);
                TextRenderer.DrawText(e.Graphics,member.MemberId,matches.Font,id,Muted,flags|TextFormatFlags.Right);
            };
            matches.MouseMove+=(s,e)=>{
                int i=matches.IndexFromPoint(e.Location);
                if(i>=0 && i!=matches.SelectedIndex)matches.SelectedIndex=i;
            };
            matches.MouseClick+=(s,e)=>{
                if(e.Button==MouseButtons.Left)ChooseBorrower(matches.IndexFromPoint(e.Location));
            };
            borrowerId.TextChanged+=(s,e)=>{
                suggestions.Hide();
                if(resetting)return;
                string query=borrowerId.Text.Trim();
                borrower=directory.FirstOrDefault(m=>string.Equals(m.MemberId,query,StringComparison.OrdinalIgnoreCase));
                terms=borrower==null?null:App.Circulation.TermsFor(borrower.MemberId,true);
                matches.BeginUpdate();
                matches.Items.Clear();
                if(borrower==null && query.Length>0)
                    foreach(var m in directory.Where(m=>Surface.Matches(query,m.FullName,m.MemberId)))
                        matches.Items.Add(m);
                matches.EndUpdate();
                ShowCart();
                ShowBorrowerMatches();
            };
            borrowerId.GotFocus+=(s,e)=>ShowBorrowerMatches();
            borrowerId.Click+=(s,e)=>ShowBorrowerMatches();
            borrowerId.Leave+=(s,e)=>{
                if(suggestions.Visible)BeginInvoke(new Action(()=>{
                    if(!borrowerId.Focused && !suggestions.ContainsFocus)suggestions.Hide();
                }));
            };
            suggestions.Leave+=(s,e)=>suggestions.Hide();
            borrowerId.KeyDown+=(s,e)=>{
                if(e.KeyCode==Keys.Enter){
                    e.SuppressKeyPress=true;
                    if(suggestions.Visible)ChooseBorrower(matches.Items.Count==1?0:matches.SelectedIndex);
                    else if(borrower!=null)copySearch.Focus();
                }
                else if(e.KeyCode==Keys.Escape && suggestions.Visible){
                    e.SuppressKeyPress=true;
                    suggestions.Hide();
                }
                else if(e.KeyCode==Keys.Down || e.KeyCode==Keys.Up){
                    e.SuppressKeyPress=true;
                    ShowBorrowerMatches();
                    if(suggestions.Visible)matches.SelectedIndex=Math.Max(0,Math.Min(matches.Items.Count-1,
                        matches.SelectedIndex+(e.KeyCode==Keys.Down?1:-1)));
                }
            };
        }

        private void ShowBorrowerMatches()
        {
            if(activeTab!=checkout || borrowerId.ReadOnly || borrowerId.TextLength==0 ||
                borrower!=null || matches.Items.Count==0)return;
            PositionMatches();
            suggestions.Show();
        }

        private void PositionMatches()
        {
            int top=idField.Bottom+4;
            int rows=Math.Min(matches.Items.Count,Math.Min(5,Math.Max(1,(borrowerCard.Height-top-16)/matches.ItemHeight)));
            suggestions.SetBounds(idField.Left,top,idField.Width,rows*matches.ItemHeight+4);
        }

        private void ChooseBorrower(int index)
        {
            if(index<0 || index>=matches.Items.Count || borrowerId.ReadOnly)return;
            borrowerId.Text=((MemberDetails)matches.Items[index]).MemberId;
            copySearch.Focus();
        }

        private static readonly Color Muted=Color.FromArgb(119,83,89);
        private readonly Label emptyTitle=Caption("No books added yet",15,true),
            cartHint=Caption("",13), memberType=Caption("",13), prompt=Caption("",14);
        private readonly Label[] dateLabels={Caption("Checkout date",13),Caption("Due date",13),Caption("Remaining limit",13)};
        private readonly Label[] dateValues={Caption("—",13,true),Caption("—",13,true),Caption("—",13,true)};
        private readonly Panel split=new Panel{BackColor=Color.FromArgb(232,211,200)};
        private readonly Panel cartSplit=new Panel{BackColor=Color.FromArgb(232,211,200)};
        private bool CanAdd => terms!=null && terms.Blocked==null && terms.Count+cart.Count<terms.Limit;

        internal sealed class CheckoutInput : TextBox
        {
            internal string Hint;
            internal CheckoutInput()
            {
                BorderStyle=BorderStyle.None;
                BackColor=Color.FromArgb(255,253,251);
                ForeColor=Ink;
                Font=Face(14);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                const int paint=15, print=791, printClient=792;
                if((m.Msg!=paint && m.Msg!=print && m.Msg!=printClient) || !IsHandleCreated ||
                   TextLength!=0 || Focused || string.IsNullOrEmpty(Hint))return;
                using(var g=m.Msg==paint || m.WParam==IntPtr.Zero?CreateGraphics():Graphics.FromHdc(m.WParam))
                    TextRenderer.DrawText(g,Hint,Font,ClientRectangle,Muted,BackColor,
                        TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
            }
            protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
            protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
        }

        private static Panel CheckoutField(string title,CheckoutInput editor,string hint)
        {
            var field=new Panel();
            var label=Caption(title,13,true);
            var box=new Panel {BackColor=editor.BackColor};
            editor.AccessibleName=title;
            editor.Hint=hint;
            field.Controls.AddRange(new Control[]{label,box});
            box.Controls.Add(editor);
            RoundedCorners.ApplyInput(box);
            void Fit()
            {
                label.SetBounds(0,0,field.Width,22);
                box.SetBounds(0,26,field.Width,Math.Max(32,field.Height-26));
                int inset=box.Width<300?7:12;
                editor.SetBounds(inset,(box.Height-editor.Height)/2,Math.Max(10,box.Width-2*inset),editor.Height);
            }
            box.Click+=(s,e)=>editor.Focus();
            field.SizeChanged+=(s,e)=>Fit();
            Fit();
            return field;
        }

        private void LoadStock()
        {
            stock.Clear();
            titleIds.Clear();
            if(!DeskReady)return;
            foreach(var title in App.Catalog.Catalog().Where(t=>!t.Archived && t.Circulation!="Reference"))
                foreach(var copy in title.Copies.Where(c=>c.Status=="Available"))
                {
                    var item=new Loan {Title=title.Title,Accession=copy.Accession,Shelf=copy.Shelf};
                    stock.Add(item);
                    titleIds[item]=title.Id;
                }
        }

        private void ArrangeCart()
        {
            int pad=booksCard.Width<420?12:24;
            int w=booksCard.Width-pad*2, right=borrowerCard.Width-pad*2, h=booksCard.Height;
            bool tight=w<310, compact=h<515, full=h>=605;
            stockGrid.Columns[0].DefaultCellStyle.Font=tight?smallTitle:stockGrid.Font;
            stockGrid.DefaultCellStyle.Padding=tight?new Padding(2,10,1,10):new Padding(8,13,3,13);
            stockGrid.Columns[0].DefaultCellStyle.Padding=tight?new Padding(0,10,0,10):stockGrid.DefaultCellStyle.Padding;
            stockGrid.ColumnHeadersDefaultCellStyle.Padding=new Padding(tight?3:8,10,2,10);
            stockGrid.Columns[1].MinimumWidth=tight?88:100;
            stockGrid.Columns[1].DefaultCellStyle.Font=tight?smallTitle:stockGrid.Font;
            stockGrid.Columns[1].DefaultCellStyle.Padding=tight?new Padding(0,10,0,10):stockGrid.DefaultCellStyle.Padding;
            stockGrid.Columns[2].MinimumWidth=46;
            stockGrid.Columns[3].MinimumWidth=tight?43:50;
            stockGrid.Columns[3].Width=tight?43:50;
            int head=compact?5:full?18:10;
            booksHeading.SetBounds(pad,head,w,32);
            whoHeading.SetBounds(pad,head,right,32);
            int fieldTop=compact?39:full?62:48;
            int fieldHeight=compact?62:70;
            copyField.SetBounds(pad,fieldTop,w,fieldHeight);
            idField.SetBounds(pad,fieldTop,right,fieldHeight);
            int start=copyField.Bottom+(compact?9:22);
            stockGrid.SetBounds(pad,start,w,h-start-10);
            if(suggestions.Visible)PositionMatches();
            int typeWidth=right<240?65:82;
            identity.SetBounds(pad,start,right-typeWidth,30);
            memberType.SetBounds(identity.Right,start,typeWidth,30);
            prompt.SetBounds(pad,start,right,44);
            eligibility.SetBounds(pad,start+32,right,compact?40:46);
            cartSplit.SetBounds(pad,eligibility.Bottom+(full?15:4),right,1);
            cartHeading.SetBounds(pad,cartSplit.Bottom+(full?14:3),right,30);
            int cartTop=cartHeading.Bottom+(full?12:2);
            int summaryHeight=full?146:compact?78:106;
            int bottom=h-pad-summaryHeight;
            cartGrid.SetBounds(pad,cartTop,right,Math.Max(48,bottom-cartTop-5));
            emptyTitle.SetBounds(pad,cartTop+(full?13:0),right,25);
            cartHint.SetBounds(pad,emptyTitle.Bottom,right,Math.Max(22,Math.Min(48,bottom-emptyTitle.Bottom-2)));
            datePanel.SetBounds(pad,bottom,right,summaryHeight);
            int inset=right<250?8:full?24:14;
            int valueWidth=Math.Min(right/2,Math.Max(99,TextRenderer.MeasureText("30 May 2026",dateValues[0].Font).Width+5));
            int separator=summaryHeight*60/100;
            split.SetBounds(inset,separator,right-2*inset,1);
            int row=separator/2;
            dateLabels[0].Text=right<255?"Checkout":"Checkout date";
            dateLabels[2].Text=right<255?"Remaining":"Remaining limit";
            for(int i=0;i<3;i++)
            {
                int top=i==2?separator+1:i*row;
                int height=i==2?summaryHeight-top:row;
                dateLabels[i].SetBounds(inset,top,right-2*inset-valueWidth,height);
                dateValues[i].SetBounds(right-inset-valueWidth,top,valueWidth,height);
            }
        }

        private void EnableStockHover()
        {
            int hovered=-1;
            void Hover(int row)
            {
                if(row==hovered)return;
                int previous=hovered;
                hovered=row;
                if(previous>=0 && previous<stockGrid.RowCount)stockGrid.InvalidateRow(previous);
                if(row>=0)stockGrid.InvalidateRow(row);
            }

            stockGrid.SelectionMode=DataGridViewSelectionMode.CellSelect;
            stockGrid.MouseMove+=(s,e)=>Hover(stockGrid.HitTest(e.X,e.Y).RowIndex);
            stockGrid.MouseLeave+=(s,e)=>Hover(-1);
            stockGrid.Scroll+=(s,e)=>Hover(-1);
            stockGrid.RowsRemoved+=(s,e)=>hovered=-1;
            stockGrid.CellFormatting+=(s,e)=>{
                if(e.RowIndex<0)return;
                var background=e.RowIndex==hovered?Sand:Cream;
                e.CellStyle.BackColor=e.CellStyle.SelectionBackColor=background;
                e.CellStyle.SelectionForeColor=e.CellStyle.ForeColor;
            };
            stockGrid.CellPainting+=(s,e)=>{
                if(e.RowIndex<0 || e.ColumnIndex<0 || e.Handled)return;
                e.Paint(e.CellBounds,e.PaintParts & ~DataGridViewPaintParts.Focus);
                e.Handled=true;
            };
        }

        private void FillStock()
        {
            stockGrid.Rows.Clear();
            // Keep the initial list compact. A search still exposes every matching physical copy.
            var matches=stock.Where(l=>!cart.Contains(l) && Surface.Matches(copySearch.Text,l.Title,l.Accession));
            if(string.IsNullOrWhiteSpace(copySearch.Text))
                matches=matches.GroupBy(l=>titleIds[l]).Select(group=>group.First());
            foreach(var item in matches)
                stockGrid.Rows[stockGrid.Rows.Add(item.Title,item.Accession,item.Shelf)].Tag=item;
            stockGrid.ClearSelection();
        }

        private void AddCopy(int index)
        {
            if(!CanAdd)return;
            var item=(Loan)stockGrid.Rows[index].Tag;
            if(cart.Contains(item))return;
            cart.Add(item);
            copySearch.Clear();
            FillStock();
            ShowCart();
        }

        private void ShowCart()
        {
            int remaining=terms==null?0:terms.Limit-terms.Count-cart.Count;
            bool eligible=terms!=null && terms.Blocked==null && remaining>=0;
            bool identified=borrower!=null && terms!=null;
            stockGrid.Columns[3].Visible=CanAdd;
            stockGrid.Columns[2].FillWeight=CanAdd?72:114;
            identity.Visible=memberType.Visible=eligibility.Visible=cartSplit.Visible=identified;
            identity.Text=borrower?.FullName??"";
            memberType.Text=borrower?.MemberType??"";
            prompt.Visible=!identified && !suggestions.Visible;
            prompt.Text=string.IsNullOrWhiteSpace(borrowerId.Text)?"Search for a borrower to start checkout.":
                matches.Items.Count>0?"Select a borrower from the list.":"No matching member.";
            borrowerId.ReadOnly=cart.Count>0;
            borrowerId.BackColor=borrowerId.Parent.BackColor;
            dateValues[0].Text=identified?terms.Today.ToString("dd MMM yyyy"):"—";
            dateValues[1].Text=identified?terms.Today.AddDays(terms.Days).ToString("dd MMM yyyy"):"—";
            dateValues[2].Text=identified?CountBooks(Math.Max(0,remaining)):"—";
            emptyTitle.Visible=cart.Count==0;
            cartHint.Text=!identified?"Identify the borrower to enable Add.":
                eligible?"Choose Add next to a book to add it to the cart.":"Resolve the borrowing restriction first.";
            eligibility.Text=!identified ? "" :
                terms.Blocked ?? (remaining<0?"Remove "+CountBooks(-remaining)+" to meet the limit.":
                $"Eligible · {terms.Count} of {terms.Limit} books on loan");
            eligibility.BackColor=eligible?Color.FromArgb(231,242,233):Sand;
            eligibility.ForeColor=eligible?Green:Wine;
            cartHeading.Text="Borrowing cart ("+cart.Count+")";
            cartGrid.Rows.Clear();
            foreach(var book in cart)cartGrid.Rows.Add(book.Title+"\n"+book.Accession);
            cartGrid.ClearSelection();
            cartHint.Visible=cart.Count==0;
            cartGrid.Visible=cart.Count>0;
            UpdateAction(cart.Count,eligible);
        }

        private void CommitCart()
        {
            if(borrower==null || terms==null || cart.Count==0)return;
            var due=terms.Today.AddDays(terms.Days);
            if(!Review("Check out",cart.ToArray(),"Due "+due.ToString("dd MMM yyyy")))return;
            var issued=App.Circulation.IssueCart(borrower.MemberId,cart.Select(c=>c.Accession).ToArray(),due);
            ClearDesk();
            Receipt("Checkout complete",issued.ToArray(),"Due "+due.ToString("dd MMM yyyy"),true);
        }
    }
}
