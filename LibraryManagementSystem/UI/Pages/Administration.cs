using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Dialogs;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Administration : UserControl
    {
        private readonly TextBox[] policyFields;
        private string currentType = "";
        private readonly EditSnapshot accountFields = new EditSnapshot();
        private DataGridViewRow editingRow;
        private bool AccountChanged => editingRow != null && (accountFields.HasChanges ||
            !Equals(editingRow.Cells[2].Value, editingRow.Cells[2].Tag));
        private readonly EditSnapshot policySnapshot = new EditSnapshot();
        private bool RulesChanged => policySnapshot.HasChanges;

        internal bool HasChanges => accounts.Visible ? AccountChanged : RulesChanged;
        internal void DiscardChanges()
        {
#if UI_PREVIEW
            if (adminCard != null) return;
#endif
            LoadSelection();
            RestoreRules();
        }

        public Administration()
        {
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeAdministrationDesk();
                return;
            }
#endif
            Surface.SelectField(rules.privilegeField,"Yes","No");
            var memberType=Surface.SelectField(rules.memberTypeField,"Student","Faculty");
            rules.fineLimitField.Parent.Parent.Visible=false;
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            policyFields = new[] { rules.maximumBooksField, rules.loanDaysField, rules.renewalsField, rules.dailyRateField, rules.maximumFineField, rules.privilegeField, rules.fineLimitField };
            rules.accountsTab.Click += delegate {
                if (RulesChanged && !EditSnapshot.ConfirmLeave(this)) return;
                RestoreRules();
                ReloadAccounts();
                ShowPanel(accounts);
            };
            accounts.rulesTab.Click += delegate {
                if (AccountChanged && !EditSnapshot.ConfirmLeave(this)) return;
                LoadSelection();
                OpenRules();
            };
            memberType.SelectionChangeCommitted += delegate {
                if (string.Equals(currentType, rules.memberTypeField.Text.Trim(), StringComparison.OrdinalIgnoreCase)) return;
                if (RulesChanged && !ConfirmDiscardRules()) rules.memberTypeField.Text = currentType;
                else RestoreRules();
            };
            rules.saveButton.Click += SaveRules;
            rules.cancelButton.Click += delegate {
                if (RulesChanged && !ConfirmDiscardRules()) return;
                RestoreRules();
                OpenRules();
            };
            EditSnapshot.WatchSelection(accounts.accountsGrid, () => AccountChanged, LoadSelection);
            accounts.addButton.Click += AddAccount;
            accounts.saveButton.Click += SaveAccount;
            accounts.roleField.Items.AddRange(new object[] { "Library Staff", "Librarian" });
            LoadSelection();
        }

        internal void OpenRules()
        {
#if UI_PREVIEW
            if (adminCard != null) { employeeSearch.Clear(); ShowAdministration(false); return; }
#endif
            if (rules.memberTypeField.TextLength == 0) rules.memberTypeField.Text = "Student";
            RestoreRules();
            ShowPanel(rules);
        }

        private void ReloadAccounts()
        {
            var grid = accounts.accountsGrid;
            grid.Rows.Clear();
            grid.ReadOnly = false;
            grid.Columns[2].HeaderText = "Status (edit here)";
            grid.Columns[0].ReadOnly = grid.Columns[1].ReadOnly = true;
            foreach (System.Data.DataRow a in Services.App.Administration.Accounts().Rows)
            {
                if (a[2].ToString() != "Library Staff" && a[2].ToString() != "Librarian") continue;
                var row = grid.Rows[grid.Rows.Add(a[1],a[2],a[3])];
                row.Tag = a[0];
                row.Cells[2].Tag = a[3];
            }
            LoadSelection();
        }

        private void ShowPanel(Control panel, string message = "")
        {
            rules.Visible = panel == rules;
            accounts.Visible = panel == accounts;
            heading.Text = panel == rules ? "Administration" : "User accounts";
            confirmation.Text = message;
            confirmation.Visible = message.Length > 0;
        }

        private bool ConfirmDiscardRules() => ConfirmationDialog.Ask(this, "Discard rule changes",
            "Discard your unsaved borrowing rules?", "Discard changes");

        private void RestoreRules()
        {
            currentType = rules.memberTypeField.Text.Trim();
            var rows = Services.App.Administration.Policy(currentType).Rows;
            for (int i = 0; i < policyFields.Length; i++)
                policyFields[i].Text = rows.Count == 0 ? "" : rows[0][i].ToString();
            policySnapshot.CaptureFields(policyFields);
        }

        private void SaveRules(object sender, EventArgs e)
        {
            var type = rules.memberTypeField.Text.Trim();
            if (type.Length == 0) { Prompt(rules, rules.memberTypeField, "Enter a member type."); return; }
            foreach (var field in policyFields)
            {
                string value = field.Text.Trim();
                bool valid = value.Length > 0;
                if (field == rules.maximumBooksField || field == rules.loanDaysField || field == rules.renewalsField)
                    valid = int.TryParse(value, out var count) && count >= (field == rules.loanDaysField ? 1 : 0);
                else if (field != rules.privilegeField)
                    valid = decimal.TryParse(value, out var amount) && amount >= 0;
                if (!valid) { Prompt(rules, field, "Check the highlighted borrowing rule."); return; }
            }
            if (!RulesChanged || !ConfirmationDialog.Ask(this, "Update borrowing rules",
                $"Apply the borrowing rules for {type} to future loans?", "Update rules")) return;
            currentType = type;
            Services.App.Administration.SavePolicy(type,policyFields.Select(field => field.Text.Trim()).ToArray());
            policySnapshot.CaptureFields(policyFields);
            ShowPanel(rules, type + " borrowing rules saved");
        }

        private void Prompt(Control panel, Control field, string message)
        {
            ShowPanel(panel, message);
            field.Focus();
            if (field is TextBox text) text.SelectAll();
            if (field is ComboBox list) list.DroppedDown = true;
        }

        private void LoadSelection()
        {
            if (editingRow?.DataGridView != null) editingRow.Cells[2].Value = editingRow.Cells[2].Tag;
            var row = editingRow = accounts.accountsGrid.CurrentRow;
            accounts.usernameField.Text = Convert.ToString(row?.Cells[0].Value);
            accounts.roleField.SelectedItem = row?.Cells[1].Value;
            accounts.saveButton.Enabled = row != null;
            accountFields.Capture(accounts);
        }

        private bool UsernameTaken(string name, DataGridViewRow except)
        {
            return accounts.accountsGrid.Rows.Cast<DataGridViewRow>().Any(row =>
                row != except && string.Equals(Convert.ToString(row.Cells[0].Value), name, StringComparison.OrdinalIgnoreCase));
        }

        private async void AddAccount(object sender, EventArgs e)
        {
            if (AccountChanged && !EditSnapshot.ConfirmLeave(this)) return;
            LoadSelection();
            using (var dialog = new AddUserAccountDialog())
            {
                dialog.UsernameTaken = candidate => UsernameTaken(candidate, null);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
                string name = dialog.UsernameField.Text.Trim();
                string role = dialog.RoleField.Text.Trim();
                string status = "Active";
                string password = dialog.TemporaryPasswordField.Text;
                var host = FindForm();
                host.Enabled = false;
                try { await System.Threading.Tasks.Task.Run(()=>Services.App.Administration.SaveAccount(0,name,role,status,password)); }
                finally { if (!host.IsDisposed) host.Enabled = true; }
                if (IsDisposed) return;
                ReloadAccounts();
                ShowPanel(accounts, "Account " + name + " created \u00b7 " + role + " \u00b7 " + status);
            }
        }

        private void SaveAccount(object sender, EventArgs e)
        {
            var row = accounts.accountsGrid.CurrentRow;
            if (row == null) return;
            string name = accounts.usernameField.Text.Trim();
            string role = accounts.roleField.Text.Trim();
            if (name.Length == 0 || UsernameTaken(name, row)) { Prompt(accounts, accounts.usernameField, "Enter a unique username."); return; }
            if (role.Length == 0) { Prompt(accounts, accounts.roleField, "Enter a role."); return; }
            if (!accounts.accountsGrid.EndEdit()) return;
            string status = Convert.ToString(row.Cells[2].Value);
            string oldStatus = Convert.ToString(row.Cells[2].Tag);
            string oldName = Convert.ToString(row.Cells[0].Value);
            string oldRole = Convert.ToString(row.Cells[1].Value);
            if (name == oldName && role == oldRole && status == oldStatus) return;
            string message = $"Save changes to {oldName}?";
            if (name != oldName) message += $"\nNew username: {name}";
            if (role != oldRole) message += $"\nRole: {oldRole} → {role}";
            if (status != oldStatus) message += $"\nStatus: {oldStatus} → {status}";
            if (!ConfirmationDialog.Ask(this, "Modify account", message, "Save changes")) return;
            try { Services.App.Administration.SaveAccount((int)row.Tag,name,role,status); }
            catch (Models.LibraryException) { ReloadAccounts(); throw; }
            row.Cells[2].Tag = status;
            row.Cells[0].Value = name;
            row.Cells[1].Value = role;
            LoadSelection();
            ShowPanel(accounts, "Account " + name + " updated");
        }
    }
}

