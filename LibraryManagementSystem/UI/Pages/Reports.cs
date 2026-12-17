using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Reports : UserControl
    {
        private UserControl currentView;
        private DataGridView currentGrid;
        private string currentReport;
        private readonly Button export = new Button { Text="Export CSV", AutoSize=true };
        private readonly Button print = new Button { Text="Print", AutoSize=true };

        public event EventHandler<ReportRequestEventArgs> ReportRequested;

#if UI_PREVIEW
        public Reports() : this(Services.App.Report) { }

        // DIP - Accept a report reader without tying the screen to MySQL.
        internal Reports(Services.IReportReader reader)
        {
            this.reader = reader ?? throw new ArgumentNullException(nameof(reader));
#else
        public Reports()
        {
#endif
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeReportDesk();
                return;
            }
#endif
            foreach (var button in new[] { export,print })
            {
                button.Font = circulationTab.Font;
                button.ForeColor = circulationTab.ForeColor;
                button.BackColor = circulationTab.BackColor;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.MinimumSize = new Size(70,35);
                workspace.Controls.Add(button);
                RoundedCorners.Apply(button,7);
            }
            export.Click += delegate { PrintOutput.Export(this,currentReport,currentGrid); };
            print.Click += delegate { PrintOutput.Preview(this,currentReport,currentGrid); };
            Surface.SelectField(circulation.memberTypeField,"All types","Student","Faculty");
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            foreach (var button in new[] { circulationTab, membersTab, collectionTab, statisticsTab })
                RoundedCorners.Apply(button, 7);
            circulationTab.Click += delegate { OpenCirculation(); };
            membersTab.Click += delegate { SelectReport(members, members.results, "Member reports", members.reportNameField.Text); };
            collectionTab.Click += delegate { SelectReport(collection, collection.results, "Collection reports", collection.reportNameField.Text); };
            statisticsTab.Click += delegate { SelectReport(statistics, statistics.results, "Usage statistics", statistics.reportNameField.Text); };
            foreach (var button in new[] { circulation.generate, members.generate, collection.generate, statistics.generate })
                button.Click += delegate { Generate(); };
            foreach (var field in new[] { circulation.memberTypeField, circulation.fromDateField, circulation.throughDateField,
                members.periodField, collection.periodField, statistics.periodField })
                field.TextChanged += delegate { ClearOutput(); };
            OpenCirculation();
        }

        internal void OpenCirculation()
        {
#if UI_PREVIEW
            if (reportCard!=null) { ShowSection(0); return; }
#endif
            SelectReport(circulation, circulation.results, "Reports", circulation.reportNameField.Text);
        }

        private void SelectReport(UserControl view, DataGridView grid, string caption, string report)
        {
            currentView = view;
            currentGrid = grid;
            currentReport = report;
            heading.Text = "Reports";
            var buttons = new[] { circulationTab, membersTab, collectionTab, statisticsTab };
            var views = new UserControl[] { circulation, members, collection, statistics };
            for (int i = 0; i < buttons.Length; i++)
            {
                bool selected = views[i] == view;
                views[i].Visible = selected;
                buttons[i].BackColor = selected ? Surface.Wine : Color.Transparent;
                buttons[i].ForeColor = Surface.Cream;
            }
            ClearOutput();
        }

        private void ClearOutput()
        {
            currentGrid.Rows.Clear();
            SetOutput(false);
        }

        private void Generate()
        {
            var request = new ReportRequestEventArgs(currentReport);
            if (currentView == circulation)
            {
                request.MemberType = circulation.memberTypeField.Text.Trim();
                request.From = circulation.fromDateField.Text.Trim();
                request.Through = circulation.throughDateField.Text.Trim();
            }
            else
            {
                var field = currentView == members ? members.periodField :
                    currentView == collection ? collection.periodField : statistics.periodField;
                request.Period = field.Text.Trim();
            }
            foreach (DataGridViewColumn column in currentGrid.Columns)
                request.Results.Columns.Add(column.HeaderText, typeof(object));
            Services.IReportService service = Services.App.Report;
            var data = service.Generate(request.Report,request.From,request.Through,request.Period,request.MemberType);
            foreach (DataRow result in data.Rows) request.Results.Rows.Add(result.ItemArray);
            ReportRequested?.Invoke(this, request);
            currentGrid.Rows.Clear();
            foreach (DataRow row in request.Results.Rows) currentGrid.Rows.Add(row.ItemArray);
            currentGrid.ClearSelection();
            SetOutput(true);
        }

        private void SetOutput(bool generated)
        {
            export.Visible = print.Visible = generated && currentGrid.Rows.Count > 0;
            confirmation.Text = "Report generated · " + currentGrid.Rows.Count + " rows";
            confirmation.Visible = generated;
        }
    }

    public sealed class ReportRequestEventArgs : EventArgs
    {
        internal ReportRequestEventArgs(string report) { Report = report; }
        public string Report { get; }
        public string MemberType { get; internal set; }
        public string From { get; internal set; }
        public string Through { get; internal set; }
        public string Period { get; internal set; }
        public DataTable Results { get; } = new DataTable();
    }
}
