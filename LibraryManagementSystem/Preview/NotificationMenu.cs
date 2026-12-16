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
    public partial class MyAccount
    {
        internal void OpenNotice(NoticeTarget target)
        {
            if(target==NoticeTarget.Reservations){RefreshReservations();ShowPanel(reservations,"My reservations");}
            else if(target==NoticeTarget.Fines){RefreshAccount();ShowPanel(fines,"My fines");}
            else OpenCurrentLoans();
        }
    }
    public partial class Circulation
    {
        internal void OpenReservations()
        {
            if(SwitchDesk(reservationsTab))RefreshQueue();
        }
    }
}

namespace LibraryManagementSystem.UI
{
    internal sealed class NotificationMenu : ToolStripDropDown
    {
        private static readonly Bitmap Dot=Icon("Unread");
        private static readonly Color Muted=Color.FromArgb(121,92,96),LineColor=Color.FromArgb(235,219,210);
        private readonly List<Notice> items;
        private readonly Panel list;
        private readonly Button mark;
        private readonly Control bell;
        private event Action AllRead;

        internal static void Attach(Control bell)
        {
            bool unread=false;
            NotificationMenu menu=null;
            var check=new Timer{Interval=30000};
            void RefreshBadge()
            {
                bool next=false;
                if(bell.Visible && App.Auth.Current!=null && !App.Auth.Current.Temporary)
                {
                    try { next=App.Circulation.Notifications().Any(n=>n.Unread); }
                    catch(LibraryException){ next=false; }
                }
                if(next!=unread){unread=next;bell.Invalidate();}
            }
            bell.Paint+=(s,e)=>{if(unread)e.Graphics.DrawImage(Dot,bell.Width-12,0,12,12);};
            check.Tick+=(s,e)=>RefreshBadge();
            bell.VisibleChanged+=(s,e)=>{
                check.Enabled=bell.Visible;
                if(bell.Visible)RefreshBadge();
                else menu?.Close();
            };
            bell.Disposed+=(s,e)=>{check.Dispose();menu?.Dispose();};
            bell.Click+=(s,e)=>{
                if(App.Auth.Current==null || menu!=null)return;
                menu=new NotificationMenu(bell,App.Circulation.Notifications());
                menu.AllRead+=()=>{unread=false;bell.Invalidate();};
                menu.Closed+=(sender,args)=>{
                    var closed=menu;
                    menu=null;
                    if(bell.IsHandleCreated)bell.BeginInvoke(new Action(()=>{closed.Dispose();if(!bell.IsDisposed)RefreshBadge();}));
                    else closed.Dispose();
                };
                var owner=bell.FindForm();
                var bounds=owner.RectangleToScreen(owner.ClientRectangle);
                var anchor=bell.PointToScreen(new Point(bell.Width,bell.Height));
                int x=Math.Max(bounds.Left+8,Math.Min(bounds.Right-24,anchor.X+30)-menu.Width);
                menu.Show(new Point(x,Math.Min(anchor.Y+12,bounds.Bottom-menu.Height-8)));
            };
        }

        internal NotificationMenu(Control source,List<Notice> notifications)
        {
            bell=source;
            items=notifications;
            AutoSize=false;
            Padding=Margin=Padding.Empty;
            BackColor=Cream;
            var area=source.FindForm().ClientSize;
            Size=new Size(Math.Min(510,Math.Max(320,area.Width-36)),Math.Min(600,Math.Max(220,area.Height-140)));
            var card=new Panel{Size=Size,BackColor=Cream,Margin=Padding.Empty,Name="notificationCard"};
            var title=Caption("Notifications",20,true);
            title.AutoEllipsis=false;
            mark=Btn("Mark all as read",MarkAll);
            mark.AutoSize=false;
            mark.Padding=Padding.Empty;
            mark.BackColor=Cream;

            var close=new Button{AccessibleName="Close",Name="close",FlatStyle=FlatStyle.Flat,Image=CloseImage,Cursor=Cursors.Hand};
            close.FlatAppearance.BorderSize=0;

            close.Click+=(s,e)=>Close();
            list=new Panel{AutoScroll=true,BackColor=Cream,Name="noticeList"};
            var divider=new Panel{BackColor=LineColor};
            card.Controls.AddRange(new Control[]{title,mark,close,divider});
            var viewport=new Panel();
            card.Controls.Add(viewport);
            list.Dock=DockStyle.Fill;
            viewport.Controls.Add(list);
            void LayoutHeader()
            {
                int actionWidth=TextRenderer.MeasureText(mark.Text,mark.Font).Width+26;
                int headingWidth=title.GetPreferredSize(Size.Empty).Width;
                bool stack=headingWidth+actionWidth+100>card.Width;
                int height=Math.Max(72,title.Font.Height+38)+(stack?42:0);
                close.SetBounds(card.Width-56,(height-(stack?42:0)-40)/2,40,40);
                mark.SetBounds(stack?10:close.Left-actionWidth-6,stack?height-50:(height-44)/2,actionWidth,44);
                title.SetBounds(22,0,(stack?close.Left:mark.Left)-26,height-(stack?42:0));
                divider.SetBounds(0,height,card.Width,1);
                viewport.SetBounds(1,height+1,card.Width-2,card.Height-height-2);
            }
            title.FontChanged+=(s,e)=>LayoutHeader();
            mark.FontChanged+=(s,e)=>LayoutHeader();
            card.SizeChanged+=(s,e)=>LayoutHeader();
            LayoutHeader();
            Items.Add(new ToolStripControlHost(card){AutoSize=false,Size=Size,Margin=Padding.Empty,Padding=Padding.Empty});
            RoundedCorners.ApplyInputShape(this);
            FillList();
            Opened+=(s,e)=>list.AutoScrollPosition=Point.Empty;
        }

