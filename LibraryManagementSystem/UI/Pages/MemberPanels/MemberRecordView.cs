using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class MemberRecordView : UserControl
    {
        public MemberRecordView()
        {
            InitializeComponent();
            RoundedCorners.Apply(memberBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(membershipBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(emailBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(expiresBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(edit, 7);
            RoundedCorners.Apply(checkout, 7);
            edit.Click += delegate { EditRequested?.Invoke(); };
            checkout.Click += delegate { CheckoutRequested?.Invoke(); };
        }

        internal event Action EditRequested;
        internal event Action CheckoutRequested;
        internal void Display(MemberDetails record)
        {
            member.Text = record.DisplayName;
            membership.Text = string.Join(" · ", System.Linq.Enumerable.Where(new[] { record.Status, record.MemberType, record.Standing }, value => !string.IsNullOrWhiteSpace(value)));
            email.Text = record.Email;
            expires.Text = record.Expires;
            history.DataSource = record.BorrowingHistory;
            history.ClearSelection();
        }
    }
}
