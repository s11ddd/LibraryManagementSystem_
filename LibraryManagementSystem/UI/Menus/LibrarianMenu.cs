using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Menus
{
    public partial class LibrarianMenu : UserControl
    {
        public event EventHandler DashboardRequested;
        public event EventHandler CirculationRequested;

        public event EventHandler AdministrationRequested;
        public event EventHandler ReportsRequested;
        public event EventHandler FinesRequested;
        public event EventHandler InventoryRequested;
        public event EventHandler CatalogRequested;
        public event EventHandler MembersRequested;

        internal void SelectPage(bool dashboardSelected, bool circulationSelected, bool membersSelected, bool catalogSelected, bool inventorySelected, bool finesSelected, bool reportsSelected, bool administrationSelected)
        {
            Color active = Color.FromArgb(255, 251, 244);
            Color accent = Color.FromArgb(112, 31, 56);
            void Highlight(Button button, bool selected)
            {
                button.BackColor = selected ? active : Color.Transparent;
                button.ForeColor = selected ? accent : active;
                button.FlatAppearance.MouseOverBackColor = selected ? active : accent;
            }
            Highlight(dashboardButton, dashboardSelected);
            Highlight(circulationButton, circulationSelected);
            Highlight(administrationButton, administrationSelected);
            Highlight(reportsButton, reportsSelected);
            Highlight(finesButton, finesSelected);
            Highlight(inventoryButton, inventorySelected);
            Highlight(catalogButton, catalogSelected);
            Highlight(membersButton, membersSelected);
        }

        public LibrarianMenu()
        {
            InitializeComponent();
            int footerMargin = ClientSize.Height - signoutButton.Bottom;
            ClientSizeChanged += delegate
            {
                signoutButton.Top = Math.Max(administrationButton.Bottom + 12,
                    ClientSize.Height - footerMargin - signoutButton.Height);
            };
            RoundedCorners.Apply(dashboardButton, 7);
            RoundedCorners.Apply(administrationButton, 7);
            administrationButton.Click += delegate { AdministrationRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(reportsButton, 7);
            reportsButton.Click += delegate { ReportsRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(finesButton, 7);
            finesButton.Click += delegate { FinesRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(inventoryButton, 7);
            inventoryButton.Click += delegate { InventoryRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(catalogButton, 7);
            catalogButton.Click += delegate { CatalogRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(membersButton, 7);
            membersButton.Click += delegate { MembersRequested?.Invoke(this, EventArgs.Empty); };
            RoundedCorners.Apply(circulationButton, 7);
            dashboardButton.Click += delegate { DashboardRequested?.Invoke(this, EventArgs.Empty); };
            circulationButton.Click += delegate { CirculationRequested?.Invoke(this, EventArgs.Empty); };
            signoutButton.Click += delegate { FindForm()?.Close(); };
        }
    }
}
