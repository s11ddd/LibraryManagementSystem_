using System;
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
            members.CellClick += SelectMember;
            loans.CellClick += ReviewLoan;
            changeMember.Click += delegate { ResetRenewal(); };
            back.Click += delegate { ShowLoans(false); };
            confirm.Click += delegate {
                saved.Text = "Renewal saved";
                ShowLoans(true);
            };
        }

        internal event Action<string, int, bool> LayoutRequested;

        public string NewDueDate { get; set; }
        public string RenewalsAfterConfirmation { get; set; }

        internal void ResetRenewal()
        {
            loanPanel.Hide();
            borrowerHeading.Visible = searchLabel.Visible = searchBox.Visible = members.Visible = true;
            search.Clear();
            LayoutRequested?.Invoke("Circulation", 215, true);
        }

        private void SelectMember(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var row = members.Rows[e.RowIndex];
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
            loansHeading.Top = showSaved ? 106 : 74;
            loans.Top = showSaved ? 143 : 111;
            LayoutRequested?.Invoke("Circulation", showSaved ? 247 : 215, true);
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
            proposed.Text = NewDueDate;
            after.Text = RenewalsAfterConfirmation;
            reviewPanel.Visible = back.Visible = confirm.Visible = true;
            LayoutRequested?.Invoke("Review renewal", 364, true);
        }

    }
}

