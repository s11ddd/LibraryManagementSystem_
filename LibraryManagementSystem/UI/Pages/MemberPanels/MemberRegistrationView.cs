using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class MemberRegistrationView : UserControl
    {
        public MemberRegistrationView()
        {
            InitializeComponent();
            RoundedCorners.Apply(identifierBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(memberTypeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(fullNameBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(emailBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(addressBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(phoneBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(registeredBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(expiresBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(save, 7);
            RoundedCorners.Apply(cancel, 7);
            RoundedCorners.Apply(saveLogin, 7);
            save.Visible = false;
            cancel.Click += delegate { CancelRequested?.Invoke(); };
            saveLogin.Click += delegate { SaveRequested?.Invoke(); };
        }

        internal event Action SaveRequested;
        internal event Action CancelRequested;

        internal void SetMemberTypes(System.Collections.Generic.IEnumerable<string> types)
        {
            memberType.Items.Clear();
            foreach (var type in types)
                if (type == "Student" || type == "Faculty") memberType.Items.Add(type);
            memberType.SelectedItem = memberType.Items.Contains("Student") ? "Student" : null;
        }

        internal void Display(MemberDetails record)
        {
            SetMemberTypes(Services.App.Member.SelectableMemberTypes());
            identifier.Text = record.MemberId;
            if (record.MemberType != null && memberType.Items.Contains(record.MemberType))
                memberType.SelectedItem = record.MemberType;
            fullName.Text = record.FullName;
            email.Text = record.Email;
            address.Text = record.Address;
            phone.Text = record.ContactNumber;
            registered.Text = record.Registered;
            expires.Text = record.Expires;
        }

        internal void CopyTo(MemberDetails record)
        {
            record.MemberId = identifier.Text.Trim();
            record.MemberType = memberType.SelectedItem?.ToString();
            record.FullName = fullName.Text.Trim();
            record.Email = email.Text.Trim();
            record.Address = address.Text.Trim();
            record.ContactNumber = phone.Text.Trim();
            record.Registered = registered.Text.Trim();
            record.Expires = expires.Text.Trim();
        }
    }
}
