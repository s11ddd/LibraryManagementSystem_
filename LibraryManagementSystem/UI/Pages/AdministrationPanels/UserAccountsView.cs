using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.CatalogPanels;

namespace LibraryManagementSystem.UI.Pages.AdministrationPanels
{
    public partial class UserAccountsView : UserControl
    {
        internal void ResizeForRows()
        {
            int extra = accountsGrid.Rows.Count >= 3 ? 37 : 0;
            accountsGrid.Height = 110 + extra;
            detailsHeading.Top = 176 + extra;
            row1.Top = 212 + extra;
            actions.Top = 287 + extra;
            Height = 322 + extra;
        }

        public UserAccountsView()
        {
            InitializeComponent();
            RoundedCorners.Apply(accountsTab, 7);
            RoundedCorners.Apply(rulesTab, 7);
            RoundedCorners.Apply(usernameBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(roleBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(saveButton, 7);
            CatalogButtonAppearance.StyleDisabledState(saveButton, Color.FromArgb(128, 78, 93));
            RoundedCorners.Apply(addButton, 7);
        }
    }
}