        private void FillList()
        {
            mark.Enabled=items.Any(n=>n.Unread);
            if(items.Count==0){
                var empty=Caption("No notifications",15);
                empty.ForeColor=Muted;
                empty.TextAlign=ContentAlignment.MiddleCenter;
                empty.Dock=DockStyle.Fill;
                list.Controls.Add(empty);
                return;
            }
            var layouts=new List<Func<int,int,int>>();
            foreach(var item in items)
            {
                var row=new Panel{BackColor=item.Unread?Color.FromArgb(249,239,232):Cream,
                    Cursor=Cursors.Hand,Tag=item,AccessibleName=item.Title,TabStop=true};
                var dot=new PictureBox{Image=Dot,SizeMode=PictureBoxSizeMode.Zoom,Visible=item.Unread,BackColor=Color.Transparent};
                var title=Caption(item.Title,15,true);
                var time=Caption(item.When.ToString(item.When.TimeOfDay==TimeSpan.Zero?"d MMM":"d MMM · h:mm tt"),12);
                time.ForeColor=Muted;
                time.TextAlign=ContentAlignment.MiddleRight;
                var body=Caption(item.Message,14);
                body.ForeColor=Muted;
                body.TextAlign=ContentAlignment.TopLeft;
                var line=new Panel{BackColor=LineColor};
                row.Controls.AddRange(new Control[]{dot,title,time,body,line});
                layouts.Add((width,top)=>{
                    int available=width-64;
                    int stamp=time.GetPreferredSize(Size.Empty).Width+4;
                    bool stack=title.GetPreferredSize(Size.Empty).Width+stamp+16>available;
                    int titleHeight=title.Font.Height+6;
                    dot.SetBounds(17,17+(titleHeight-12)/2,12,12);
                    title.SetBounds(42,17,stack?available:available-stamp-12,titleHeight);
                    time.TextAlign=stack?ContentAlignment.MiddleLeft:ContentAlignment.MiddleRight;
                    time.SetBounds(stack?42:width-22-stamp,stack?title.Bottom:17,stamp,stack?time.Font.Height+4:titleHeight);
                    int h=body.GetPreferredSize(new Size(available,0)).Height;
                    body.SetBounds(42,time.Bottom+6,available,h+4);
                    row.SetBounds(0,top,width,Math.Max(98,body.Bottom+17));
                    line.SetBounds(18,row.Height-1,width-36,1);
                    return row.Height;
                });
                title.FontChanged+=(s,e)=>ArrangeRows();
                time.FontChanged+=(s,e)=>ArrangeRows();
                body.FontChanged+=(s,e)=>ArrangeRows();
                void Follow()
                {
                    var owner=bell.FindForm() as MainForm;
                    App.Circulation.MarkRead(new[]{item});
                    Close();
                    owner?.OpenNotice(item.Target);
                }
                foreach(Control part in row.Controls)part.Click+=(s,e)=>Follow();
                row.Click+=(s,e)=>Follow();
                row.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter)Follow();};
                list.Controls.Add(row);
            }
            void ArrangeRows()
            {
                list.SuspendLayout();
                list.AutoScrollPosition=Point.Empty;
                int width=list.Width;
                int total=0;
                foreach(var layout in layouts)total+=layout(width,total);
                if(total>list.Height){
                    total=0;
                    foreach(var layout in layouts)total+=layout(width-SystemInformation.VerticalScrollBarWidth,total);
                }
                list.ResumeLayout(true);
            }
            list.SizeChanged+=(s,e)=>ArrangeRows();
            ArrangeRows();
        }

        private void MarkAll()
        {
            App.Circulation.MarkRead(items);
            foreach(Panel row in list.Controls.OfType<Panel>()){
                row.BackColor=Cream;
                row.Controls.OfType<PictureBox>().Single().Visible=false;
            }
            foreach(var item in items)item.Unread=false;
            mark.Enabled=false;
            AllRead?.Invoke();
        }
    }
}