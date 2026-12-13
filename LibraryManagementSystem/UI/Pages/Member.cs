using LibraryManagementSystem.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.MemberPanels;

namespace LibraryManagementSystem.UI.Pages
{
    internal enum MemberCirculationAction { Checkout, CheckEligibility, Return }

    public partial class Member : UserControl
    {
        private readonly List<MemberDetails> members = new List<MemberDetails>();
        private MemberDetails selected;
        private readonly Services.IMemberService service = Services.App.Member;

        public Member()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            directory.MemberSelected += OpenRecord;
            directory.RegisterRequested += delegate {
                registration.Display(new MemberDetails {
                    MemberId = "M-" + Guid.NewGuid().ToString("N").Substring(0,10).ToUpperInvariant(),
                    MemberType = "Student", Registered = DateTime.Today.ToString("yyyy-MM-dd"),
                    Expires = DateTime.Today.AddYears(1).ToString("yyyy-MM-dd") });
                ShowPanel(registration, "Register member");
            };
            registration.CancelRequested += delegate {
                if (!HasChanges || Dialogs.ConfirmationDialog.Ask(this, "Discard registration",
                    "Discard the information entered for this member?", "Discard registration")) ShowDirectory();
            };
            registration.SaveRequested += Register;
            overdue.RecordRequested += delegate { record.Display(selected); ShowPanel(record,"Member record"); };
            record.EditRequested += delegate {
                editor.Display(selected);
                ShowPanel(editor, "Edit member");
            };
            editor.CancelRequested += delegate {
                if (!HasChanges || Dialogs.ConfirmationDialog.Ask(this, "Discard member changes",
                    "Discard your changes to this member?", "Discard changes")) OpenRecord(selected);
            };
            editor.SaveRequested += delegate {
                if (HasChanges && !Dialogs.ConfirmationDialog.Ask(this, "Update member",
                    $"Save changes to {selected.DisplayName}?", "Save changes")) return;
                var changed = new MemberDetails { Id=selected.Id, MemberId=selected.MemberId, Registered=selected.Registered };
                editor.CopyTo(changed);
                service.SaveMember(changed);
                OpenRecord(service.Members().Single(m=>m.Id==changed.Id));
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
            DisplayDirectory();
        }

        internal void ShowDirectory()
        {
            SetMembers(service.Members());
        }

        private void DisplayDirectory()
        {
            directory.SetRecords(members);
            ShowPanel(directory, "Members");
        }

        private async void Register()
        {
            var member = new MemberDetails();
            registration.CopyTo(member);
            if (string.IsNullOrWhiteSpace(member.FullName)) return;
            if (!Dialogs.ConfirmationDialog.Ask(this, "Create member login",
                $"Register {member.FullName} and create a login account?", "Register and create login")) return;
            var host = FindForm();
            host.Enabled = false;
            try
            {
                var password = await System.Threading.Tasks.Task.Run(()=>service.SaveMember(member));
                if (IsDisposed) return;
                host.Enabled = true;
                using (var dialog = new Dialogs.MemberLoginDialog())
                {
                    dialog.SetCredentials(member.MemberId,password);
                    DialogBackdrop.Show(this, dialog.ShowDialog);
                }
                OpenRecord(service.Members().Single(m=>m.Id==member.Id));
            }
            finally { if (!host.IsDisposed) host.Enabled = true; }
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

        private readonly EditSnapshot edits = new EditSnapshot();
        internal bool HasChanges => edits.HasChanges;

        private void ShowPanel(Control page, string title)
        {
            edits.Capture(page == editor || page == registration ? page : null);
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
