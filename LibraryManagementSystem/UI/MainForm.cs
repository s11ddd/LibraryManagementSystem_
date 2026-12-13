using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI
{
    public partial class MainForm : Form
    {
        private Pages.MyAccount memberAccount;

        internal void RefreshHome()
        {
            if (memberAccount != null) memberAccount.OpenCurrentLoans();
            else if (staffMenu == null) dashboard.RefreshData();
        }

        private Menus.StaffMenu staffMenu;

        // Paint the sidebar, page and nested controls together so switching
        // pages never exposes the host background between child repaints.
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_COMPOSITED = 0x02000000;
                var parameters = base.CreateParams;
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                    parameters.ExStyle |= WS_EX_COMPOSITED;
                return parameters;
            }
        }

        internal static MainForm CreateMember()
        {
            var form = new MainForm();
            form.SuspendLayout();
            form.menu.Visible = false;
            form.dashboard.Visible = false;
            var navigation = new Menus.MemberMenu { Dock = DockStyle.Left };
            var account = new Pages.MyAccount { Dock = DockStyle.Fill };
            form.Controls.Add(navigation);
            form.Controls.SetChildIndex(navigation, form.Controls.GetChildIndex(form.menu));
            form.memberAccount = account;
            form.pageHost.Controls.Add(account);
            account.BringToFront();
            navigation.PageRequested += section =>
            {
                if (section == Menus.MemberSection.Catalog) account.OpenCatalog();
                else account.OpenCurrentLoans();
            };
            account.CatalogSelectionChanged += catalogSelected =>
                navigation.SelectSection(catalogSelected ? Menus.MemberSection.Catalog : Menus.MemberSection.MyAccount);
            form.Text = "Library Management System — Library Member";
            form.ResumeLayout(true);
            return form;
        }

        public MainForm(bool staff) : this()
        {
            if (!staff) return;
            staffMenu = new Menus.StaffMenu { Dock = DockStyle.Left, Width = menu.Width };
            SuspendLayout();
            menu.Visible = false;
            Controls.Add(staffMenu);
            Controls.SetChildIndex(staffMenu, Controls.GetChildIndex(menu));
            staffMenu.PageRequested += OpenStaffPage;
            Text = "Library Management System — Library Staff";
            ShowPage(circulation);
            ResumeLayout(true);
        }

        private void OpenStaffPage(Menus.StaffSection section)
        {
            switch (section)
            {
                case Menus.StaffSection.Circulation: ShowPage(circulation); break;
                case Menus.StaffSection.Members: OpenMembers(); break;
                case Menus.StaffSection.Catalog: OpenCatalog(); break;
                case Menus.StaffSection.Inventory: OpenInventory(); break;
                case Menus.StaffSection.Fines: OpenFines(); break;
            }
        }

        private void OpenMembers() { ShowPage(members); members.ShowDirectory(); }
        private void OpenCatalog() { ShowPage(catalog); catalog.Reload(); }
        private void OpenInventory() { ShowPage(inventory); inventory.SetTitles(Services.App.Catalog.Catalog()); }
        private void OpenFines() { ShowPage(fines); fines.OpenLookup(); }

        public MainForm()
        {
            InitializeComponent();
            menu.DashboardRequested += delegate { dashboard.RefreshData(); ShowPage(dashboard); };
            menu.CirculationRequested += delegate { ShowPage(circulation); };
            dashboard.CirculationRequested += delegate { ShowPage(circulation); };
            menu.AdministrationRequested += delegate { ShowPage(administration); administration.OpenRules(); };
            menu.ReportsRequested += OpenReports;
            dashboard.ReportsRequested += OpenReports;
            menu.FinesRequested += delegate { OpenFines(); };
            circulation.PaymentRequested += delegate { ShowPage(fines); fines.OpenCharge(circulation.ReturnCharge); };
            menu.InventoryRequested += delegate { OpenInventory(); };
            menu.CatalogRequested += delegate { OpenCatalog(); };
            menu.MembersRequested += delegate { OpenMembers(); };
            members.CirculationRequested += delegate(Pages.MemberCirculationAction action, MemberDetails member)
            {
                ShowPage(circulation);
                circulation.OpenForMember(action, member);
            };
        }

        private void OpenReports(object sender, EventArgs e)
        {
            ShowPage(reports);
            reports.OpenCirculation();
        }

        private void ShowPage(Control selected)
        {
            pageHost.SuspendLayout();
            try
            {
                selected.Visible = true;
                foreach (Control page in pageHost.Controls)
                    if (page != selected) page.Visible = false;
            }
            finally
            {
                pageHost.ResumeLayout(true);
            }
            if (staffMenu != null)
            {
                var section = selected == members ? Menus.StaffSection.Members :
                    selected == catalog ? Menus.StaffSection.Catalog :
                    selected == inventory ? Menus.StaffSection.Inventory :
                    selected == fines ? Menus.StaffSection.Fines : Menus.StaffSection.Circulation;
                staffMenu.SelectSection(section);
                return;
            }
            menu.SelectPage(selected == dashboard, selected == circulation, selected == members, selected == catalog, selected == inventory, selected == fines, selected == reports, selected == administration);
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
