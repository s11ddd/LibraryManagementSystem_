using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Catalog
    {
        internal event Action<string> InventoryRequested;
        private Sheet catalogCard;
        private FlowLayoutPanel toolbar;
        private Button back;
        private string filterText = "", filterCategory = "All categories";
        private readonly Color mutedText = Color.FromArgb(118,82,87);

        private void InitializeCatalogDesk()
        {
            workspace.Hide();
            AutoScroll=false;
            Notices.Attach(bell);
            bell.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            toolbar = Buttons();
            back = Btn("← Back", () => ShowTitles());
            catalogCard = new Sheet {Padding = new Padding(24)};
            Controls.AddRange(new Control[]{toolbar,back,catalogCard});
            RoundedCorners.Apply(catalogCard,13);
            SizeChanged += (s,e) => ArrangeCatalog();
            ShowTitles();
        }

        private void ArrangeCatalog()
        {
            if (IsDisposed || ClientSize.Width < 100) return;
            int gap = ClientSize.Width < 800 ? 18 : 34;
            int width = Math.Max(580,ClientSize.Width - 2*gap);
            AutoScroll = ClientSize.Width < 616 || ClientSize.Height < 486;
            bool tall = ClientSize.Height >= 795;
            int top = tall ? 124 : 96;
            heading.Location = new Point(gap-2,tall ? 45 : 28);
            bell.Location = new Point(gap+width-60,heading.Top+6);
            back.Location = new Point(gap,top);
            toolbar.Location = new Point(gap+width-toolbar.PreferredSize.Width,top);
            int y = top+60;
            catalogCard.SetBounds(gap,y,width,Math.Max(330,ClientSize.Height-y-(tall ? 50 : 26)));
        }

        private void BeginPage(string title, params Button[] buttons)
        {
            SuspendLayout();
            AutoScrollPosition = Point.Empty;
            toolbar.SuspendLayout();
            heading.Text = title;
            back.Visible = title != "Catalog";
            back.MinimumSize = new Size(92,40);
            while (toolbar.Controls.Count > 0) toolbar.Controls[0].Dispose();
            foreach (var button in buttons)
            {
                button.MinimumSize = new Size(86,40);
                button.Margin = new Padding(10,0,0,0);
                toolbar.Controls.Add(button);
            }
            toolbar.ResumeLayout(true);
            catalogCard.SuspendLayout();
            while (catalogCard.Controls.Count > 0) catalogCard.Controls[0].Dispose();
            catalogCard.RowStyles.Clear();
            catalogCard.RowCount = 0;
            ResumeLayout(false);
            AutoScrollPosition = Point.Empty;
            ArrangeCatalog();
        }

        internal static DataGridView CatalogGrid(params string[] headers)
        {
            var table = Grid(headers);
            table.RowTemplate.MinimumHeight = 55;
            table.DefaultCellStyle.SelectionBackColor = Cream;
            int hover = -1;
            void Hover(int index)
            {
                if (index == hover) return;
                int old = hover;
                hover = index;
                if (old >= 0 && old < table.RowCount) table.InvalidateRow(old);
                if (hover >= 0) table.InvalidateRow(hover);
            }
            table.MouseMove += (s,e) => Hover(table.HitTest(e.X,e.Y).RowIndex);
            table.MouseLeave += (s,e) => Hover(-1);
            table.Scroll += (s,e) => Hover(-1);
            table.RowsRemoved += (s,e) => hover = -1;
            table.CellFormatting += (s,e) => {
                if (e.RowIndex < 0) return;
                e.CellStyle.SelectionBackColor = e.CellStyle.BackColor = hover == e.RowIndex ? Sand : Cream;
                if (e.Value as string == "Borrowed")
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor = Color.FromArgb(95,57,93);
            };
            return table;
        }

        private static CatalogCopy[] Physical(CatalogTitle t) => t.Copies.Where(c => c.Status != "Withdrawn").ToArray();

        private void ShowTitles(bool archived = false)
        {
            selected = draft = null;
            if (archived) BeginPage("Archived titles");
            else BeginPage("Catalog", Btn("Archived titles",()=>ShowTitles(true)), Btn("Import titles",ImportBooks),
                Btn("New title",()=>EditBook(null),true));
            var query = new Circulation.CheckoutInput { Name = "catalogQuery", Text = archived ? "" : filterText,
                Hint = archived ? "Search archived titles" : "Search by title, author, ISBN or accession" };
            var category = Options(new[]{"All categories"}.Concat(titles.Where(t=>!t.Archived)
                .Select(t=>t.Category).Distinct().OrderBy(x=>x)),filterCategory);
            var find = Field("Find a title",query,6);
            if (archived) { catalogCard.Add(find,78); category.Dispose(); }
            else
            {
                var choice = Field("Category",category,6);
                var line = Line(find,choice);
                line.ColumnStyles[0].Width = 71;
                line.ColumnStyles[1].Width = 29;
                choice.Margin = Padding.Empty;
                find.Margin = new Padding(0,0,16,0);
                catalogCard.Add(line,78);
            }
            var grid = archived ? CatalogGrid("Title","Author") : CatalogGrid("Title","Author","Category","Available","Total");
            grid.Name = "catalogTitles";
            if (!archived)
            {
                grid.Columns[0].FillWeight=235;
                grid.Columns[1].FillWeight=145;
                grid.Columns[3].FillWeight=84;
                grid.Columns[4].FillWeight=66;
                grid.Columns[4].MinimumWidth=52;
                grid.RowTemplate.MinimumHeight=53;
            }
            ChevronColumn(grid);
            catalogCard.Add(grid);
            void Filter()
            {
                if (!archived) { filterText=query.Text; filterCategory=category.Text; }
                var categoryName = archived || category.SelectedIndex <= 0 ? "" : category.Text;
                var rows = archived ? titles.Where(t=>t.Archived && Surface.Matches(query.Text,t.Title,t.Author,t.ISBN)) :
                    FindTitles(query.Text,categoryName);
                grid.Rows.Clear();
                foreach (var t in rows)
                {
                    var copies = Physical(t);
                    int index = archived ? grid.Rows.Add(t.Title,t.Author) :
                        grid.Rows.Add(t.Title,t.Author,t.Category,copies.Count(c=>c.Status=="Available").ToString(),copies.Length);
                    grid.Rows[index].Tag=t;
                }
                grid.ClearSelection();
            }
            query.TextChanged += (s,e)=>Filter();
            if (!archived) category.SelectedIndexChanged += (s,e)=>Filter();
            OnRow(grid,t=> { if(archived) ChangeArchive(t,false); else ShowBook(t); });
            Filter();
            catalogCard.ResumeLayout(true);
            AutoScrollPosition = Point.Empty;
            ArrangeCatalog();
        }

        private void AddBookHeading(Label label, int minimumHeight, int gap)
        {
            // Let WinForms measure wrapped lines at the current font size and card width.
            label.AutoEllipsis=false;
            label.AutoSize=true;
            label.Dock=DockStyle.Fill;
            label.MinimumSize=new Size(0,minimumHeight);
            label.Padding=new Padding(0,2,0,3);
            label.Margin=new Padding(0,0,0,gap);
            int row=catalogCard.RowCount++;
            catalogCard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            catalogCard.Controls.Add(label,0,row);
        }

        private void ShowBook(CatalogTitle t, bool newlyAdded = false)
        {
            selected=t;
            var edit=Btn("Edit title",()=>EditBook(t));
            if (newlyAdded && Physical(t).Length>0)
                BeginPage("Title details",edit,Btn("Open inventory",()=>InventoryRequested?.Invoke(t.Title),true));
            else BeginPage("Title details",edit,Btn("Archive title",()=>ChangeArchive(t,true)),Btn("Manage copies",()=>ManageBook(t),true));
            var title = Caption(t.Title,24,true);
            title.ForeColor=Wine;
            title.Name="bookTitle";
            AddBookHeading(title,36,4);
            var subtitle=Caption(string.Join("   ·   ",new[]{t.Author,t.Category,t.ResourceType,t.PublicationYear}
                .Where(v=>!string.IsNullOrWhiteSpace(v))),15);
            subtitle.ForeColor=mutedText;
            subtitle.Name="bookMetadata";
            AddBookHeading(subtitle,24,8);
            catalogCard.Add(new Panel{BackColor=Color.FromArgb(235,212,202)},1);
            var copies=Physical(t);
            int available=copies.Count(c=>c.Status=="Available");
            var count=Caption(copies.Length==0?"No copies":available+" of "+copies.Length+" available",14,true);
            count.ForeColor=Wine;
            count.TextAlign=ContentAlignment.MiddleRight;
            catalogCard.Add(Line(Caption("Physical copies",18,true),count),40);
            var grid = catalogCard.Add(CatalogGrid("Accession","Shelf","Status","Last verified"));
            grid.Name="physicalCopies";
            grid.Columns[0].DefaultCellStyle.Font=Face(13,true);
            grid.Columns[2].DefaultCellStyle.Font=Face(13,true);
            foreach (var c in copies)
                grid.Rows.Add(c.Accession,string.IsNullOrWhiteSpace(c.Shelf)?"Unassigned":t.Category+" · "+c.Shelf,c.Status,
                    c.Verified?.ToString("dd MMM yyyy") ?? "—");
            grid.ClearSelection();
            catalogCard.ResumeLayout(true);
            AutoScrollPosition = Point.Empty;
            ArrangeCatalog();
        }

        private void ChangeArchive(CatalogTitle t, bool archive)
        {
            if (!Ask(this,archive?"Archive this title?":"Restore this title?",
                archive?"Archive "+t.Title+"? Borrowing history will be preserved.":"Return "+t.Title+" to the active catalog?",
                archive?"Archive":"Restore")) return;
            try { App.Catalog.Archive(t.Id,archive); }
            catch (LibraryException ex) { MessageBox.Show(this,ex.Message,"Catalog"); return; }
            Reload();
        }

        private void RefreshBook(int id,bool created=false)
        {
            titles.Clear();
            titles.AddRange(App.Catalog.Catalog());
            ShowBook(titles.Single(t=>t.Id==id),created);
        }
    }
}
