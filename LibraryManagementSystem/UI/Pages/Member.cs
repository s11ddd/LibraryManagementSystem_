using System;
using System.Collections.Generic;
using LibraryManagementSystem.UI.Authentication;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.MemberPanels;

namespace LibraryManagementSystem.UI.Pages
{
    internal enum MemberCirculationAction { Checkout, CheckEligibility, Return }

    public partial class Member : UserControl
    {
        private readonly List<MemberDetails> members = new List<MemberDetails>();
        private MemberDetails selected;

        public Member()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            directory.MemberSelected += OpenRecord;
            directory.RegisterRequested += delegate {
                registration.Display(new MemberDetails());
                ShowPanel(registration, "Register member");
            };
            registration.CancelRequested += ShowDirectory;
            registration.SaveRequested += PreviewRegistration;
            record.EditRequested += delegate {
                editor.Display(selected);
                ShowPanel(editor, "Edit member");
            };
            editor.CancelRequested += delegate { OpenRecord(selected); };
            editor.SaveRequested += delegate {
                editor.CopyTo(selected);
                OpenRecord(selected);
            };
            record.CheckoutRequested += delegate { RequestCirculation(MemberCirculationAction.Checkout); };
            overdue.EligibilityRequested += delegate { RequestCirculation(MemberCirculationAction.CheckEligibility); };
            overdue.ReturnRequested += delegate { RequestCirculation(MemberCirculationAction.Return); };
        }

        internal event Action<MemberCirculationAction, MemberDetails> CirculationRequested;

        public void SetMembers(IEnumerable<MemberDetails> records)
        {
            members.Clear();
            if (records != null) members.AddRange(records);
            ShowDirectory();
        }

        internal void ShowDirectory()
        {
            directory.SetRecords(members);
            ShowPanel(directory, "Members");
        }

        private void PreviewRegistration(bool showLogin)
        {
            selected = new MemberDetails();
            registration.CopyTo(selected);
            if (string.IsNullOrWhiteSpace(selected.FullName)) return;
            int number = 1001;
            do { selected.MemberId = "M-" + number++; }
            while (members.Exists(m => m.MemberId == selected.MemberId || m.CardNumber == selected.MemberId)
                || PreviewAccount.Find(selected.MemberId) != null);
            selected.CardNumber = selected.MemberId;
            members.Add(selected);
            if (showLogin)
            {
                string temporary = PreviewAccount.GeneratePassword();
                PreviewAccount.Create(selected.CardNumber, PreviewAccount.Member, temporary);
                using (var dialog = new Dialogs.MemberLoginDialog())
                {
                    dialog.SetCredentials(selected.CardNumber, temporary);
                    DialogBackdrop.Show(this, dialog.ShowDialog);
                }
            }
            OpenRecord(selected);
        }

        private void OpenRecord(MemberDetails member)
        {
            selected = member;
            if (member.CheckoutRestricted || member.OverdueLoans.Count > 0)
            {
                overdue.Display(member);
                ShowPanel(overdue, "Overdue member account");
            }
            else
            {
                record.Display(member);
                ShowPanel(record, "Member record");
            }
        }

        private void ShowPanel(Control page, string title)
        {
            heading.Text = title;
            foreach (Control child in workspace.Controls) child.Visible = child == page;
        }

        private void RequestCirculation(MemberCirculationAction action)
        {
            CirculationRequested?.Invoke(action, selected);
        }

        private void directory_Load(object sender, EventArgs e)
        {

        }

        private void Member_Load(object sender, EventArgs e)
        {

        }
    }
}
