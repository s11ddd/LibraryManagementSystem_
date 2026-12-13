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
            AddAccountView(history, "history");
            AddAccountView(fines, "fines");
            AddAccountView(reservations, "reservations");
            AddAccountView(catalogSearch, "catalogSearch");
            InitializeMemberCatalog();
            WorkspaceLayout.Attach(this, currentLoans, history, fines, reservations, catalogSearch, titleDetails, reserveTitle, reservationConfirmed);
            RoundedCorners.Apply(currentLoans, 12);
            foreach (Control item in new Control[] { CurrentLoansButton, HistoryButton, ReservationsButton, balance, SearchCatalogButton, ViewFinesButton })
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

        internal void OpenCurrentLoans() { RefreshAccount(); ShowPanel(currentLoans, "My account"); }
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
                    records.Rows.Add(row["title"],due.ToString("yyyy-MM-dd"),due.Date<DateTime.Today?"Overdue":"On loan");
                history.records.Rows.Add(row["title"],Services.MemberService.Date(row["checked_out_at"]),
                    row.IsNull("returned_at")?"On loan":Services.MemberService.Date(row["returned_at"]));
            }
            fines.records.Rows.Clear();
            decimal total=0;
            foreach (var charge in charges)
            {
                fines.records.Rows.Add(charge.Description,charge.Balance.ToString("0.00"),"Unpaid");
                total+=charge.Balance;
            }
            balance.Text=fines.balance.Text="Balance  "+total.ToString("0.00");
            RefreshReservations();
        }

        internal void OpenCatalog() { RefreshReservations(); SetCatalogTitles(Services.App.Catalog.Catalog()); ShowPanel(catalogSearch, "Search catalog"); }

        private void ShowPanel(Control selected, string title)
        {
            foreach (Control child in Controls)
                if (child == currentLoans || child is UserControl) child.Visible = child == selected;
            heading.Text = title;
            CatalogSelectionChanged?.Invoke(selected == catalogSearch || selected == titleDetails || selected == reserveTitle || selected == reservationConfirmed);
        }
    }
}
