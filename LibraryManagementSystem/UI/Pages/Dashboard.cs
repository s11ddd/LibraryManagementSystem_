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
        public event EventHandler ReportsRequested;
        public event EventHandler CirculationRequested;

        public Dashboard()
        {
            DoubleBuffered = true;
            InitializeComponent();
            TableAppearance.Apply(loanTable, dividersOnly: true);
            SizeChanged += delegate { ResizeLoans(); };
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

        private void ResizeLoans()
        {
            reportsButton.Left = notifications.Left - 8 - reportsButton.Width;
            circulationButton.Left = reportsButton.Left - 9 - circulationButton.Width;
            heading.Width = circulationButton.Left - heading.Left - 4;
            overduePanel.Height = Math.Max(170, ClientSize.Height - overduePanel.Top - 34);
            loanTable.Height = overduePanel.Height - loanTable.Top - 19;
        }
    }
}
