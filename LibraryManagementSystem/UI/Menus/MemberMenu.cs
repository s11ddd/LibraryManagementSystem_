using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Menus
{
    internal enum MemberSection { MyAccount, Catalog }

    public partial class MemberMenu : UserControl
    {
        internal event Action<MemberSection> PageRequested;
        private readonly Font selectedFont;

        public MemberMenu()
        {
            DoubleBuffered = true;
            InitializeComponent();
            Sidebar.Configure(this, signoutButton);
            selectedFont = accountButton.Font;
            RoundedCorners.Apply(accountButton, 7);
            RoundedCorners.Apply(catalogButton, 7);
            accountButton.Click += delegate { RequestPage(MemberSection.MyAccount); };
            catalogButton.Click += delegate { RequestPage(MemberSection.Catalog); };
            signoutButton.Click += delegate { FindForm()?.Close(); };
            SelectSection(MemberSection.MyAccount);
        }

        private void RequestPage(MemberSection section)
        {
            SelectSection(section);
            PageRequested?.Invoke(section);
        }

        internal void SelectSection(MemberSection section)
        {
            Highlight(accountButton, section == MemberSection.MyAccount);
            Highlight(catalogButton, section == MemberSection.Catalog);
        }

        private void Highlight(Button button, bool selected)
        {
            Color cream = Color.FromArgb(255, 251, 244);
            Color burgundy = Color.FromArgb(112, 31, 56);
            button.BackColor = selected ? cream : Color.Transparent;
            button.ForeColor = selected ? burgundy : cream;
            button.Font = selected ? selectedFont : signoutButton.Font;
            button.FlatAppearance.MouseOverBackColor = selected ? cream : burgundy;
        }
    }
}
