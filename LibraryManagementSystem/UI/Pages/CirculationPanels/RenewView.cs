using System;
using LibraryManagementSystem.Models;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CirculationPanels
{
    public partial class RenewView : UserControl
    {
        public RenewView()
        {
            InitializeComponent();
            RoundedCorners.Apply(searchBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(selectedMemberBox, 6, Color.FromArgb(224, 204, 194));
            RoundedCorners.Apply(changeMember, 6);
            RoundedCorners.Apply(back, 6);
            RoundedCorners.Apply(confirm, 6);
            loanPanel.Hide();
            borrowerHeading.Visible = searchLabel.Visible = searchBox.Visible = members.Visible = true;
            search.TextChanged += delegate { SearchMembers(); };
            members.CellClick += SelectMember;
            loans.CellClick += ReviewLoan;
            changeMember.Click += delegate { ResetRenewal(); };
            back.Click += delegate { ShowLoans(false); };
            confirm.Click += delegate {
                service.Renew(selected);
                LoadLoans();
                saved.Text = "Renewal saved";
                ShowLoans(true);
            };
        }

        internal event Action<string, bool> LayoutRequested;

        private readonly Services.ICirculationService service = Services.App.Circulation;
        public string NewDueDate { get; set; }
        public string RenewalsAfterConfirmation { get; set; }
        private Loan selected;
        private string card;
        private System.Collections.Generic.List<MemberDetails> directory;

        private void SearchMembers()
        {
            members.Rows.Clear();
            if (directory == null) return;
            foreach (var m in directory)
                if (m.DisplayName.IndexOf(search.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0)
                    members.Rows.Add(m.FullName,m.MemberId);
        }

        private void LoadLoans()
        {
            loans.Rows.Clear();
            foreach (var loan in service.OpenLoans(card,""))
                loans.Rows[loans.Rows.Add(loan.Title,loan.Accession,loan.Due.ToString("yyyy-MM-dd"),
                    loan.Renewals,loan.Restriction??"Eligible")].Tag = loan;
        }

        internal void ResetRenewal()
        {
            loanPanel.Hide();
            borrowerHeading.Visible = searchLabel.Visible = searchBox.Visible = members.Visible = true;
            directory = Services.App.Member.Members();
            search.Clear();
            SearchMembers();
            LayoutRequested?.Invoke("Circulation", true);
        }

        private void SelectMember(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var row = members.Rows[e.RowIndex];
            card = Convert.ToString(row.Cells["MemberId"].Value);
            LoadLoans();
            selectedMember.Text = $"{row.Cells["Name"].Value} · {row.Cells["MemberId"].Value}";
            borrowerHeading.Visible = searchLabel.Visible = searchBox.Visible = members.Visible = false;
            loanPanel.BringToFront();
            loanPanel.Show();
            ShowLoans(false);
        }

        private void ShowLoans(bool showSaved)
        {
            saved.Visible = showSaved;
            reviewPanel.Visible = back.Visible = confirm.Visible = false;
            LayoutRequested?.Invoke("Circulation", true);
        }

        private void ReviewLoan(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var row = loans.Rows[e.RowIndex];
            if (!string.Equals(Convert.ToString(row.Cells["Status"].Value), "Eligible", StringComparison.OrdinalIgnoreCase))
            {
                ShowLoans(false);
                return;
            }
            ShowLoans(false);
            reviewTitle.Text = $"{row.Cells["Title"].Value} · {row.Cells["Accession"].Value}";
            current.Text = Convert.ToString(row.Cells["DueDate"].Value);
            selected = (Loan)row.Tag;
            proposed.Text = NewDueDate = selected.Proposed.ToString("yyyy-MM-dd");
            after.Text = RenewalsAfterConfirmation = (selected.Renewals+1).ToString();
            reviewPanel.Visible = back.Visible = confirm.Visible = true;
            LayoutRequested?.Invoke("Review renewal", true);
        }

    }
}

