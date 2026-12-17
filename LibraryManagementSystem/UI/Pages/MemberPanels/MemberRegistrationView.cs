using LibraryManagementSystem.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MemberPanels
{
    public partial class MemberRegistrationView : UserControl
    {
        private readonly NameFields names;
        private readonly RequiredField schoolId;

        public MemberRegistrationView()
        {
            InitializeComponent();
            names = new NameFields(this);
            identifierLabel.Text = "School ID";
            identifier.ReadOnly = false;
            schoolId=new RequiredField(identifier,identifierLabel);
            registered.ReadOnly = true;
            memberType.ReadOnly = true;
            Surface.SelectField(memberType,"Student","Faculty");
            save.Visible = false;
            saveLogin.Text = "Register member";
            // Use the old full-name cell for email and give the address a full row.
            fullNameLabel.Visible = fullNameBox.Visible = false;
            row1Cell0.Controls.Add(emailLabel);
            row1Cell0.Controls.Add(emailBox);
            row1Cell1.Controls.Add(phoneLabel);
            row1Cell1.Controls.Add(phoneBox);
            row2Cell1.Visible=false;
            row2.SetColumnSpan(row2Cell0,2);
            var hint=Surface.Caption("A temporary password will be generated when you save.",13);
            hint.SetBounds(0,375,Width,25);
            hint.Anchor=AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(hint);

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
            cancel.Click += delegate { CancelRequested?.Invoke(); };
            saveLogin.Click += delegate { SaveRequested?.Invoke(); };
        }

        internal event Action SaveRequested;
        internal event Action CancelRequested;

        internal void Display(MemberDetails record)
        {
            schoolId.Reset();
            identifier.Text = record.MemberId;
            memberType.Text = record.MemberType;
            names.Display(record.FullName);
            email.Text = record.Email;
            address.Text = record.Address;
            phone.Text = record.ContactNumber;
            registered.Text = record.Registered;
            expires.Text = record.Expires;
        }

        internal bool TryCopyTo(MemberDetails record)
        {
            bool validName=names.TryValue(out var fullNameValue);
            if(!schoolId.Check()){identifier.Focus();return false;}
            if(!validName)return false;
            record.MemberId = identifier.Text.Trim();
            record.MemberType = memberType.Text.Trim();
            record.FullName = fullNameValue;
            record.Email = email.Text.Trim();
            record.Address = address.Text.Trim();
            record.ContactNumber = phone.Text.Trim();
            record.Registered = registered.Text.Trim();
            record.Expires = expires.Text.Trim();
            return true;
        }
    }
}
