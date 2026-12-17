using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Circulation
    {
        private Button reservationsTab;
        private UserControl queueView;
        private DataGridView queues;
        private Label queueHint;

        private void InitializeQueue()
        {
            reservationsTab=Btn("Reservations",()=>SwitchDesk(reservationsTab));
            reservationsTab.Name="reservationsTab";
            reservationsTab.Margin=renew.Margin;
            reservationsTab.Font=renew.Font;
            reservationsTab.Padding=renew.Padding;
            reservationsTab.MinimumSize=new Size(118,35);
            reservationsTab.BackColor=Color.Transparent;
            tabs.Controls.Add(reservationsTab);
            queueView=new UserControl {Name="queueView", Visible=false, BackColor=Cream};
            Controls.Add(queueView);
            RoundedCorners.Apply(queueView,12);
            var title=Caption("Reservations by title",20,true);
            title.SetBounds(0,0,350,32);
            queueHint=Caption("Select a title to see who is next or process a pickup.");
            queueHint.SetBounds(0,34,queueView.Width,32);
            queues=Grid("Book title","In queue","Next borrower","Status");
            queues.Name="reservationQueues";
            queues.Columns[0].FillWeight=185;
            queues.Columns[1].FillWeight=68;
            queues.Columns[2].FillWeight=125;
            queues.Columns[3].FillWeight=120;
            ChevronColumn(queues);
            queues.SetBounds(0,80,queueView.Width,245);
            var note=Caption("Pickup by member policy",14,true);
            note.Name="pickupPolicy";
            note.BackColor=Sand;
            note.ForeColor=Wine;
            note.TextAlign=ContentAlignment.MiddleCenter;
            note.SetBounds(0,339,queueView.Width,34);
            foreach (Control item in new Control[]{title,queueHint,queues,note})
            {
                item.Anchor=AnchorStyles.Left|AnchorStyles.Top|AnchorStyles.Right;
                queueView.Controls.Add(item);
            }
            RoundedCorners.Apply(note,9);
            queueView.Resize+=(s,e)=>{
                int w=Math.Max(1,queueView.Width-48);
                int width=Math.Min(w,Math.Max(216,note.PreferredWidth+36));
                bool stacked=w<title.PreferredWidth+width+16;
                title.SetBounds(24,20,stacked?w:w-width-16,32);
                note.SetBounds(stacked?24:24+w-width,stacked?58:24,width,40);
                queueHint.SetBounds(24,stacked?104:60,w,32);
                int top=queueHint.Bottom+10;
                queues.SetBounds(24,top,w,Math.Max(100,queueView.Height-top-24));
            };
            queues.CellClick+=(s,e)=>OpenQueue(e.RowIndex);
            queues.KeyDown+=(s,e)=>{
                if(e.KeyCode!=Keys.Enter)return;
                e.SuppressKeyPress=true;
                OpenQueue(queues.CurrentCell?.RowIndex??-1);
            };
            var timer=new Timer{Interval=30000};
            timer.Tick+=(s,e)=>{if(queueView.Visible && FindForm()?.Enabled==true) RefreshQueue();};
            queueView.VisibleChanged+=(s,e)=>{
                timer.Enabled=queueView.Visible;
                if(queueView.Visible && App.Auth.Current!=null) RefreshQueue();
            };
            queueView.Disposed+=(s,e)=>timer.Dispose();
        }

        private void RefreshQueue()
        {
            var list=App.Circulation.ReservationQueue();
            var scroll=queues.FirstDisplayedScrollingRowIndex;
            queues.Rows.Clear();
            foreach (var group in list.AsEnumerable().GroupBy(r=>(int)r["title_id"]))
            {
                var first=group.OrderBy(r=>r.IsNull("pickup_by")).First();
                int index=queues.Rows.Add(first["title"]+"\n"+first["author"],group.Count(),first["full_name"],first["status"]);
                queues.Rows[index].Tag=group.Key;
            }
            queueHint.Text=queues.Rows.Count==0 ? "No active reservations." : "Select a title to see who is next or process a pickup.";
            if(scroll>0 && scroll<queues.Rows.Count) queues.FirstDisplayedScrollingRowIndex=scroll;
            queues.ClearSelection();
        }

        private void OpenQueue(int index)
        {
            if(index<0 || index>=queues.Rows.Count)return;
            int id=(int)queues.Rows[index].Tag;
            var holds=App.Circulation.ReservationQueue().AsEnumerable().Where(r=>(int)r["title_id"]==id)
                .OrderBy(r=>r.IsNull("pickup_by")).ToList();
            if(holds.Count==0){ RefreshQueue(); return; }
            using(var popup=new Popup((string)holds[0]["title"],820,458))
            {
                popup.Body.Heading("Reservation queue");
                var grid=popup.Body.Add(Grid("School ID","Name","Status","Pickup by"));
                grid.Columns[2].FillWeight=135;
                grid.Columns[3].FillWeight=155;
                foreach(var hold in holds)
                    grid.Rows.Add(hold["card_number"],hold["full_name"],hold["status"],
                        hold.IsNull("pickup_by")?"—":((DateTime)hold["pickup_by"]).ToString("dd MMM yyyy, h:mm tt"));
                var info=popup.Body.Add(Caption(""),38);
                var pickup=Btn("Process pickup",()=>{
                    int row=grid.CurrentCell?.RowIndex??-1;
                    if(row<0 || holds[row].IsNull("pickup_by"))return;
                    var h=holds[row];
                    var card=(string)h["card_number"];
                    var copy=(string)h["accession"];
                    int reservation=(int)h["reservation_id"];
                    var loan=App.Circulation.Checkout(card,copy,false,reservation);
                    if(!Ask(popup,"Confirm pickup?",loan.Title+" · "+copy+"\n"+h["full_name"]+" · "+card+
                        "\nDue "+loan.Due.ToString("dd MMM yyyy"),"Confirm checkout"))return;
                    App.Circulation.Checkout(card,copy,true,reservation);
                    popup.DialogResult=DialogResult.OK;
                },true);
                var footer=Buttons(pickup);
                footer.FlowDirection=FlowDirection.RightToLeft;
                popup.Body.Add(footer,44);
                void Selection()
                {
                    var row=grid.CurrentCell?.RowIndex??-1;
                    bool ready=row>=0 && !holds[row].IsNull("pickup_by");
                    pickup.Visible=ready;
                    info.Text=ready ? "Held for "+holds[row]["full_name"]+"   ·   "+holds[row]["accession"] :
                        "Waiting for an available copy.";
                }
                grid.CurrentCellChanged+=(s,e)=>Selection();
                grid.CurrentCell=grid.Rows[0].Cells[0];
                Selection();
                popup.ShowOver(this);
                RefreshQueue();
                if(popup.DialogResult==DialogResult.OK)queueHint.Text="Pickup confirmed. The copy is now on loan.";
            }
        }
    }
}
