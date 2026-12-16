using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Reports
    {
        private static readonly string[] Sections={"Circulation","Members","Collection","Statistics","Fines and payments"};
        private static readonly string[][] Choices={
            new[]{"Borrowed books","Returned books","Overdue books","Renewals","Reservations"},
            new[]{"Registered members","Active members","Expired memberships","Member status"},
            new[]{"All books","Available copies","Borrowed copies","Damaged books","Lost books","Stock verification"},
            new[]{"Weekly activity","Daily activity","Monthly activity"},
            new[]{"Collected payments","Outstanding fines","Fine adjustments"}
        };
        private readonly int[] selectedTypes={0,3,5,0,0};
        private int section;
        private Sheet reportCard;
        private Panel divider,tableHost;
        private FlowLayoutPanel navigation,commands;
        private TextBox startDate,endDate;
        private ComboBox reportType;
        private Label note;
        private bool changing;
        private ReportRows output;
        private static readonly Color Muted=Color.FromArgb(110,88,89);

        private void InitializeReportDesk()
        {
            workspace.Dispose();
            heading.Font=Face(37,true);
            print.Dispose();
            export.Dispose();
            Notices.Attach(bell);
            bell.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            AutoScroll=true;
            navigation=Buttons();
            for(int i=0;i<Sections.Length;i++)
            {
                int index=i;
                var button=Btn(Sections[i],()=>ShowSection(index));
                button.Name="reportTab"+i;
                button.MinimumSize=new Size(64,40);
                button.Padding=new Padding(7,0,7,0);
                button.ForeColor=Cream;
                button.FlatAppearance.MouseOverBackColor=Wine;
                button.FlatAppearance.MouseDownBackColor=Wine;
                navigation.Controls.Add(button);
            }
            divider=new Panel{BackColor=Cream};
            var generate=Btn("Generate",()=>GenerateReport(true),true);
            generate.MinimumSize=new Size(72,40);
            commands=Buttons(generate);
            reportCard=new Sheet{Padding=new Padding(26,20,26,20)};
            Controls.AddRange(new Control[]{navigation,divider,commands,reportCard});
            RoundedCorners.Apply(reportCard,13);

            startDate=Input(DateTime.Today.AddMonths(-1).ToString("dd MMM yyyy",CultureInfo.InvariantCulture));
            endDate=Input(DateTime.Today.ToString("dd MMM yyyy",CultureInfo.InvariantCulture));
            startDate.Name="fromDate";endDate.Name="toDate";
            reportType=Options(Choices[0]);
            reportType.Name="reportType";
            var first=Field("From",startDate,7);
            var last=Field("To",endDate,7);
            var type=Field("Report type",reportType,7);
            first.Margin=last.Margin=new Padding(0,0,16,0);
            type.Margin=Padding.Empty;
            startDate.Parent.Height=endDate.Parent.Height=reportType.Parent.Height=44;
            var filters=reportCard.Add(Line(first,last,type),89);
            filters.ColumnStyles[0].Width=28;
            filters.ColumnStyles[1].Width=28;
            filters.ColumnStyles[2].Width=44;
            reportCard.Add(Caption("Report results",19,true),54);
            tableHost=reportCard.Add(new Panel{BackColor=Cream});
            note=reportCard.Add(Caption("Choose a report and select Generate.",13),36);
            note.ForeColor=Muted;
            foreach(var date in new[]{startDate,endDate})
            {
                date.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;GenerateReport(true);}};
                date.TextChanged+=(s,e)=>{
                    ResetResults();
                    note.ForeColor=Muted;
                    note.Text="Select Generate to apply the new dates.";
                };
            }
            reportType.SelectedIndexChanged+=(s,e)=>{
                if(changing || reportType.SelectedIndex<0)return;
                selectedTypes[section]=reportType.SelectedIndex;
                GenerateReport();
            };
            SizeChanged+=(s,e)=>ArrangeReports();
            ArrangeReports();
        }

        private void ArrangeReports()
        {
            int gap=ClientSize.Width<850?18:38;
            int tabWidth=navigation.PreferredSize.Width;
            int width=Math.Max(Math.Max(640,tabWidth+16),ClientSize.Width-gap*2);
            int x=AutoScrollPosition.X+gap,y=AutoScrollPosition.Y;
            bool tall=ClientSize.Height>=795;
            heading.Location=new Point(x-2,y+(tall?45:28));
            bell.Location=new Point(x+width-60,heading.Top+6);
            navigation.Location=new Point(x+6,y+(tall?124:96));
            divider.SetBounds(x,navigation.Top+navigation.PreferredSize.Height+9,tabWidth+16,2);
            bool stack=width<tabWidth+commands.PreferredSize.Width+30;
            commands.Location=new Point(x+width-commands.PreferredSize.Width,stack?divider.Bottom+8:navigation.Top);
            int top=(stack?commands.Top+commands.PreferredSize.Height:divider.Bottom)+12;
            reportCard.SetBounds(x,top,width,Math.Max(370,ClientSize.Height-(top-y)-(tall?50:24)));
        }

        private void ShowSection(int index)
        {
            changing=true;
            section=index;
            for(int i=0;i<Sections.Length;i++)
                navigation.Controls[i].BackColor=i==index?Wine:Color.Transparent;
            reportType.Items.Clear();
            reportType.Items.AddRange(Choices[index]);
            reportType.SelectedIndex=selectedTypes[index];
            changing=false;
            ArrangeReports();
            GenerateReport();
        }

        private void ResetResults()
        {
            currentGrid?.Dispose();
            currentGrid=null;
            output=null;
        }

        private static bool ParseDate(TextBox field,out DateTime value)=>DateTime.TryParseExact(field.Text.Trim(),
            new[]{"d MMM yyyy","d MMMM yyyy","yyyy-MM-dd","M/d/yyyy"},CultureInfo.InvariantCulture,
            DateTimeStyles.AllowWhiteSpaces,out value);

        private void GenerateReport(bool showDialog=false)
        {
            ResetResults();
            note.ForeColor=Wine;
            if(!ParseDate(startDate,out var from) || !ParseDate(endDate,out var to))
            {
                note.Text="Enter both dates using day, month and year, for example 01 Dec 2026.";
                return;
            }
            if(from>to){note.Text="The From date must be on or before the To date.";return;}
            currentReport=reportType.Text;
            try { output=App.Report.ReadPreview(currentReport,from,to); }
            catch(LibraryException ex){note.Text=ex.Message;return;}

            var grid=currentGrid=CreateReportGrid();
            tableHost.Controls.Add(grid);
            grid.ClearSelection();
            int count=output.Lines.Count-(output.TotalRow>=0?1:0);
            note.ForeColor=Muted;
            note.Text=count==0?"No matching records for this period.":ScopeNote(currentReport);
            if(showDialog)ShowGeneratedReport(from,to,count);
        }

        private void ShowGeneratedReport(DateTime from,DateTime to,int count)
        {
            using(var dialog=new Popup(currentReport,Math.Min(1060,Math.Max(720,Width-40)),
                Math.Min(Math.Max(420,Height-60),Math.Min(690,Math.Max(380,300+output.Lines.Count*62)))))
            {
                dialog.Name="generatedReport";
                dialog.Body.Padding=new Padding(24,0,24,12);
                string period=currentReport=="Outstanding fines"
                    ? "As of "+(to>DateTime.Today?DateTime.Today:to).ToString("dd MMM yyyy",CultureInfo.InvariantCulture)
                    : string.Format(CultureInfo.InvariantCulture,"{0:dd MMM yyyy} – {1:dd MMM yyyy}",from,to);
                var summary=dialog.Body.Add(Caption(Sections[section]+"   ·   "+period+"   ·   "+count+
                    (count==1?" record":" records"),15),32);
                summary.ForeColor=Muted;
                var grid=dialog.Body.Add(CreateReportGrid());
                grid.ClearSelection();
                var description=dialog.Body.Add(Caption(note.Text,13),38);
                description.ForeColor=count==0?Wine:Muted;
                var save=Btn("Export CSV",()=>PrintOutput.Export(dialog,currentReport,grid),true);
                save.Enabled=count>0;
                var footer=Buttons(save,Btn("Close",dialog.Close));
                footer.AutoSize=false;
                footer.FlowDirection=FlowDirection.RightToLeft;
                dialog.Body.Add(footer,40);
                DialogBackdrop.Show(this,dialog.ShowDialog,.25);
            }
        }

        private DataGridView CreateReportGrid()
        {
            var columns=ReportRows.Headers[currentReport];
            var grid=Catalog.CatalogGrid(columns);
            grid.Name="reportResults";
            grid.Dock=DockStyle.Fill;
            grid.RowTemplate.MinimumHeight=56;
            grid.DefaultCellStyle.Font=Face(14);
            grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(6,11,4,11);
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            foreach(DataGridViewColumn c in grid.Columns)
            {
                c.SortMode=DataGridViewColumnSortMode.NotSortable;
                c.MinimumWidth=80;
                c.FillWeight=new[]{"Title","Book title","Name","Borrower","Reason","Receipt","Period"}.Contains(c.HeaderText)?150:100;
                if(c.HeaderText=="Receipt"){c.MinimumWidth=145;c.FillWeight=115;}
                if(c.HeaderText=="Method")c.FillWeight=75;
            }
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            if(section==4)
            {
                ChevronColumn(grid);
                grid.CellClick+=(s,e)=>OpenDetail(grid,e.RowIndex);
                grid.KeyDown+=(s,e)=>{
                    if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;OpenDetail(grid,grid.CurrentCell?.RowIndex??-1);}
                };
            }
            foreach(var line in output.Lines) grid.Rows.Add(line.Cast<object>().ToArray());
            if(output.TotalRow>=0)
            {
                var row=grid.Rows[output.TotalRow];
                row.Cells[columns.Length]=new DataGridViewTextBoxCell{Value=""};
                row.MinimumHeight=38;
                row.DefaultCellStyle.Font=Face(13,true);
                grid.CellFormatting+=(s,e)=>{
                    if(e.RowIndex==row.Index)e.CellStyle.BackColor=e.CellStyle.SelectionBackColor=Sand;
                };
            }
            return grid;
        }

        private static string ScopeNote(string report)
        {
            switch(report)
            {
                case "Outstanding fines":return "Unpaid balances as of the To date, including earlier charges.";
                case "Member status":case "Active members":return "Current details for members registered during this period.";
                case "Overdue books":return "Open loans due during this period. Days overdue and estimated fines are calculated today.";
                case "All books":return "Active titles added during this period.";
                case "Available copies":return "Currently available copies acquired during this period.";
                case "Stock verification":return "Copies last verified during this period.";
                case "Lost books":return "Includes copies marked Missing or Lost during stock verification.";
                case "Damaged books":return "Damaged copies by last verification date. Inventory records the condition only.";
                case "Weekly activity":return "Seven-day periods starting on the From date. Only periods with activity are shown.";
                case "Collected payments":case "Fine adjustments":return "Select a row to view details. Preview records last for this session.";
                default:return "Preview data · Changes last for this session.";
            }
        }

        private void OpenDetail(Control source,int index)
        {
            if(output==null || !output.Details.TryGetValue(index,out var fields))return;
            using(var dialog=new Popup(fields[0],632,454))
            {
                dialog.Header.Padding=new Padding(26,14,16,0);
                dialog.Body.Padding=new Padding(28,2,28,12);
                dialog.Body.Add(Caption(fields[1],16),43);
                for(int i=2;i<fields.Length;i+=2)
                {
                    var key=Caption(fields[i],15);
                    key.ForeColor=Muted;
                    var value=Caption(fields[i+1],15,true);
                    value.TextAlign=ContentAlignment.MiddleRight;
                    var pair=Line(key,value);
                    pair.ColumnStyles[0].Width=40;
                    pair.ColumnStyles[1].Width=60;
                    int h=Math.Max(40,value.GetPreferredSize(new Size((int)((dialog.Width-80)*.6),0)).Height+6);
                    dialog.Body.Add(pair,h);
                }
                DialogBackdrop.Show(source,dialog.ShowDialog,.25);
            }
        }
    }
}
