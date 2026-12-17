using System;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.MyAccountPanels;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class MyAccount : UserControl
    {
        internal event Action<bool> CatalogSelectionChanged;

        private readonly BorrowingHistoryView history = new BorrowingHistoryView();
        private readonly MemberFinesView fines = new MemberFinesView();
        private readonly MyReservationsView reservations = new MyReservationsView();
        private readonly MemberCatalogSearchView catalogSearch = new MemberCatalogSearchView();

        public MyAccount()
        {
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if(System.ComponentModel.LicenseManager.UsageMode!=System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeMemberDesk();
                return;
            }
#endif
            records.Columns.Insert(1,new DataGridViewTextBoxColumn{HeaderText="Accession",FillWeight=75});
            AddAccountView(history, "history");
            AddAccountView(fines, "fines");
            AddAccountView(reservations, "reservations");
#if UI_PREVIEW
            reservations.records.Columns.Add(new DataGridViewTextBoxColumn {
                HeaderText="Pickup by", FillWeight=40, SortMode=DataGridViewColumnSortMode.NotSortable });
            var pickupNote=Surface.Caption("Pickup period   ·   Collect by the deadline shown below. Unclaimed copies pass to the next person.");
            pickupNote.SetBounds(24,112,reservations.Width-48,52);
            pickupNote.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;
            reservations.Controls.Add(pickupNote);
#endif
            AddAccountView(catalogSearch, "catalogSearch");
            InitializeMemberCatalog();
            finesHeading.Visible = balance.Visible = false;
            foreach (var view in new Control[]{ currentLoans, history, reservations, fines })
            {
                var label = Surface.Caption(view==currentLoans?"Current loans":view==history?"Borrowing history":
                    view==reservations?"Reservations":"Fines and payments",18,true);
                label.SetBounds(24,0,360,32);
                view.Controls.Add(label);
            }
            Controls.Add(tabs);
            tabs.Controls.Add(ViewFinesButton);
            ViewFinesButton.Text = "Fines";
            SearchCatalogButton.Visible = reservations.BrowseCatalogButton.Visible = false;
            history.CurrentLoansButton.Visible = reservations.CurrentLoansButton.Visible = fines.CurrentLoansButton.Visible = false;
            bell.Name="bell";
            WorkspaceLayout.Attach(this, currentLoans, history, fines, reservations, catalogSearch, titleDetails, reserveTitle, reservationConfirmed);
            RoundedCorners.Apply(currentLoans, 12);
            foreach (Control item in new Control[] { CurrentLoansButton, HistoryButton, ReservationsButton, SearchCatalogButton, ViewFinesButton })
                RoundedCorners.Apply(item, 7);
            CurrentLoansButton.Click += delegate { OpenCurrentLoans(); };
            HistoryButton.Click += delegate { RefreshAccount(); ShowPanel(history, "Borrowing history"); };
            ReservationsButton.Click += delegate { RefreshReservations(); ShowPanel(reservations, "My reservations"); };
            ViewFinesButton.Click += delegate { RefreshAccount(); ShowPanel(fines, "My fines"); };
            SearchCatalogButton.Click += delegate { OpenCatalog(); };
            reservations.BrowseCatalogButton.Click += delegate { OpenCatalog(); };
            reservations.CurrentLoansButton.Click += delegate { OpenCurrentLoans(); };
            history.CurrentLoansButton.Click += delegate { OpenCurrentLoans(); };
            fines.CurrentLoansButton.Click += delegate { OpenCurrentLoans(); };
        }

        private void AddAccountView(UserControl view, string name)
        {
            view.Name = name;
            view.SetBounds(currentLoans.Left, currentLoans.Top, currentLoans.Width, view.Height);
            view.Anchor = currentLoans.Anchor;
            view.Visible = false;
            Controls.Add(view);
            RoundedCorners.Apply(view, 12);
        }

        internal void OpenCurrentLoans()
        {
#if UI_PREVIEW
            if(memberTabs!=null){ShowMemberTab(0);return;}
#endif
            RefreshAccount();
            ShowPanel(currentLoans,"My account");
        }
        private void RefreshAccount()
        {
            var loans = Services.App.Member.MyLoans();
            var charges = Services.App.Fine.Charges();
            records.Rows.Clear();
            history.records.Rows.Clear();
            foreach (System.Data.DataRow row in loans.Rows)
            {
                var due = (DateTime)row["due_on"];
                if (row.IsNull("returned_at"))
                    records.Rows.Add(row["title"],row["accession_number"],due.ToString("yyyy-MM-dd"),due.Date<DateTime.Today?"Overdue":"On loan");
                history.records.Rows.Add(row["title"],Services.MemberService.Date(row["checked_out_at"]),
                    row.IsNull("returned_at")?"On loan":Services.MemberService.Date(row["returned_at"]));
            }
            fines.records.Rows.Clear();
            decimal total=0;
            foreach (var charge in charges)
            {
                fines.records.Rows.Add(charge.Description,Surface.Money(charge.Balance),"Unpaid");
                total+=charge.Balance;
            }
            fines.balance.Text="Outstanding balance   ·   "+Surface.Money(total);
            RefreshReservations();
        }

        internal void OpenCatalog()
        {
#if UI_PREVIEW
            if(memberTabs!=null){ShowMemberTab(4);return;}
#endif
            RefreshReservations();
            SetCatalogTitles(Services.App.Catalog.Catalog());
            ShowPanel(catalogSearch,"Search catalog");
        }

        private void ShowPanel(Control selected, string title)
        {
            foreach (Control child in Controls)
                if (child == currentLoans || child is UserControl) child.Visible = child == selected;
            int index = Array.IndexOf(new Control[]{currentLoans, history, reservations, fines}, selected);
            tabs.Visible = index >= 0;
            heading.Text = index >= 0 ? "My account" : "Catalog";
            for (int i=0;i<tabs.Controls.Count;i++)
            {
                tabs.Controls[i].BackColor = i==index ? Surface.Wine : System.Drawing.Color.Transparent;
                tabs.Controls[i].ForeColor = Surface.Cream;
            }
            CatalogSelectionChanged?.Invoke(selected == catalogSearch || selected == titleDetails || selected == reserveTitle || selected == reservationConfirmed);
        }
    }
}
