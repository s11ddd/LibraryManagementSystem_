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

        public event EventHandler<ReportRequestEventArgs> ReportRequested;

        public Reports()
        {
            InitializeComponent();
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
            SelectReport(circulation, circulation.results, "Reports", circulation.reportNameField.Text);
        }

        private void SelectReport(UserControl view, DataGridView grid, string caption, string report)
        {
            currentView = view;
            currentGrid = grid;
            currentReport = report;
            heading.Text = caption;
            foreach (var section in new UserControl[] { circulation, members, collection, statistics })
                section.Visible = section == view;
            bool onCirculation = view == circulation;
            circulationTab.BackColor = onCirculation ? Color.FromArgb(246, 236, 226) : Color.FromArgb(112, 31, 56);
            circulationTab.ForeColor = onCirculation ? Color.FromArgb(112, 31, 56) : Color.FromArgb(255, 251, 244);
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
            ReportRequested?.Invoke(this, request);
            currentGrid.Rows.Clear();
            foreach (DataRow row in request.Results.Rows) currentGrid.Rows.Add(row.ItemArray);
            currentGrid.ClearSelection();
            SetOutput(true);
        }

        private void SetOutput(bool generated)
        {
            confirmation.Visible = generated;
            tabs.Top = generated ? 74 : 25;
            currentView.Top = tabs.Bottom + 16;
            workspace.Height = currentView.Bottom + 24;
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
