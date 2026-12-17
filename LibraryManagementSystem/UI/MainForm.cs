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

#if UI_PREVIEW
        internal void OpenNotice(NoticeTarget target)
        {
            if(memberAccount!=null) { memberAccount.OpenNotice(target); return; }
            switch(target)
            {
                case NoticeTarget.Inventory: OpenInventory(); break;
                case NoticeTarget.Members: OpenMembers(); break;
                case NoticeTarget.Reservations:
                    if(ShowPage(circulation))circulation.OpenReservations();
                    break;
            }
        }
#endif
        private void OpenMembers() { if (ShowPage(members)) members.ShowDirectory(); }
        private void OpenCatalog() { if (ShowPage(catalog)) catalog.Reload(); }
        private void OpenInventory() { if (ShowPage(inventory)) inventory.SetTitles(Services.App.Catalog.Catalog()); }
        private void OpenFines() { if (ShowPage(fines)) fines.OpenLookup(); }

        public MainForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                // Keep the normal, resizable window within the desktop work area.
                var area = Screen.FromPoint(Cursor.Position).WorkingArea;
                var preferred = SizeFromClientSize(new Size(1575, 904));
                int width = Math.Max(Width, (int)Math.Round(area.Width * .83));
                int height = Math.Max(Height, (int)Math.Round(area.Height * .90));
                Size = new Size(Math.Min(preferred.Width, Math.Min(width, area.Width)),
                                Math.Min(preferred.Height, Math.Min(height, area.Height)));
            }
            menu.DashboardRequested += delegate { dashboard.RefreshData(); ShowPage(dashboard); };
            menu.CirculationRequested += delegate { ShowPage(circulation); };
            dashboard.CirculationRequested += delegate { ShowPage(circulation); };
            menu.AdministrationRequested += delegate { if (ShowPage(administration)) administration.OpenRules(); };
            menu.ReportsRequested += OpenReports;
            dashboard.ReportsRequested += OpenReports;
            menu.FinesRequested += delegate { OpenFines(); };
            circulation.PaymentRequested += delegate { if (ShowPage(fines)) fines.OpenCharge(circulation.ReturnCharge); };
            menu.InventoryRequested += delegate { OpenInventory(); };
#if UI_PREVIEW
            catalog.InventoryRequested += title => {
                if (!ShowPage(inventory)) return;
                inventory.SetTitles(Services.App.Catalog.Catalog());
                inventory.FindTitle(title);
            };
#endif
            menu.CatalogRequested += delegate { OpenCatalog(); };
            menu.MembersRequested += delegate { OpenMembers(); };
            members.CirculationRequested += delegate(Pages.MemberCirculationAction action, MemberDetails member)
            {
                if (ShowPage(circulation)) circulation.OpenForMember(action, member);
            };
        }

        private void OpenReports(object sender, EventArgs e)
        {
            if (ShowPage(reports)) reports.OpenCirculation();
        }

        private bool HasChanges =>
            (administration.Visible && administration.HasChanges) ||
            (members.Visible && members.HasChanges) ||
            (catalog.Visible && catalog.HasChanges) ||
            (inventory.Visible && inventory.HasChanges) ||
            (circulation.Visible && circulation.HasChanges) ||
            (fines.Visible && fines.HasChanges);

        private bool signingOut;

        internal void RequestSignOut()
        {
            string message = HasChanges ? "Discard unsaved changes and sign out of your account?" :
                "Are you sure you want to sign out of your account?";
            if (!Dialogs.ConfirmationDialog.Ask(this, "Sign out?", message, "Sign out")) return;
            signingOut = true;
            Close();
            signingOut = false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!signingOut && e.CloseReason == CloseReason.UserClosing && HasChanges &&
                !Dialogs.ConfirmationDialog.Ask(this, "Exit application",
                    "Discard unsaved changes and close the application?", "Discard and exit"))
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private bool ShowPage(Control selected)
        {
            if (HasChanges)
            {
                if (!EditSnapshot.ConfirmLeave(this)) return false;
                if (administration.Visible) administration.DiscardChanges();
                if (circulation.Visible) circulation.DiscardChanges();
                // The other pages reload their editors when opened.
            }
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
                return true;
            }
            menu.SelectPage(selected == dashboard, selected == circulation, selected == members, selected == catalog, selected == inventory, selected == fines, selected == reports, selected == administration);
            return true;
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
