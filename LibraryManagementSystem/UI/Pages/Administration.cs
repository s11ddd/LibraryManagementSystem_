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

        public Administration()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            policyFields = new[] { rules.maximumBooksField, rules.loanDaysField, rules.renewalsField, rules.dailyRateField, rules.maximumFineField, rules.privilegeField, rules.fineLimitField };
            rules.accountsTab.Click += delegate { ReloadAccounts(); ShowPanel(accounts); };
            accounts.rulesTab.Click += delegate { OpenRules(); };
            rules.memberTypeField.Leave += delegate {
                if (!string.Equals(currentType, rules.memberTypeField.Text.Trim(), StringComparison.OrdinalIgnoreCase)) RestoreRules();
            };
            rules.saveButton.Click += SaveRules;
            rules.cancelButton.Click += delegate { RestoreRules(); OpenRules(); };
            accounts.accountsGrid.SelectionChanged += delegate { LoadSelection(); };
            accounts.addButton.Click += AddAccount;
            accounts.saveButton.Click += SaveAccount;
            accounts.roleField.Items.AddRange(new object[] { "Library Staff", "Librarian", "Library Member" });
            LoadSelection();
        }

        internal void OpenRules()
        {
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
                grid.Rows[grid.Rows.Add(a[1],a[2],a[3])].Tag = a[0];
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

        private void RestoreRules()
        {
            currentType = rules.memberTypeField.Text.Trim();
            var rows = Services.App.Administration.Policy(currentType).Rows;
            for (int i = 0; i < policyFields.Length; i++)
                policyFields[i].Text = rows.Count == 0 ? "" : rows[0][i].ToString();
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
            currentType = type;
            Services.App.Administration.SavePolicy(type,policyFields.Select(field => field.Text.Trim()).ToArray());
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
            var row = accounts.accountsGrid.CurrentRow;
            accounts.usernameField.Text = Convert.ToString(row?.Cells[0].Value);
            accounts.roleField.SelectedItem = row?.Cells[1].Value;
            accounts.saveButton.Enabled = row != null;
        }

        private bool UsernameTaken(string name, DataGridViewRow except)
        {
            return accounts.accountsGrid.Rows.Cast<DataGridViewRow>().Any(row =>
                row != except && string.Equals(Convert.ToString(row.Cells[0].Value), name, StringComparison.OrdinalIgnoreCase));
        }

        private async void AddAccount(object sender, EventArgs e)
        {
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
            accounts.accountsGrid.EndEdit();
            var status = Convert.ToString(row.Cells[2].Value);
            if (MessageBox.Show(this,"Save "+name+" as "+role+" ("+status+")?","Update account",
                MessageBoxButtons.YesNo) != DialogResult.Yes) { ReloadAccounts(); return; }
            try { Services.App.Administration.SaveAccount((int)row.Tag,name,role,status); }
            catch (Models.LibraryException) { ReloadAccounts(); throw; }
            row.Cells[0].Value = name;
            row.Cells[1].Value = role;
            ShowPanel(accounts, "Account " + name + " updated");
        }
    }
}

