using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.CatalogPanels;

namespace LibraryManagementSystem.UI.Pages.AdministrationPanels
{
    public partial class UserAccountsView : UserControl
    {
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
