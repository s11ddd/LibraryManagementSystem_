using LibraryManagementSystem.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.MemberPanels;

namespace LibraryManagementSystem.UI.Pages
{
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
            directory.MemberSelected += ShowProfile;
            directory.RegisterRequested += delegate {
                registration.Display(new MemberDetails {
                    MemberId = "",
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
                if (!HasChanges) { OpenRecord(selected); return; }
                if (SaveChanges(this, editor))
                    OpenRecord(service.Members().Single(m => m.Id == selected.Id));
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
            if (!registration.TryCopyTo(member)) return;
            if (!Dialogs.ConfirmationDialog.Ask(this, "Create member login",
                $"Register {member.FullName} and create a login account?", "Register and create login")) return;
            var host = FindForm();
            host.Enabled = false;
            try
            {
                var result = await System.Threading.Tasks.Task.Run(()=>service.TrySaveMember(member));
                if (IsDisposed) return;
                host.Enabled = true;
                if (result.Warning != null)
                {
                    Dialogs.ConfirmationDialog.Notice(this, "Cannot register member", result.Warning);
                    return;
                }
                using (var dialog = new Dialogs.MemberLoginDialog())
                {
                    dialog.SetCredentials(member.MemberId,result.Password);
                    DialogBackdrop.Show(this, dialog.ShowDialog);
                }
                OpenRecord(service.Members().Single(m=>m.Id==member.Id));
            }
            catch (LibraryException error)
            {
                if (host.IsDisposed) return;
                host.Enabled = true;
                MessageBox.Show(host, error.Message, "Register member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { if (!host.IsDisposed) host.Enabled = true; }
        }

        private bool SaveChanges(Control owner, EditMemberView view)
        {
            var changed = new MemberDetails { Id=selected.Id, MemberId=selected.MemberId, Registered=selected.Registered };
            if (!view.TryCopyTo(changed)) return false;
            if (!Dialogs.ConfirmationDialog.Ask(owner, "Save changes?",
                $"Save changes to {selected.FullName}’s member record?\nSchool ID {selected.MemberId}", "Confirm changes")) return false;
            try
            {
                var result = service.TrySaveMember(changed);
                if (result.Warning != null)
                {
                    Dialogs.ConfirmationDialog.Notice(owner, "Cannot save changes", result.Warning);
                    return false;
                }
                return true;
            }
            catch (LibraryException error)
            {
                MessageBox.Show(owner, error.Message, "Edit member", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void OpenRecord(MemberDetails member)
        {
            selected = member;
            var existing=members.FindIndex(m=>m.Id==member.Id);
            if(existing<0)members.Add(member);
            else members[existing]=member;
            DisplayDirectory();
            if (member.CheckoutRestricted || member.OverdueLoans.Count > 0)
            {
                overdue.Display(member);
                ShowPanel(overdue, "Overdue member account");
            }
            else
            {
                ShowProfile(member);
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

    internal enum MemberCirculationAction { Checkout, CheckEligibility, Return }
}
