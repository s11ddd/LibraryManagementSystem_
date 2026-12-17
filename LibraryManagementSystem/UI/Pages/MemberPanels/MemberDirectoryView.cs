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
            searchLabel.Text = "Find a member by name or school ID";
            directoryLayout.ColumnCount=2;
            directoryLayout.ColumnStyles[0].Width=72;
            directoryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,28));
            directoryLayout.RowStyles[0].Height=29;
            directoryLayout.RowStyles[1].Height=44;
            directoryLayout.SetColumnSpan(directory,2);
            searchLabel.Font=Surface.Face(13,true);
            searchLabel.Margin=new Padding(0,0,0,8);
            searchBox.Margin=new Padding(0,0,16,0);
            searchBox.Padding=new Padding(11,(44-search.PreferredHeight)/2,11,0);
            var label=Surface.Caption("Member type",13,true);
            label.Dock=DockStyle.Fill;
            label.Margin=searchLabel.Margin;
            directoryLayout.Controls.Add(label,1,0);
            filter=Surface.Options(new[]{"All types","Student","Faculty"});
            filter.Name="memberTypeFilter";
            filter.AccessibleName=label.Text;
            filter.BackColor=searchBox.BackColor;
            filter.Cursor=Cursors.Hand;
            var box=new Panel {Dock=DockStyle.Fill,Margin=Padding.Empty,
                BackColor=searchBox.BackColor,Cursor=Cursors.Hand};
            box.Controls.Add(filter);
            void FitFilter() => filter.SetBounds(8,(box.Height-filter.Height)/2,
                Math.Max(20,box.Width-16),filter.Height);
            box.Resize+=(s,e)=>FitFilter();
            directoryLayout.Controls.Add(box,1,1);
            FitFilter();
            RoundedCorners.ApplyInput(box);
            filter.SelectedIndexChanged+=(s,e)=>RefreshResults();
            directoryDisplayName.HeaderText = "Name";
            directory.Columns.Insert(0,new DataGridViewTextBoxColumn {HeaderText="School ID", FillWeight=72});
            directory.Columns.Add(new DataGridViewTextBoxColumn {HeaderText="On loan", FillWeight=58});
            Surface.ChevronColumn(directory);
            RoundedCorners.ApplyInput(searchBox);
            register.BackColor=Surface.Wine;
            register.ForeColor=Surface.Cream;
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

        private readonly ComboBox filter;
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
                if (filter.SelectedIndex>0 && member.MemberType!=filter.Text) continue;
                if (member.DisplayName.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    (member.CardNumber ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) < 0) continue;
                int index = directory.Rows.Add(member.MemberId, member.FullName, member.MemberType,
                    member.OverdueLoans.Count>0?"Overdue":member.Status,
                    member.BorrowingHistory.FindAll(l=>l.DueDate.EndsWith("(open)")).Count);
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
