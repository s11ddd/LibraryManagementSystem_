using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Menus
{
    internal enum StaffSection { Circulation, Members, Catalog, Inventory, Fines }

    public partial class StaffMenu : UserControl
    {
        internal event Action<StaffSection> PageRequested;
        private readonly Dictionary<StaffSection, Button> buttons;
        private readonly Font activeFont;

        public StaffMenu()
        {
            DoubleBuffered = true;
            InitializeComponent();
            Sidebar.Configure(this, signoutButton);
            activeFont = new Font(circulationButton.Font, FontStyle.Bold);
            Disposed += delegate { activeFont.Dispose(); };
            buttons = new Dictionary<StaffSection, Button>
            {
                { StaffSection.Circulation, circulationButton },
                { StaffSection.Members, membersButton },
                { StaffSection.Catalog, catalogButton },
                { StaffSection.Inventory, inventoryButton },
                { StaffSection.Fines, finesButton }
            };
            foreach (var item in buttons)
            {
                RoundedCorners.Apply(item.Value, 7);
                item.Value.Click += delegate { PageRequested?.Invoke(item.Key); };
            }
            signoutButton.Click += delegate { FindForm()?.Close(); };
            SelectSection(StaffSection.Circulation);
        }

        internal void SelectSection(StaffSection section)
        {
            Color cream = Color.FromArgb(255, 251, 244);
            Color burgundy = Color.FromArgb(112, 31, 56);
            foreach (var item in buttons)
            {
                bool selected = item.Key == section;
                Button button = item.Value;
                button.BackColor = selected ? cream : Color.Transparent;
                button.ForeColor = selected ? burgundy : cream;
                button.Font = selected ? activeFont : signoutButton.Font;
                button.FlatAppearance.MouseOverBackColor = selected ? cream : burgundy;
            }
        }
    }
}
