using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Authentication;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Administration : UserControl
    {
        private readonly Dictionary<string, string[]> policies = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        private readonly TextBox[] policyFields;
        private string currentType = "";

        public Administration()
        {
            DoubleBuffered = true;
            InitializeComponent();
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            policyFields = new[] { rules.maximumBooksField, rules.loanDaysField, rules.renewalsField, rules.dailyRateField, rules.maximumFineField, rules.privilegeField, rules.fineLimitField };
            rules.accountsTab.Click += delegate { ShowPanel(accounts); };
            accounts.rulesTab.Click += delegate { OpenRules(); };
            rules.memberTypeField.Leave += delegate {
                if (!string.Equals(currentType, rules.memberTypeField.Text.Trim(), StringComparison.OrdinalIgnoreCase)) RestoreRules();
            };
            rules.saveButton.Click += SaveRules;
            rules.cancelButton.Click += delegate { RestoreRules(); OpenRules(); };
            accounts.accountsGrid.SelectionChanged += delegate { LoadSelection(); };
            accounts.addButton.Click += AddAccount;
            accounts.saveButton.Click += SaveAccount;
            accounts.roleField.Items.AddRange(PreviewAccount.Roles);
            foreach (var account in PreviewAccount.Created) AddRow(account);
            LoadSelection();
        }

        private void AddRow(PreviewAccount account)
        {
            var grid = accounts.accountsGrid;
            int index = grid.Rows.Add(account.Username, account.Role, account.Status);
            grid.Rows[index].Tag = account;
            grid.CurrentCell = grid.Rows[index].Cells[0];
        }

        internal void OpenRules() { ShowPanel(rules); }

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
            policies.TryGetValue(currentType, out var values);
            for (int i = 0; i < policyFields.Length; i++)
                policyFields[i].Text = values == null ? "" : values[i];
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
            policies[type] = policyFields.Select(field => field.Text.Trim()).ToArray();
            ShowPanel(rules, type + " borrowing rules saved");
        }

        private void Prompt(Control panel, Control field, string message)
        {
            ShowPanel(panel, message);
            field.Focus();
            if (field is TextBox text) text.SelectAll();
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
            var existing = PreviewAccount.Find(name);
            if (existing != null && existing != except?.Tag) return true;
            return accounts.accountsGrid.Rows.Cast<DataGridViewRow>().Any(row =>
                row != except && string.Equals(Convert.ToString(row.Cells[0].Value), name, StringComparison.OrdinalIgnoreCase));
        }

        private void AddAccount(object sender, EventArgs e)
        {
            using (var dialog = new AddUserAccountDialog())
            {
                dialog.UsernameTaken = candidate => UsernameTaken(candidate, null);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
                string name = dialog.UsernameField.Text.Trim();
                string role = dialog.RoleField.Text.Trim();
                var account = PreviewAccount.Create(name, role, dialog.TemporaryPasswordField.Text);
                AddRow(account);
                LoadSelection();
                ShowPanel(accounts, "Account " + name + " created \u00b7 " + role + " \u00b7 " + account.Status);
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
            if (row.Tag is PreviewAccount account)
            {
                account.Username = name;
                account.Role = role;
            }
            row.Cells[0].Value = name;
            row.Cells[1].Value = role;
            ShowPanel(accounts, "Account " + name + " updated");
        }
    }
}

