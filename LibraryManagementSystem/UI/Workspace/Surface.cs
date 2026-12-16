using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.UI.Dialogs;


namespace LibraryManagementSystem.UI
{
    internal static class Surface
    {
        internal static readonly Color Wine = Color.FromArgb(112,31,56), Cream = Color.FromArgb(255,251,244),
            Ink = Color.FromArgb(56,37,42), Sand = Color.FromArgb(246,236,226), Green = Color.FromArgb(22,113,71);
        internal static Font Face(float px, bool bold=false) => new Font("Geist",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        internal static Bitmap Icon(string name)
        {
            using (var stream = typeof(Surface).Assembly.GetManifestResourceStream("LibraryManagementSystem.Assets.icons."+name+".png"))
            using (var source = new Bitmap(stream)) return new Bitmap(source);
        }
        internal static readonly Bitmap Arrow = Icon("DropdownArrow"), Chevron = Icon("ChevronRight"), CloseImage = Icon("CloseIcon");
        internal static string Money(decimal amount) => "₱"+amount.ToString("N2");
        internal static bool Matches(string query,params string[] fields) =>
            fields.Any(s=>(s??"").IndexOf(query.Trim(),StringComparison.CurrentCultureIgnoreCase)>=0);
        internal static bool Ask(Control owner,string heading,string message,string action) =>
            ConfirmationDialog.Ask(owner,heading,message,action);
        internal static Label Caption(string text,int size=14,bool bold=false) => new Label {
            Text=text,Font=Face(size,bold),ForeColor=Ink,BackColor=Color.Transparent,UseMnemonic=false,
            TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,Margin=Padding.Empty };
        internal static Button Btn(string text,Action run,bool primary=false)
        {
            var b=new Button {Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
                MinimumSize=new Size(64,36),Padding=new Padding(10,2,10,2),FlatStyle=FlatStyle.Flat,
                BackColor=primary?Wine:Sand,ForeColor=primary?Cream:Wine,Font=Face(13,true),
                Cursor=Cursors.Hand,UseMnemonic=false,Margin=new Padding(3,0,3,0)};
            b.FlatAppearance.BorderSize=0;
            b.Click+=(s,e)=>run();
            b.ParentChanged+=(s,e)=>{if(b.Parent!=null && b.Region==null) RoundedCorners.Apply(b,7);};
            return b;
        }
        internal static TextBox Input(string value="",bool locked=false) => new TextBox {
            Text=value??"",ReadOnly=locked,BackColor=locked?Sand:Color.White,ForeColor=Ink,
            Font=Face(14),BorderStyle=BorderStyle.None };
        internal static ComboBox Options(IEnumerable<string> values,string selected=null,bool editable=false)
        {
            var b=new Choice {Font=Face(14),ForeColor=Ink,FlatStyle=FlatStyle.Flat,
                DropDownStyle=editable?ComboBoxStyle.DropDown:ComboBoxStyle.DropDownList};
            b.Items.AddRange(values.Distinct().ToArray());
            if(b.Items.Count>0)b.SelectedIndex=0;
            if(selected!=null)b.Text=selected;
            return b;
        }
        internal static Panel Field(string name,Control editor,int labelGap=0)
        {
            var host=new Panel {Height=62+labelGap,Margin=new Padding(0,0,10,0)};
            var label=Caption(name,13,true);label.Dock=DockStyle.Top;label.Height=21+labelGap;
            label.Padding=new Padding(0,0,0,labelGap);
            editor.AccessibleName=name;
            var box=new Panel{Dock=DockStyle.Top,Height=38,BackColor=editor is TextBox tb&&tb.ReadOnly?Sand:Color.White};
            host.Controls.AddRange(new Control[]{box,label});
            box.Controls.Add(editor);
            void Fit(){editor.SetBounds(10,(box.Height-editor.Height)/2,Math.Max(20,box.Width-20),editor.Height);}
            box.Resize+=(s,e)=>Fit();Fit(); RoundedCorners.ApplyInput(box,editor is Choice ? Color.FromArgb(235,207,195) : (Color?)null);
            return host;
        }
        internal static TableLayoutPanel Line(params Control[] cells)
        {
            var p=new TableLayoutPanel{ColumnCount=cells.Length,RowCount=1,Margin=Padding.Empty};
            for(int i=0;i<cells.Length;i++){
                p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/cells.Length));
                cells[i].Dock=DockStyle.Fill;p.Controls.Add(cells[i],i,0);
            }
            return p;
        }
        internal static FlowLayoutPanel Buttons(params Button[] buttons)
        {
            var flow=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
                BackColor=Color.Transparent,Margin=Padding.Empty,WrapContents=false};
            flow.Controls.AddRange(buttons);return flow;
        }
        internal static DataGridView Grid(params string[] headers)
        {
            var g=new DataGridView{AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,
                RowHeadersVisible=false,ReadOnly=true,MultiSelect=false,BackgroundColor=Cream,EnableHeadersVisualStyles=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,Font=Face(13),ForeColor=Ink};
            g.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle{BackColor=Sand,SelectionBackColor=Sand,ForeColor=Ink,
                SelectionForeColor=Ink,Font=Face(12,true),Padding=new Padding(6,9,4,9),WrapMode=DataGridViewTriState.True};
            g.DefaultCellStyle=new DataGridViewCellStyle{BackColor=Cream,SelectionBackColor=Sand,SelectionForeColor=Ink,
                ForeColor=Ink,Padding=new Padding(6,11,4,11),WrapMode=DataGridViewTriState.True};
            g.RowTemplate.MinimumHeight=43;
            TableAppearance.Apply(g,true);g.ScrollBars=ScrollBars.Both;g.GridColor=Color.FromArgb(232,212,202);
            foreach(string h in headers)g.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=h,Name=h,MinimumWidth=h=="Title"||h=="Name"?110:76,
                FillWeight=h=="Title"||h=="Name"?160:100,SortMode=DataGridViewColumnSortMode.NotSortable});
            g.CellFormatting+=(s,e)=>{
                if(e.RowIndex<0||e.ColumnIndex<0)return;
                var text=e.Value as string;
                var col=g.Columns[e.ColumnIndex].HeaderText;
                if(col!="Status"&&col!="Availability"&&col!="Available")return;
                var color=new[]{"Active","Available","Paid","Returned","Ready for pickup","Claimed"}.Contains(text)?Green:
                    new[]{"Missing","Overdue","Damaged","Unpaid","Inactive","Expired","All on loan","0"}.Contains(text)?Wine:Ink;
                e.CellStyle.ForeColor=e.CellStyle.SelectionForeColor=color;
            };
            return g;
        }
        internal static void Categories(ComboBox combo,TextBox binding,IEnumerable<CatalogTitle> titles)
        {
            combo.Items.Clear();
            combo.Items.Add("All categories");
            combo.Items.AddRange(titles.Where(t=>!t.Archived&&!string.IsNullOrEmpty(t.Category))
                .Select(t=>t.Category).Distinct().OrderBy(x=>x).ToArray());
            if(!combo.Items.Contains(binding.Text))binding.Clear();
            combo.SelectedIndex=binding.TextLength==0?0:combo.FindStringExact(binding.Text);
        }

        internal static void ChevronColumn(DataGridView grid)
        {
            grid.Columns.Add(new DataGridViewImageColumn { Image=Chevron, Width=30, MinimumWidth=30,
                AutoSizeMode=DataGridViewAutoSizeColumnMode.None,ReadOnly=true });
            grid.Cursor=Cursors.Hand;
        }

        // Keep the designer field as the binding used by filters, validation and edit snapshots.
        internal static ComboBox SelectField(TextBox target,params string[] values)
        {
            var parent=target.Parent;
            var choice=Options(values);
            target.Visible=false;
            parent.Controls.Add(choice);
            choice.AccessibleName=target.Name;
            choice.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
            choice.SetBounds(7,(parent.Height-choice.Height)/2,parent.Width-14,choice.Height);
            bool syncing=false;
            void ReadValue(){
                syncing=true;
                choice.SelectedIndex=target.TextLength==0?0:choice.FindStringExact(target.Text);
                syncing=false;
            }
            ReadValue();
            target.TextChanged+=(s,e)=>ReadValue();
            choice.SelectionChangeCommitted+=(s,e)=>{
                if(!syncing)target.Text=choice.SelectedIndex==0&&(choice.Text.StartsWith("All ")||choice.Text=="Select method")? "" : choice.Text;
            };
            return choice;
        }
    }

    internal sealed class Sheet:TableLayoutPanel
    {
        internal Sheet()
        {
            BackColor=Surface.Cream; ColumnCount=1; RowCount=0;Padding=new Padding(20);
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Margin=Padding.Empty;
            GrowStyle=TableLayoutPanelGrowStyle.AddRows;
            AutoScroll=true;
        }
        internal T Add<T>(T c,int height=0) where T:Control
        {
            c.Dock=height==0?DockStyle.Fill:DockStyle.Top;
            if(height>0)c.Height=height;
            c.Margin=new Padding(0,0,0,10);
            RowStyles.Add(height==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,height+10));
            if(height==0)c.MinimumSize=new Size(0,110);
            int index=RowCount;
            RowCount=index+1;
            Controls.Add(c,0,index);
            return c;
        }
        internal void Fields(params Control[] fields)=>Add(Surface.Line(fields),64);
        internal void Heading(string text)=>Add(Surface.Caption(text,18,true),32);
    }

    internal sealed class Popup:Form
    {
        internal readonly Panel Header;
        internal readonly Label Heading;
        internal readonly Sheet Body=new Sheet{Dock=DockStyle.Fill,Padding=new Padding(22,4,22,12)};
        internal Popup(string title,int width,int height,params Button[] actions)
        {
            AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.CenterParent;
            ShowInTaskbar=false;BackColor=Surface.Cream;Text=title;
            var area=Screen.FromPoint(Cursor.Position).WorkingArea;
            ClientSize=new Size(Math.Min(area.Width-30,width),Math.Min(area.Height-30,height));
            var top=Header=new Panel{Dock=DockStyle.Top,Height=64,Padding=new Padding(20,8,12,4)};
            var h=Heading=Surface.Caption(title,21,true);h.Dock=DockStyle.Fill;
            h.AutoEllipsis=true;
            var close=new Button{Name="close",Dock=DockStyle.Right,Width=42,Image=Surface.CloseImage,FlatStyle=FlatStyle.Flat,
                DialogResult=DialogResult.Cancel,AccessibleName="Close",Cursor=Cursors.Hand};
            close.FlatAppearance.BorderSize=0;CancelButton=close;
            top.Controls.Add(h);top.Controls.Add(close);Controls.Add(Body);Controls.Add(top);
            if(actions.Length>0){
                var footer=Surface.Buttons(actions);footer.AutoSize=false;footer.Dock=DockStyle.Bottom;
                footer.Height=64;footer.Padding=new Padding(0,4,18,0);footer.FlowDirection=FlowDirection.RightToLeft;
                var cancel=Surface.Btn("Cancel",Close);footer.Controls.Add(cancel);Controls.Add(footer);
            }
            // The window region clips everything outside its original bounds after a resize.
            ClientSizeChanged += (s,e) => CirculationDialogShape.Apply(this);
            CirculationDialogShape.Apply(this);
        }
        internal void ShowOver(Control source)=>DialogBackdrop.Show(source,ShowDialog);
    }

}
