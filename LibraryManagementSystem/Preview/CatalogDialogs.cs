using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Catalog
    {
        private static void Divider(Sheet body) => body.Add(new Panel { BackColor=Color.FromArgb(235,211,201) },1);

        private static TableLayoutPanel Detail(string key, string value, bool emphasis=false)
        {
            var label = Caption(key,14,true);
            var text = Caption(value,15,emphasis);
            text.TextAlign=ContentAlignment.MiddleRight;
            var pair=Line(label,text);
            if (emphasis)
            {
                pair.BackColor=Sand;
                pair.Padding=new Padding(10,0,10,0);
                label.ForeColor=text.ForeColor=Wine;
            }
            return pair;
        }

        private static bool Review(Popup parent,string title,string action,int height,Action<Sheet> fill)
        {
            var confirm=Btn(action,()=>{},true);
            confirm.DialogResult=DialogResult.OK;
            using(var dialog=new Popup(title,570,height,confirm))
            {
                dialog.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Last().Text="Back";
                fill(dialog.Body);
                dialog.ShowOver(parent);
                return dialog.DialogResult==DialogResult.OK;
            }
        }

        private static Panel Entry(string label, Control input)
        {
            var field=Field(label,input,6);
            input.Parent.Height=44;
            return field;
        }

        private void EditBook(CatalogTitle existing)
        {
            bool adding=existing==null;
            var book=existing ?? new CatalogTitle();
            var title=Input(book.Title);
            var author=Input(book.Author);
            var category=CategoryPicker(book.Category);
            var types=new[]{"Book","Journal","Magazine","Newspaper"};
            var type=Options(string.IsNullOrWhiteSpace(book.ResourceType)?types:types.Append(book.ResourceType),
                book.ResourceType??"Book");
            var isbn=Input(book.ISBN);
            var call=Input(book.CallNumber);
            var publisher=Input(book.Publisher);
            var year=Input(book.PublicationYear);
            var quantity=Input("1");
            int saved=0;
            Popup dialog=null;
            void Save()
            {
                int count=0;
                if (adding && (!int.TryParse(quantity.Text,out count) || count<1 || count>9999))
                {
                    MessageBox.Show(dialog,"Enter a whole number from 1 to 9,999.","Number of copies");
                    quantity.Focus();
                    return;
                }
                var entry=new CatalogTitle { //new title button
                    Id=book.Id, Title=title.Text.Trim(), Author=author.Text.Trim(), Category=category.Text.Trim(),
                    ResourceType=type.Text.Trim(), ISBN=isbn.Text.Trim(), CallNumber=call.Text.Trim(),
                    PublicationYear=year.Text.Trim(), Publisher=publisher.Text.Trim(), Circulation=book.Circulation,
                    Subtitle=book.Subtitle, Edition=book.Edition, Language=book.Language, Pages=book.Pages,
                    PhysicalDescription=book.PhysicalDescription, CoverImage=book.CoverImage, EbookDownloadURL=book.EbookDownloadURL
                };
                try
                {
                    CatalogService.ValidateTitle(entry);
                    if (adding)
                    {
                        if(!Review(dialog,"Add this title?","Add book",510,b=>{
                            b.Add(Caption("Staff will shelve and verify each copy before it can be borrowed."),36);
                            Divider(b);
                            b.Add(Detail("Title",entry.Title),32);
                            b.Add(Detail("Author",entry.Author),32);
                            b.Add(Detail("Category",entry.Category),32);
                            b.Add(Detail("Resource type",entry.ResourceType),32);
                            b.Add(Detail("Publication year",entry.PublicationYear),32);
                            b.Add(Detail("Number of copies",count.ToString()),32);
                            b.Add(Detail("Initial status","Pending verification",true),42);
                        })) return;
                    }
                    else if(!Ask(dialog,"Save changes?",Byline(entry),"Save changes"))return;
                    saved=App.Catalog.SaveCatalogEntry(entry,count); //check permission
                    dialog.DialogResult=DialogResult.OK;
                }
                catch(LibraryException ex){ MessageBox.Show(dialog,ex.Message,dialog.Text); }
            }
            using(quantity)
            using(dialog=new Popup(adding?"New title":"Edit title",854,adding?646:526,
                Btn(adding?"Review title":"Save changes",Save,true)))
            {
                var b=dialog.Body;
                var hint=Caption("Select a field and press Backspace to clear it.",13);
                hint.ForeColor=mutedText;
                hint.SetBounds(24,dialog.Height-61,Math.Max(20,dialog.Width-342),34);
                dialog.Controls.Add(hint);
                hint.BringToFront();
                Divider(b);
                b.Add(Line(Entry("Title",title),Entry("Author",author)),80);
                b.Add(Line(Entry("Category",category),Entry("Resource type",type)),80);
                b.Add(Line(Entry("ISBN",isbn),Entry("Call number",call)),80);
                b.Add(Line(Entry("Publisher",publisher),Entry("Publication year",year)),80);
                if(adding)
                {
                    b.Add(Line(Entry("Number of copies",quantity),Caption("Staff will assign shelves in Inventory.")),74);
                }
                Divider(b);
                dialog.ShowOver(this);
            }
            if(saved>0) RefreshBook(saved,adding);
        }

        private sealed class WithdrawalCheck : CheckBox
        {
            internal WithdrawalCheck()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g=e.Graphics;
                // The custom checkbox owns the whole accession cell, including the space around its text.
                using(var background=new SolidBrush(BackColor))
                    g.FillRectangle(background,ClientRectangle);
                int y=(Height-20)/2;
                g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using(var outline=new System.Drawing.Drawing2D.GraphicsPath())
                {
                    outline.AddArc(0,y,7,7,180,90);
                    outline.AddArc(12,y,7,7,270,90);
                    outline.AddArc(12,y+12,7,7,0,90);
                    outline.AddArc(0,y+12,7,7,90,90);
                    outline.CloseFigure();
                    using(var edge=new Pen(Enabled?Wine:Color.FromArgb(222,202,186)))
                        g.DrawPath(edge,outline);
                    if(Checked)
                    {
                        using(var fill=new SolidBrush(Wine))g.FillPath(fill,outline);
                        using(var pen=new Pen(Color.White,2))
                            g.DrawLines(pen,new[]{new Point(4,y+10),new Point(8,y+14),new Point(15,y+5)});
                    }
                }
                var bounds=new Rectangle(32,0,Width-32,Height);
                TextRenderer.DrawText(g,Text,Font,bounds,Enabled?Ink:Color.FromArgb(127,108,109),
                    TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
                if(Focused && ShowFocusCues)ControlPaint.DrawFocusRectangle(g,bounds);
            }
        }

        private void ManageBook(CatalogTitle book)
        {
            var copies=Physical(book);
            bool withdrawing=false;
            int quantity=1;
            var chosen=new HashSet<int>();
            var feedback=Caption("",12,true);
            feedback.ForeColor=Wine;
            var reason=Input();
            var count=Caption("1",17,true);
            count.TextAlign=ContentAlignment.MiddleCenter;
            var total=Caption("",20,true);
            total.ForeColor=Wine;
            total.TextAlign=ContentAlignment.MiddleRight;
            Popup dialog=null;
            Button review=null,add=null,withdraw=null;
            int Delta()=>withdrawing?-chosen.Count:quantity;
            void UpdateTotal()
            {
                count.Text=quantity.ToString();
                total.Text=(copies.Length+Delta()).ToString();
                feedback.Text="";
            }
            void Save()
            {
                if(withdrawing && chosen.Count==0)
                {
                    feedback.Text="Select a copy to withdraw.";
                    return;
                }
                if(withdrawing && string.IsNullOrWhiteSpace(reason.Text))
                {
                    feedback.Text="Enter a reason.";
                    reason.Focus();
                    return;
                }
                string action=withdrawing?"withdrawal":"addition";
                if(!Review(dialog,withdrawing?"Withdraw copies?":"Add copies?","Confirm "+action,withdrawing?450:380,b=>{
                    b.Add(Caption(book.Title,15,true),28);
                    Divider(b);
                    b.Add(Detail("Current copies",copies.Length.ToString()),30);
                    b.Add(Detail(withdrawing?"Copies to withdraw":"Copies to add",Math.Abs(Delta()).ToString()),30);
                    b.Add(Detail("New total",total.Text,true),48);
                    if(withdrawing)b.Add(Detail("Reason",reason.Text.Trim()),58);
                    b.Add(Caption(withdrawing?"Borrowing history will be preserved.":
                        "Staff must shelve and verify new copies before checkout."),42);
                }))return;
                try
                {
                    if(withdrawing) App.Catalog.WithdrawCopies(book.Id,chosen.ToArray(),reason.Text);
                    else App.Catalog.SaveCatalogEntry(book,quantity);
                    dialog.DialogResult=DialogResult.OK;
                }
                catch(LibraryException ex){MessageBox.Show(dialog,ex.Message,dialog.Text);}
            }
            review=Btn("Review addition",Save,true);
            using(dialog=new Popup("Manage copies",498,380,review))
            {
                dialog.Header.Height=48;
                dialog.Header.Padding=new Padding(21,15,12,0);
                dialog.Heading.Font=Face(22,true);
                var footer=dialog.Controls.OfType<FlowLayoutPanel>().Single();
                footer.Height=63;
                footer.Padding=new Padding(0,0,24,0);
                var cancel=footer.Controls.OfType<Button>().Last();
                cancel.AutoSize=review.AutoSize=false;
                cancel.Size=new Size(86,40);
                review.Size=new Size(172,40);
                cancel.Padding=review.Padding=Padding.Empty;
                cancel.Margin=new Padding(0,0,10,0);
                review.Margin=Padding.Empty;
                cancel.Font=review.Font=Face(14,true);
                dialog.Shown+=(s,e)=>{
                    var width=TextRenderer.MeasureText("Review withdrawal",review.Font).Width;
                    if(width>review.Width-16)
                        review.Font=Face(14f*(review.Width-16)/width,true);
                };
                feedback.Size=new Size(dialog.Width-316,40);
                footer.Controls.Add(feedback);
                var b=dialog.Body;
                b.Padding=new Padding(24,0,24,0);
                b.Add(Caption(book.Title,14,true),27).ForeColor=mutedText;
                add=Btn("Add copies",()=>{});
                withdraw=Btn("Withdraw copies",()=>{});
                add.Margin=withdraw.Margin=Padding.Empty;
                add.Padding=withdraw.Padding=Padding.Empty;
                add.Font=withdraw.Font=Face(14,true);
                var tabs=b.Add(Line(add,withdraw),45);
                tabs.BackColor=Sand;
                tabs.Padding=new Padding(3);
                RoundedCorners.Apply(tabs,9);
                var current=Caption(copies.Length.ToString(),16,true);
                current.TextAlign=ContentAlignment.MiddleRight;
                b.Add(Line(Caption("Current copies",14,true),current),28);
                var quantityRow=b.Add(new Panel(),44);
                var less=Btn("−",()=>{quantity=Math.Max(1,quantity-1); UpdateTotal();});
                var more=Btn("+",()=>{quantity=Math.Min(9999,quantity+1); UpdateTotal();});
                less.MinimumSize=more.MinimumSize=new Size(42,40);
                less.Dock=more.Dock=count.Dock=DockStyle.Right;
                count.Width=64;
                var caption=Caption("Quantity to add",14,true);
                caption.Dock=DockStyle.Fill;
                quantityRow.Controls.AddRange(new Control[]{caption,less,count,more});
                const int copyHeight=50;
                var choices=b.Add(new FlowLayoutPanel{AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false},3*copyHeight);
                foreach(var copy in copies)
                {
                    var check=new WithdrawalCheck {Text=copy.Accession,Enabled=copy.Status!="Borrowed" && copy.Status!="Reserved",
                        Font=Face(14,true),ForeColor=Ink,Dock=DockStyle.Fill,Margin=Padding.Empty};
                    check.CheckedChanged+=(s,e)=>{
                        if(check.Checked)chosen.Add(copy.CopyId);else chosen.Remove(copy.CopyId);
                        UpdateTotal();
                    };
                    var detail=Caption(copy.Status+(check.Enabled && !string.IsNullOrWhiteSpace(copy.Shelf)?" · "+copy.Shelf:""),13,true);
                    detail.TextAlign=ContentAlignment.MiddleRight;
                    var line=Line(check,detail);
                    line.BackColor=check.Enabled?Color.FromArgb(255,253,251):Color.FromArgb(249,241,232);
                    check.BackColor=line.BackColor;
                    line.Padding=new Padding(12,2,12,2);
                    line.Height=copyHeight-4;
                    line.Margin=new Padding(0,0,0,4);
                    detail.ForeColor=check.Enabled?Ink:Color.FromArgb(149,132,132);
                    choices.Controls.Add(line);
                    RoundedCorners.ApplyInput(line,Color.FromArgb(238,211,200));
                }
                void FitCopies()
                {
                    int width=choices.ClientSize.Width;
                    foreach(Control row in choices.Controls)row.Width=Math.Max(1,width);
                }
                choices.ClientSizeChanged+=(s,e)=>FitCopies();
                reason.TextChanged+=(s,e)=>UpdateTotal();
                var reasonRow=b.Add(Entry("Reason for withdrawal",reason),83);
                var totalLabel=Caption("New total",15,true);
                totalLabel.ForeColor=Wine;
                var band=b.Add(Line(totalLabel,total),48);
                band.BackColor=Sand;
                band.Padding=new Padding(12,0,12,0);
                RoundedCorners.Apply(band,7);
                void Switch(bool mode)
                {
                    withdrawing=mode;
                    add.BackColor=mode?Sand:Wine;
                    add.ForeColor=mode?Wine:Cream;
                    withdraw.BackColor=mode?Wine:Sand;
                    withdraw.ForeColor=mode?Cream:Wine;
                    review.Text=mode?"Review withdrawal":"Review addition";
                    b.SuspendLayout();
                    quantityRow.Visible=!mode;
                    choices.Visible=reasonRow.Visible=mode;
                    b.RowStyles[b.GetRow(quantityRow)].Height=mode?0:54;
                    var area=Screen.FromControl(this).WorkingArea;
                    int maxHeight=area.Height-30;
                    // Keep review controls outside the scrolling list and show whole rows.
                    int rows=Math.Max(1,Math.Min(3,Math.Min(copies.Length,(maxHeight-424)/copyHeight)));
                    choices.Height=rows*copyHeight;
                    b.RowStyles[b.GetRow(choices)].Height=mode?choices.Height+16:0;
                    b.RowStyles[b.GetRow(reasonRow)].Height=mode?91:0;
                    int desiredHeight=mode?424+rows*copyHeight:365;
                    dialog.Height=Math.Min(maxHeight,desiredHeight);
                    b.AutoScroll=dialog.Height<desiredHeight;
                    b.ResumeLayout(true);
                    if(mode) FitCopies();
                    if(dialog.Visible)
                    {
                        var owner=FindForm();
                        int top=owner.Top+(owner.Height-dialog.Height)/2;
                        dialog.Top=Math.Max(area.Top,Math.Min(top,area.Bottom-dialog.Height));
                    }
                    UpdateTotal();
                }
                add.Click+=(s,e)=>Switch(false);
                withdraw.Click+=(s,e)=>Switch(true);
                withdraw.Enabled=copies.Length>0;
                Switch(false);
                DialogBackdrop.Show(this,dialog.ShowDialog,0.25);
                if(dialog.DialogResult==DialogResult.OK)RefreshBook(book.Id);
            }
        }

        internal Func<Form,string> PickImportFile = owner => {
            using(var picker=new OpenFileDialog{Filter="CSV or Excel files|*.csv;*.xlsx"})
                return picker.ShowDialog(owner)==DialogResult.OK ? picker.FileName : null;
        };

        private void ImportBooks()
        {
            var records=new List<CatalogTitle>();
            var file=Caption("No file selected");
            var action=Btn("Import titles",()=>{},true);
            var grid=CatalogGrid("Title","Author","Validation");
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            grid.Columns[2].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
            void SizePreviewColumns()
            {
                grid.Columns[0].Width=Math.Max(110,(int)(grid.ClientSize.Width*0.395));
                grid.Columns[1].Width=Math.Max(76,(int)(grid.ClientSize.Width*0.352));
            }
            grid.Resize+=(s,e)=>SizePreviewColumns();
            var muted=Color.FromArgb(119,100,104);
            using(var dialog=new Popup("Import titles",1014,633,action))
            {
                // This popup uses fixed pixel geometry, including on scaled displays.
                float dpi;
                using(var graphics=dialog.CreateGraphics()) dpi=graphics.DpiY;
                Font Typeface(float pixels,bool bold=true) => new Font("Geist",pixels*72f/dpi,
                    bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Point);
                dialog.Heading.Font=Typeface(22);
                dialog.Header.Padding=new Padding(22,10,21,4);
                var b=dialog.Body;
                b.Padding=new Padding(26,0,26,0);
                Divider(b);
                var label=b.Add(Caption("CSV or Excel file"),24);
                label.Font=Typeface(13);
                var box=b.Add(new Panel{BackColor=Color.FromArgb(255,253,251),Padding=new Padding(10,4,5,4)},44);
                RoundedCorners.ApplyInput(box,Color.FromArgb(235,207,195));
                var choose=Btn("Choose file",()=>{});
                choose.AutoSize=false;
                void FitPicker()
                {
                    int height=Math.Max(24,label.GetPreferredSize(Size.Empty).Height+4);
                    b.RowStyles[b.GetRow(label)].Height=height+label.Margin.Vertical;
                    label.Height=height;
                    choose.Width=Math.Max(108,TextRenderer.MeasureText(choose.Text,choose.Font).Width+24);
                }
                label.FontChanged+=(s,e)=>FitPicker();
                choose.FontChanged+=(s,e)=>FitPicker();
                choose.TextChanged+=(s,e)=>FitPicker();
                dialog.Shown+=(s,e)=>FitPicker();
                choose.Padding=Padding.Empty;
                choose.Font=Typeface(13);
                choose.Dock=DockStyle.Right;
                file.Dock=DockStyle.Fill;
                file.Font=Typeface(14,false);
                file.ForeColor=muted;
                box.Controls.Add(file);
                box.Controls.Add(choose);
                var preview=b.Add(Caption("Import preview"),43);
                preview.Font=Typeface(18);
                preview.Padding=new Padding(0,10,0,0);
                grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersHeight=38;
                grid.ColumnHeadersDefaultCellStyle.Font=Typeface(12);
                grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(5,0,4,0);
                grid.Font=Typeface(14,false);
                b.Add(grid);

                var hint=new Panel{BackColor=Cream};
                var prompt=Caption("Choose a file to preview its titles.");
                prompt.Font=Typeface(14);
                prompt.ForeColor=Wine;
                var instructions=Caption("Include Title, Author, Category and Resource type in the first row.");
                instructions.Font=Typeface(12.5f);
                instructions.ForeColor=muted;
                prompt.TextAlign=instructions.TextAlign=ContentAlignment.MiddleCenter;
                prompt.Dock=DockStyle.Top;
                prompt.Height=25;
                instructions.Dock=DockStyle.Fill;
                hint.Controls.Add(instructions);
                hint.Controls.Add(prompt);
                grid.Controls.Add(hint);
                void CenterHint() => hint.SetBounds(0,Math.Max(grid.ColumnHeadersHeight,
                    (grid.Height+grid.ColumnHeadersHeight-62)/2),grid.Width,50);
                grid.Resize+=(s,e)=>CenterHint();
                CenterHint();

                var footer=dialog.Controls.OfType<FlowLayoutPanel>().Single();
                footer.Height=66;
                footer.Padding=new Padding(0,0,26,0);
                var cancel=footer.Controls.OfType<Button>().Last();
                action.AutoSize=cancel.AutoSize=false;
                action.Padding=cancel.Padding=Padding.Empty;
                action.Size=new Size(138,40);
                cancel.Size=new Size(89,40);
                cancel.Margin=new Padding(0,0,10,0);
                action.Margin=Padding.Empty;
                action.Font=cancel.Font=Typeface(14);
                var note=Caption("CSV or XLSX up to 10 MB");
                note.Font=Typeface(12.5f);
                note.ForeColor=muted;
                note.Height=40;
                void FitNote() => note.Width=Math.Max(0,footer.ClientSize.Width-52-
                    action.Width-cancel.Width-cancel.Margin.Horizontal);
                footer.Resize+=(s,e)=>FitNote();
                FitNote();
                footer.Controls.Add(note);
                action.EnabledChanged+=(s,e)=>action.BackColor=action.Enabled?Wine:Sand;
                action.Paint+=(s,e)=>{
                    if(action.Enabled)return;
                    e.Graphics.Clear(Sand);
                    TextRenderer.DrawText(e.Graphics,action.Text,action.Font,action.ClientRectangle,
                        Color.FromArgb(151,132,135),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
                };
                action.Enabled=false;
                choose.Click+=async (s,e)=>{
                    if(records.Count>0)
                    {
                        records.Clear();
                        grid.Rows.Clear();
                        hint.Show();
                        file.Text="No file selected";
                        file.ForeColor=muted;
                        choose.Text="Choose file";
                        action.Text="Import titles";
                        action.Enabled=false;
                        note.Text="CSV or XLSX up to 10 MB";
                        return;
                    }
                    {
                        string path=PickImportFile(dialog);
                        if(string.IsNullOrEmpty(path))return;
                        ImportFileSelected?.Invoke(path);
                        choose.Enabled=false;
                        try
                        {
                            var loaded=await System.Threading.Tasks.Task.Run(()=>CatalogImport.Read(path));
                            if(dialog.IsDisposed || !dialog.Visible)return;
                            records=loaded;
                            hint.Hide();
                            file.Text=Path.GetFileName(path);
                            file.ForeColor=Ink;
                            choose.Text="Remove file";
                            grid.SuspendLayout();
                            foreach(var t in records)
                            {
                                var row=grid.Rows[grid.Rows.Add(t.Title,t.Author,t.ImportedCopies > 0 ? "Ready · " + t.ImportedCopies + (t.ImportedCopies == 1 ? " copy" : " copies") : "Ready")];
                                row.Cells[2].Style.ForeColor=Green;
                            }
                            grid.ResumeLayout();
                            grid.ClearSelection();
                            action.Enabled=true;
                            action.Text="Import "+records.Count+(records.Count==1?" title":" titles");
                            int total = records.Sum(t => t.ImportedCopies);
                            note.Text = total > 0 ? total + (total == 1 ? " copy" : " copies") + " will need inventory verification." : "You can add physical copies after importing.";
                        }
                        catch(LibraryException ex){if(dialog.Visible)MessageBox.Show(dialog,ex.Message,"Import titles");}
                        finally{if(!choose.IsDisposed)choose.Enabled=true;}
                    }
                };
                action.Click+=(s,e)=>{
                    if(!Review(dialog,action.Text+"?","Import titles",248,body=>{
                        Divider(body);
                        body.Add(Caption("Add all titles from "+file.Text+" to the catalog?"),40);
                        body.Add(Caption(note.Text,13,true),26);
                    }))return;
                    try { App.Catalog.SaveTitles(records); dialog.DialogResult=DialogResult.OK; }
                    catch(LibraryException ex){ MessageBox.Show(dialog,ex.Message,"Import titles"); }
                };
                DialogBackdrop.Show(this,dialog.ShowDialog,0.25);
                if(dialog.DialogResult==DialogResult.OK)Reload();
            }
        }
    }
}
