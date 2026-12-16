using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Dashboard : UserControl
    {
        private readonly int cardsRightInset;
        private readonly int totalsRightInset;
        private readonly int overdueRightInset;
        public event EventHandler ReportsRequested;
        public event EventHandler CirculationRequested;

        public Dashboard()
        {
            DoubleBuffered = true;
            InitializeComponent();
            cardsRightInset = ClientSize.Width - dailyCards.Right;
            totalsRightInset = ClientSize.Width - totalsPanel.Right;
            overdueRightInset = ClientSize.Width - overduePanel.Right;
            dailyCards.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            totalsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            overduePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Notices.Attach(notifications);
            TableAppearance.FitLabels(this);
            TableAppearance.Apply(loanTable, dividersOnly: true);
            SizeChanged += delegate { ResizeLoans(); };
            Load += delegate
            {
                var form = FindForm();
                if (form != null) form.Resize += delegate { ResizeLoans(); };
            };
            ResizeLoans();
            reportsButton.Click += delegate { ReportsRequested?.Invoke(this, EventArgs.Empty); };
            circulationButton.Click += delegate { CirculationRequested?.Invoke(this, EventArgs.Empty); };
            foreach (Panel card in new[] { checkoutsCard, returnsCard, loansCard, overdueCard })
                RoundedCorners.Apply(card, 11, Color.FromArgb(160, 255, 251, 244));
            RoundedCorners.Apply(totalsPanel, 11);
            RoundedCorners.Apply(overduePanel, 11);
            RoundedCorners.Apply(circulationButton, 6);
            RoundedCorners.Apply(reportsButton, 6);
        }

        internal void RefreshData()
        {
            var counts = Services.App.Report.Totals();
            var labels = new[] { checkoutsValue,returnsValue,loansValue,overdueValue,membersValue,titlesValue,pendingValue };
            for (int i=0; i<labels.Length; i++) labels[i].Text = counts[i].ToString();
            loanTable.Rows.Clear();
            foreach (DataRow row in Services.App.Report.Generate("Overdue loans",null,null,null,null).Rows)
                loanTable.Rows.Add(row[0],row[1],Services.MemberService.Date(row[2]));
        }

        private void ResizeLoans()
        {
            if (ClientSize.Width == 0 || FindForm()?.WindowState == FormWindowState.Minimized) return;
            dailyCards.Width = Math.Max(0, ClientSize.Width - dailyCards.Left - cardsRightInset);
            totalsPanel.Width = Math.Max(0, ClientSize.Width - totalsPanel.Left - totalsRightInset);
            overduePanel.Width = Math.Max(0, ClientSize.Width - overduePanel.Left - overdueRightInset);
            reportsButton.Left = notifications.Left - 8 - reportsButton.Width;
            circulationButton.Left = reportsButton.Left - 9 - circulationButton.Width;
            heading.Width = circulationButton.Left - heading.Left - 4;
            overduePanel.Height = Math.Max(170, ClientSize.Height - overduePanel.Top - 34);
            loanTable.Height = overduePanel.Height - loanTable.Top - 19;
        }
    }
}
