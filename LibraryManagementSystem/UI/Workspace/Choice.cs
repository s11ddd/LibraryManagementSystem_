using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    // Keep ComboBox bindings and editable text, but display the choices in a field-width popup.
    internal sealed class Choice : ComboBox
    {
        private const int ShowDropdown = 0x14F, GetDroppedState = 0x157, LeftDown = 0x201, LeftDoubleClick = 0x203;
        private ChoiceMenu menu;
        private bool closingOnField;
        private bool Open => menu != null && menu.Visible;

        protected override void OnParentChanged(EventArgs e)
        {
            DetachBox();
            base.OnParentChanged(e);
            box = Parent as Panel;
            if (box == null) return;
            box.MouseDown += OpenFromPadding;
            box.Paint += PaintOutline;
        }

        private void DetachBox()
        {
            if (box == null) return;
            box.MouseDown -= OpenFromPadding;
            box.Paint -= PaintOutline;
            box=null;
        }

        private void PaintOutline(object sender, PaintEventArgs e)
        {
            if (Visible && (Open || ContainsFocus))
                RoundedCorners.DrawInputOutline(box,e.Graphics,Surface.Wine);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            box?.Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            box?.Invalidate();
        }

        private Panel box;
        private void OpenFromPadding(object sender, MouseEventArgs e)
        {
            if (e.Button==MouseButtons.Left && Visible && Enabled) HandlePress(e.Clicks>1);
        }

        private void HandlePress(bool doubleClick)
        {
            // The ToolStrip may already have dismissed itself on the second press.
            // Never forward that press to the native ComboBox or reopen the menu.
            if (!doubleClick) Toggle();
            else if (Open) menu.Close();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == GetDroppedState)
            {
                m.Result = Open ? new IntPtr(1) : IntPtr.Zero;
                return;
            }
            if (m.Msg == ShowDropdown)
            {
                if (m.WParam == IntPtr.Zero) menu?.Close();
                else if (!Open) Toggle();
                return;
            }
            if ((m.Msg == LeftDown || m.Msg == LeftDoubleClick) && (DropDownStyle == ComboBoxStyle.DropDownList ||
                (m.LParam.ToInt64() & 0xffff) >= Width-24))
            {
                HandlePress(m.Msg == LeftDoubleClick);
                return;
            }
            base.WndProc(ref m);
            if ((m.Msg!=15 && m.Msg!=792 && m.Msg!=791) || !IsHandleCreated) return;
            using (var g=m.Msg==15 || m.WParam==IntPtr.Zero ? CreateGraphics() : Graphics.FromHdc(m.WParam))
            using (var fill=new SolidBrush(BackColor))
            {
                if (DropDownStyle==ComboBoxStyle.DropDownList)
                {
                    g.FillRectangle(fill,ClientRectangle);
                    TextRenderer.DrawText(g,Text,Font,new Rectangle(0,0,Math.Max(1,Width-24),Height),
                        Enabled?ForeColor:SystemColors.GrayText,ChoiceMenu.TextFlags);
                }
                g.FillRectangle(fill,Width-22,0,22,Height);
                g.TranslateTransform(Width-11,Height/2f);
                if (Open) g.RotateTransform(180);
                g.DrawImage(Surface.Arrow,-15,-15,30,30);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys key)
        {
            if (key==Keys.F4 || key==(Keys.Alt|Keys.Down) ||
                (key==Keys.Space && DropDownStyle==ComboBoxStyle.DropDownList))
            {
                Toggle();
                return true;
            }
            return base.ProcessCmdKey(ref msg,key);
        }

        private void Toggle()
        {
            if (closingOnField || Items.Count==0 || !Enabled || !Visible) return;
            if (Open) { menu.Close(); return; }
            Focus();
            if (DropDownStyle==ComboBoxStyle.DropDown) SelectionLength=0;
            if (menu==null) menu=new ChoiceMenu(this);
            OnDropDown(EventArgs.Empty);
            menu.Display((Control)box ?? this);
            RefreshField();
        }

        private void RefreshField()
        {
            Invalidate();
            box?.Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DetachBox();
                menu?.Dispose();
                menu=null;
            }
            base.Dispose(disposing);
        }

        private sealed class ChoiceMenu : ToolStripDropDown
        {
            internal const TextFormatFlags TextFlags=TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            private readonly Choice field;
            private readonly ListBox list;
            private readonly ToolStripControlHost host;
            private static readonly Color Paper=Color.FromArgb(255,253,251);

            internal ChoiceMenu(Choice field)
            {
                this.field=field;
                AutoSize=false;
                Padding=new Padding(1);
                BackColor=Paper;
                DropShadowEnabled=true;
                list=new ListBox {
                    BorderStyle=BorderStyle.None,IntegralHeight=false,BackColor=Paper,
                    DrawMode=DrawMode.OwnerDrawFixed,Margin=Padding.Empty,Cursor=Cursors.Hand,
                    AccessibleName=field.AccessibleName
                };
                list.DrawItem+=DrawRow;
                list.MouseMove+=(s,e)=>{
                    int index=list.IndexFromPoint(e.Location);
                    if (index>=0 && index!=list.SelectedIndex) list.SelectedIndex=index;
                };
                list.KeyDown+=(s,e)=>{
                    if (e.KeyCode!=Keys.Enter && e.KeyCode!=Keys.Escape) return;
                    e.SuppressKeyPress=true;
                    if (e.KeyCode==Keys.Enter) Commit(list.SelectedIndex<0?field.SelectedIndex:list.SelectedIndex);
                    else Close();
                };
                list.MouseClick+=(s,e)=>{
                    if (e.Button==MouseButtons.Left) Commit(list.IndexFromPoint(e.Location));
                };
                host=new ToolStripControlHost(list){AutoSize=false,Margin=Padding.Empty,Padding=Padding.Empty};
                Items.Add(host);
            }

            internal void Display(Control anchor)
            {
                list.Font=field.Font;
                list.ItemHeight=Math.Max(42,field.Font.Height+16);
                list.BeginUpdate();
                list.Items.Clear();
                foreach (var item in field.Items) list.Items.Add(field.GetItemText(item));
                list.SelectedIndex=-1;
                list.EndUpdate();
                var bounds=anchor.RectangleToScreen(anchor.ClientRectangle);
                var area=Screen.FromRectangle(bounds).WorkingArea;
                int below=area.Bottom-bounds.Bottom-6, above=bounds.Top-area.Top-6;
                int rows=Math.Min(field.MaxDropDownItems,list.Items.Count);
                bool up=below<rows*list.ItemHeight+2 && above>below;
                rows=Math.Min(rows,Math.Max(1,((up?above:below)-2)/list.ItemHeight));
                Size=new Size(Math.Min(bounds.Width,area.Width),rows*list.ItemHeight+2);
                host.Size=new Size(Width-2,Height-2);
                RoundedCorners.ApplyInputShape(this);
                Show(new Point(Math.Max(area.Left,Math.Min(bounds.Left,area.Right-Width)),
                    up?bounds.Top-Height-5:bounds.Bottom+5));
                list.TopIndex=Math.Max(0,Math.Min(field.SelectedIndex,list.Items.Count-rows));
                list.Focus();
            }

            private void DrawRow(object sender, DrawItemEventArgs e)
            {
                if (e.Index<0) return;
                bool active=(e.State & DrawItemState.Selected)!=0;
                using (var brush=new SolidBrush(active?Surface.Sand:Paper)) e.Graphics.FillRectangle(brush,e.Bounds);
                TextRenderer.DrawText(e.Graphics,(string)list.Items[e.Index],list.Font,
                    Rectangle.Inflate(e.Bounds,-12,0),active?Surface.Wine:Surface.Ink,TextFlags);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Paper);
                RoundedCorners.DrawInputOutline(this,e.Graphics,Color.FromArgb(235,207,195));
            }

            private void Commit(int index)
            {
                if (index<0 || index>=field.Items.Count) return;
                Close();
                if (field.IsDisposed) return;
                field.SelectedIndex=index;
                if (field.IsDisposed) return;
                field.OnSelectionChangeCommitted(EventArgs.Empty);
                if (!field.IsDisposed && field.DropDownStyle==ComboBoxStyle.DropDown)
                    field.Select(field.Text.Length,0);
            }

            protected override bool ProcessCmdKey(ref Message m,Keys key)
            {
                if (key==Keys.Enter) { Commit(list.SelectedIndex<0?field.SelectedIndex:list.SelectedIndex); return true; }
                if (key==Keys.Escape || key==Keys.F4 || key==(Keys.Alt|Keys.Up)) { Close(); return true; }
                if (key==Keys.Up || key==Keys.Down)
                {
                    int start=list.SelectedIndex<0?field.SelectedIndex:list.SelectedIndex;
                    list.SelectedIndex=Math.Max(0,Math.Min(list.Items.Count-1,start+(key==Keys.Down?1:-1)));
                    return true;
                }
                return base.ProcessCmdKey(ref m,key);
            }

            protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
            {
                base.OnClosed(e);
                if (field.IsDisposed || field.Disposing) return;
                var anchor=(Control)field.box ?? field;
                if (e.CloseReason==ToolStripDropDownCloseReason.AppClicked &&
                    anchor.RectangleToScreen(anchor.ClientRectangle).Contains(MousePosition))
                {
                    field.closingOnField=true;
                    field.BeginInvoke(new Action(()=>field.closingOnField=false));
                }
                field.RefreshField();
                field.OnDropDownClosed(EventArgs.Empty);
            }
        }
    }
}
