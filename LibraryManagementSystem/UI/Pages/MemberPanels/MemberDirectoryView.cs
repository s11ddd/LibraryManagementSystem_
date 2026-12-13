using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class MemberDirectoryView : UserControl
    {
        public MemberDirectoryView()
        {
            InitializeComponent();
            RoundedCorners.Apply(searchBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(register, 7);
            search.TextChanged += delegate { RefreshResults(); };
            register.Click += delegate { RegisterRequested?.Invoke(); };
            directory.CellClick += delegate(object sender, DataGridViewCellEventArgs e) { OpenRow(e.RowIndex); };
            directory.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == Keys.Enter && directory.CurrentRow != null) {
                    e.Handled = e.SuppressKeyPress = true;
                    OpenRow(directory.CurrentRow.Index);
                }
            };
        }

        private System.Collections.Generic.IEnumerable<MemberDetails> records = new MemberDetails[0];
        internal event Action RegisterRequested;
        internal event Action<MemberDetails> MemberSelected;

        internal void SetRecords(System.Collections.Generic.IEnumerable<MemberDetails> members)
        {
            records = members;
            RefreshResults();
        }

        private void RefreshResults()
        {
            string query = search.Text.Trim();
            directory.Rows.Clear();
            foreach (var member in records)
            {
                if (member.DisplayName.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    (member.CardNumber ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0) continue;
                int index = directory.Rows.Add(member.DisplayName, member.MemberType, member.Status);
                directory.Rows[index].Tag = member;
            }
            directory.ClearSelection();
        }

        private void OpenRow(int index)
        {
            if (index >= 0 && directory.Rows[index].Tag is MemberDetails member)
                MemberSelected?.Invoke(member);
        }
    }
}
