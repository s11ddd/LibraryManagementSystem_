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
        private Button activeTab, process, clearDesk;
        private readonly Panel booksCard=new Panel(), borrowerCard=new Panel(), loansCard=new Panel();
        private readonly Panel tabLine=new Panel {BackColor=Cream};
        private FineCharge deskCharge;
        private List<MemberDetails> directory=new List<MemberDetails>();
        private CirculationService.Terms terms;
        private MemberDetails borrower;
        private bool resetting;
        private bool DeskDirty => cart.Count>0 || marked.Count>0;
        private bool DeskReady => App.Auth.Current!=null && App.Auth.Current.MemberId==0;

        private void InitializeDesk()
        {
            SuspendLayout();
            workspace.Visible=false;
            Controls.Add(tabs);
            Controls.Add(tabLine);
            tabs.BackColor=Color.Transparent;
            InitializeQueue();
            foreach (Button b in tabs.Controls)
            {
                b.FlatAppearance.MouseOverBackColor=Wine;
                b.FlatAppearance.MouseDownBackColor=Wine;
                b.ForeColor=Cream;
                RoundedCorners.Apply(b,6);
                if(b!=reservationsTab) b.Click+=(s,e)=>SwitchDesk(b);
            }
            foreach (var panel in new[]{booksCard,borrowerCard,loansCard})
            {
                panel.BackColor=Cream;
                Controls.Add(panel);
                RoundedCorners.Apply(panel,12);
            }
            Notices.Attach(bell);
            clearDesk=Btn("Clear",()=>{
                if(!DeskDirty || ConfirmClear()) ClearDesk();
            });
            process=Btn("Check out",ProcessSelection,true);
            process.Name="processSelection";
            process.MinimumSize=new Size(96,40);
            clearDesk.MinimumSize=new Size(64,40);
            process.Padding=clearDesk.Padding=new Padding(6,0,6,0);
            Controls.Add(clearDesk);
            Controls.Add(process);
            process.SizeChanged+=(s,e)=>ArrangeDesk();
            InitializeCart();
            InitializeLoans();
            AutoScroll=true;
            foreach (var b in new[]{checkout,returns,renew,reservationsTab})
            {
                b.AccessibleName=b.Text;
                b.MinimumSize=new Size(b.MinimumSize.Width,40);
            }
            SizeChanged+=(s,e)=>ArrangeDesk();
            VisibleChanged+=(s,e)=>{
                if (!Visible || !DeskReady || DeskDirty) return;
                ClearDesk();
            };
            SwitchDesk(checkout);
            ResumeLayout(true);
            ArrangeDesk();
        }

        private bool ConfirmClear() => Ask(this,"Clear selection?",
            activeTab==checkout?"Remove the books from the borrowing cart?":"Discard the current loan selection?","Clear");

        private bool SwitchDesk(Button next)
        {
            if(next==activeTab)return true;
            if(DeskDirty && !ConfirmClear())return false;
            activeTab=next;
            foreach(Button b in tabs.Controls) b.BackColor=b==next?Wine:Color.Transparent;
            borrowerCard.Visible=booksCard.Visible=next==checkout;
            loansCard.Visible=next==returns || next==renew;
            var actionBounds=Rectangle.Union(clearDesk.Bounds,process.Bounds);
            process.Visible=clearDesk.Visible=next!=reservationsTab;
            // Repaint the parent-drawn button rims along with the hidden controls.
            Invalidate(actionBounds);
            queueView.Visible=next==reservationsTab;
            ClearDesk();
            ArrangeDesk();
            return true;
        }

        private void ClearDesk()
        {
            resetting=true;
            try
            {
                cart.Clear();
                marked.Clear();
                borrower=null;
                terms=null;
                suggestions.Hide();
                matches.Items.Clear();
                borrowerId.Clear();
                copySearch.Clear();
                loanSearch.Clear();
                directory=DeskReady && activeTab!=reservationsTab ? App.Member.Members() : new List<MemberDetails>();
                if(activeTab==checkout)
                {
                    LoadStock();
                    FillStock();
                    ShowCart();
                }
                else if(activeTab!=reservationsTab) LoadMemberLoans();
            }
            finally { resetting=false; }
        }

        private bool arrangingDesk;
        private void ArrangeDesk()
        {
            if(arrangingDesk || activeTab==null || ClientSize.Width<100 || IsDisposed)return;
            arrangingDesk=true;
            try
            {
                AutoScrollPosition=Point.Empty;
                int left=ClientSize.Width<720?18:34, w=Math.Max(530,ClientSize.Width-2*left);
                bool tall=ClientSize.Height>=795;
                int lineTop=tall?124:96;
                heading.Location=new Point(left-2,tall?45:28);
                bell.Top=heading.Top+6;
                tabs.Location=new Point(left+8,lineTop);
                tabLine.SetBounds(left,lineTop+tabs.PreferredSize.Height+9,tabs.PreferredSize.Width+16,2);
                int actionTop=activeTab!=reservationsTab && w<tabs.PreferredSize.Width+process.Width+clearDesk.Width+42?tabLine.Bottom+8:lineTop;
                process.Location=new Point(left+w-process.Width,actionTop);
                clearDesk.Location=new Point(process.Left-clearDesk.Width-10,actionTop);
                int y=Math.Max(tabLine.Bottom+12,actionTop+process.Height+10);
                int h=Math.Max(activeTab==checkout?425:365,ClientSize.Height-y-(ClientSize.Height<680?16:tall?50:28));
                int gap=w<750?12:17;
                int l=(w-gap)*57/100;
                booksCard.SetBounds(left,y,l,h);
                borrowerCard.SetBounds(left+l+gap,y,w-gap-l,h);
                loansCard.SetBounds(left,y,w,h);
                queueView.SetBounds(left,y,w,h);
                ArrangeCart();
                ArrangeLoans();
            }
            finally { arrangingDesk=false; }
        }

        private static string CountBooks(int n) => n+(n==1?" book":" books");
        private void UpdateAction(int count,bool allowed)
        {
            string verb=activeTab==checkout?"Check out":activeTab==returns?"Return":"Renew";
            process.Text=count==0 ? verb : verb+" "+CountBooks(count);
            process.Enabled=count>0 && allowed;
            process.BackColor=process.Enabled ? Wine : Color.FromArgb(232,218,210);
            ArrangeDesk();
        }

        private void ProcessSelection()
        {
            if(activeTab==checkout) CommitCart();
            else if(activeTab==renew || activeTab==returns) CommitLoans();
        }

        private static void RowClick(DataGridView grid,Action<int> click,int column=-1)
        {
            grid.CellClick+=(s,e)=>{if(e.RowIndex>=0 && (column<0 || e.ColumnIndex==column))click(e.RowIndex);};
            grid.KeyDown+=(s,e)=>{
                if(e.KeyCode!=Keys.Enter && e.KeyCode!=Keys.Space)return;
                e.SuppressKeyPress=true;
                if(grid.CurrentRow!=null)click(grid.CurrentRow.Index);
            };
        }

        private static void Actions(DataGridView g,string text,int width)
        {
            g.Columns.Add(new DataGridViewButtonColumn {HeaderText="",Text=text,UseColumnTextForButtonValue=true,
                Width=width,MinimumWidth=width,AutoSizeMode=DataGridViewAutoSizeColumnMode.None,FlatStyle=FlatStyle.Flat,
                DefaultCellStyle=new DataGridViewCellStyle {BackColor=Cream,ForeColor=Wine,SelectionForeColor=Wine,
                    SelectionBackColor=Cream,Font=Face(12,true),Padding=new Padding(2,9,2,9)}});
            g.CellPainting+=(s,e)=>{
                if(e.RowIndex<0 || e.ColumnIndex!=g.ColumnCount-1)return;
                e.PaintBackground(e.CellBounds,false);
                var rect=e.CellBounds;
                rect.Inflate(-2,0);
                rect.Y+=(rect.Height-28)/2;
                rect.Height=28;
                using(var path=new System.Drawing.Drawing2D.GraphicsPath())
                using(var brush=new SolidBrush(Sand))
                {
                    path.AddArc(rect.Left,rect.Top,12,12,180,90);
                    path.AddArc(rect.Right-12,rect.Top,12,12,270,90);
                    path.AddArc(rect.Right-12,rect.Bottom-12,12,12,0,90);
                    path.AddArc(rect.Left,rect.Bottom-12,12,12,90,90);
                    path.CloseFigure();
                    e.Graphics.FillPath(brush,path);
                }
                TextRenderer.DrawText(e.Graphics,text,e.CellStyle.Font,rect,Wine,
                    TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
                e.Handled=true;
            };
            g.CellMouseEnter+=(s,e)=>g.Cursor=e.RowIndex>=0 && e.ColumnIndex==g.ColumnCount-1?Cursors.Hand:Cursors.Default;
        }
    }
}
