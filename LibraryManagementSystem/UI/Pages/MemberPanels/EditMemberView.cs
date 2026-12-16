using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class EditMemberView : UserControl
    {
        private readonly NameFields names;

        public EditMemberView()
        {
            InitializeComponent();
            names = new NameFields(this);
            memberType.ReadOnly = fullName.ReadOnly = true;
            memberType.BackColor = memberTypeBox.BackColor = Surface.Sand;
            fullNameLabel.Text = "School ID";
            save.Text = "Save changes";

            RoundedCorners.Apply(fullNameBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(memberTypeBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(phoneBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(emailBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(addressBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(statusBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(expiresBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(standingBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(save, 7);
            RoundedCorners.Apply(cancel, 7);
            save.Click += delegate { SaveRequested?.Invoke(false); };
            cancel.Click += delegate { CancelRequested?.Invoke(); };
        }

        internal void UseDialogActions() => actions.Visible = false;

        internal event Action<bool> SaveRequested;
        internal event Action CancelRequested;

        internal void Display(MemberDetails record)
        {
            names.Display(record.FullName);
            fullName.Text = record.MemberId;
            memberType.Text = record.MemberType;
            phone.Text = record.ContactNumber;
            email.Text = record.Email;
            address.Text = record.Address;
            status.Text = record.Status;
            expires.Text = record.Expires;
            standing.ReadOnly = true;
            standing.Text = record.Standing;
        }

        internal bool TryCopyTo(MemberDetails record)
        {
            if(!names.TryValue(out var fullNameValue))return false;
            record.FullName = fullNameValue;
            record.MemberType = memberType.Text.Trim();
            record.ContactNumber = phone.Text.Trim();
            record.Email = email.Text.Trim();
            record.Address = address.Text.Trim();
            record.Status = status.Text.Trim();
            record.Expires = expires.Text.Trim();
            record.Standing = standing.Text.Trim();
            return true;
        }
    }
}
