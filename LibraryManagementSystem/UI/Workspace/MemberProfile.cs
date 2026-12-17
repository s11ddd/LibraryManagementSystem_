using System;
using System.Linq;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Member
    {
        private bool EditProfile(Control owner)
        {
            var view = new MemberPanels.EditMemberView();
            view.UseDialogActions();
            view.Display(selected);
            var snapshot = new EditSnapshot();
            snapshot.Capture(view);
            Popup dialog = null;
            void Save()
            {
                if (!snapshot.HasChanges) { dialog.Close(); return; }
                if (SaveChanges(dialog, view)) dialog.DialogResult = DialogResult.OK;
            }
            using (dialog = new Popup("Edit member", 850, 540, Btn("Save changes", Save, true)))
            {
                dialog.Body.Add(view, 374);
                dialog.FormClosing += (sender, e) => {
                    if (dialog.DialogResult != DialogResult.OK && snapshot.HasChanges)
                        e.Cancel = !Ask(dialog, "Discard member changes", "Discard your changes to this member?", "Discard changes");
                };
                dialog.ShowOver(owner);
                return dialog.DialogResult == DialogResult.OK;
            }
        }

        private static string ProfileDate(string date) =>
            DateTime.TryParseExact(date,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var value)
                ? value.ToString("dd MMM yyyy",CultureInfo.InvariantCulture) : date;

        private static readonly Color ProfileMuted=Color.FromArgb(121,92,98);

        private static void ProfileHeader(Popup dialog,MemberDetails member)
        {
            var header=dialog.Header;
            var name=dialog.Heading;
            name.Dock=DockStyle.None;
            name.Font=Face(23,true);
            var status=Caption(member.Status,13,true);
            status.ForeColor=member.Status=="Active"?Green:Wine;
            var id=Caption("School ID "+member.MemberId+"   ·   "+member.MemberType,14);
            id.Name="profileIdentity";
            id.ForeColor=ProfileMuted;
            var rule=new Panel{BackColor=Color.FromArgb(237,217,206)};
            header.Controls.AddRange(new Control[]{status,id,rule});
            int width=dialog.ClientSize.Width;
            int available=width-110-status.PreferredWidth;
            name.AutoEllipsis=false;
            name.Text=WrapLongWords(member.FullName,name.Font,available);
            var size=name.GetPreferredSize(new Size(available,0));
            name.SetBounds(24,18,Math.Min(available,size.Width),Math.Max(34,size.Height+2));
            status.SetBounds(name.Right+10,name.Top,status.PreferredWidth,34);
            id.SetBounds(24,name.Bottom+6,width-90,Math.Max(24,id.PreferredHeight));
            header.Height=id.Bottom+18;
            header.Padding=new Padding(0,0,15,header.Height-70);
            rule.SetBounds(27,header.Height-1,width-54,1);
        }

        // Labels wrap at spaces, but a long email may have no break points.
        private static string WrapLongWords(string text,Font font,int width)
        {
            return System.Text.RegularExpressions.Regex.Replace(text,@"\S+",match=>{
                string word=match.Value;
                var lines=new System.Collections.Generic.List<string>();
                while(word.Length>1 && TextRenderer.MeasureText(word,font).Width>width)
                {
                    int end=1;
                    while(end<word.Length && TextRenderer.MeasureText(word.Substring(0,end+1),font).Width<=width)
                        end++;
                    lines.Add(word.Substring(0,end));
                    word=word.Substring(end);
                }
                lines.Add(word);
                return string.Join(Environment.NewLine,lines);
            });
        }

        private static Panel ProfileDetails(MemberDetails member,int remaining,int width)
        {
            var panel=new Panel{Width=width};
            int step=(width+16)/3;
            int y=16;
            int Field(string caption,string text,int column,int span=1)
            {
                int x=column*step;
                int w=column+span==3?width-x:step*span-16;
                var label=Caption(caption,13,true);
                label.ForeColor=ProfileMuted;
                label.SetBounds(x,y,w,Math.Max(20,label.PreferredHeight));
                var value=Caption("",15);
                value.Name="profile"+caption.Replace(" ","");
                value.AutoEllipsis=false;
                value.Text=WrapLongWords(string.IsNullOrWhiteSpace(text)?"—":text,value.Font,w-4);
                int height=value.GetPreferredSize(new Size(w,0)).Height;
                value.SetBounds(x,label.Bottom+4,w,Math.Max(23,height+2));
                panel.Controls.AddRange(new Control[]{label,value});
                return value.Bottom;
            }
            y=Math.Max(Field("Email",member.Email,0,2),Field("Contact number",member.ContactNumber,2))+14;
            y=Field("Address",member.Address,0,3)+14;
            int registered=Field("Registration date",ProfileDate(member.Registered),0);
            int expires=Field("Expiration date",ProfileDate(member.Expires),1);
            int limit=Field("Remaining limit",remaining+(remaining==1?" book":" books"),2);
            panel.Height=Math.Max(Math.Max(registered,expires),limit)+9;
            return panel;
        }

        private static Panel ProfileTotals(MemberDetails member,int count,int limit)
        {
            var panel=new Panel();
            void Card(string label,string value)
            {
                var card=new Panel{BackColor=Sand,Padding=new Padding(14,9,10,9)};
                var key=Caption(label,13,true);
                key.ForeColor=ProfileMuted;
                key.Dock=DockStyle.Top;
                key.Height=24;
                var number=Caption(value,23,true);
                number.Dock=DockStyle.Fill;
                card.Controls.Add(number);
                card.Controls.Add(key);
                panel.Controls.Add(card);
                RoundedCorners.Apply(card,11);
            }
            Card("Books on loan",count+" / "+limit);
            Card("Overdue",member.OverdueLoans.Count.ToString());
            Card("Outstanding fines","PHP "+member.Outstanding.ToString("N2",CultureInfo.InvariantCulture));
            panel.SizeChanged+=(s,e)=>{
                int step=(panel.Width+16)/3;
                for(int i=0;i<3;i++)panel.Controls[i].SetBounds(i*step,0,i==2?panel.Width-2*step:step-16,panel.Height);
            };
            return panel;
        }

        private void ShowProfile(MemberDetails member)
        {
            selected=member;
            int limit=Services.App.Member.LoanLimit(member.MemberType);
            var open=member.BorrowingHistory.Where(l=>l.DueDate.EndsWith("(open)")).ToList();
            bool history=false;
            using (var dialog=new Popup(member.FullName,860,766))
            {
                ProfileHeader(dialog,member);
                var body=dialog.Body;
                body.Padding=new Padding(27,0,27,15);
                int width=dialog.ClientSize.Width-body.Padding.Horizontal;
                var details=ProfileDetails(member,Math.Max(0,limit-open.Count),width);
                body.Add(details,details.Height);
                body.Add(ProfileTotals(member,open.Count,limit),79);
                var title=body.Add(Caption("Currently borrowed books",19,true),42);
                title.Padding=new Padding(0,12,0,0);
                var grid=body.Add(Grid("Book title","Accession","Borrowed","Due date","Status"));
                grid.Name="profileLoans";
                grid.MinimumSize=new Size(0,104);
                grid.TabStop=false;
                grid.CellPainting+=(s,e)=>{
                    if(e.RowIndex<0)return;
                    e.Paint(e.CellBounds,e.PaintParts & ~(DataGridViewPaintParts.Focus | DataGridViewPaintParts.SelectionBackground));
                    e.Handled=true;
                };
                grid.DefaultCellStyle.Font=Face(14);
                grid.Columns[0].DefaultCellStyle.Font=Face(13,true);
                grid.Columns[0].FillWeight=166;
                grid.Columns[4].DefaultCellStyle.Font=Face(13,true);
                grid.RowTemplate.MinimumHeight=57;
                grid.ColumnHeadersDefaultCellStyle.Font=Face(13,true);
                grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(10,8,4,8);
                grid.DefaultCellStyle.Padding=new Padding(15,9,4,9);
                grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight=38;
                grid.CellFormatting+=(s,e)=>{
                    if(e.RowIndex>=0 && e.ColumnIndex==4)
                        e.CellStyle.SelectionForeColor=e.CellStyle.ForeColor=(string)e.Value=="Overdue"?Wine:Green;
                };
                grid.Paint+=(s,e)=>{
                    if(grid.RowCount!=0)return;
                    var area=grid.ClientRectangle;
                    area.Y=grid.ColumnHeadersHeight;
                    area.Height=Math.Min(74,grid.Height-area.Y);
                    TextRenderer.DrawText(e.Graphics,history?"No borrowing history yet.":"No books currently on loan.",
                        grid.DefaultCellStyle.Font,area,ProfileMuted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
                };
                void Fill()
                {
                    grid.Columns[3].HeaderText=history?"Returned":"Due date";
                    grid.Rows.Clear();
                    foreach(var loan in member.BorrowingHistory.Where(l=>history!=open.Contains(l)))
                        grid.Rows.Add(loan.Title,loan.Accession,ProfileDate(loan.CheckedOut),
                            ProfileDate(history?loan.Returned:loan.DueDate.Split(' ')[0]),
                            history?"Returned":member.OverdueLoans.Contains(loan)?"Overdue":"On loan");
                    grid.ClearSelection();
                    grid.Invalidate();
                }
                Fill();
                Button toggle=null;
                toggle=Btn("Borrowing history",()=>{
                    history=!history;
                    title.Text=history?"Borrowing history":"Currently borrowed books";
                    toggle.Text=history?"Current loans":"Borrowing history";
                    Fill();
                },true);
                var edit = Btn("Edit member", () => {
                    if (!EditProfile(dialog)) return;
                    dialog.Close();
                    SetMembers(service.Members());
                });
                edit.Font=toggle.Font=Face(14,true);
                edit.MinimumSize=new Size(135,40);
                toggle.MinimumSize=new Size(183,40);
                edit.Margin=new Padding(0,0,11,0);
                toggle.Margin=Padding.Empty;
                var actions=Buttons(toggle,edit);
                actions.FlowDirection=FlowDirection.RightToLeft;
                actions.AutoSize=false;
                body.Add(actions,40);
                dialog.ShowOver(this);
            }
        }
    }
}
