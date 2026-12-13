using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    partial class MemberFinesView
    {
        internal Label balance;
        internal DataGridView records;
        private DataGridViewTextBoxColumn ChargeColumn;
        private DataGridViewTextBoxColumn AmountColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private FlowLayoutPanel actions;
        internal Button CurrentLoansButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(748, 226);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.balance = new Label();
            this.balance.Name = "balance";
            this.balance.Location = new Point(24, 24);
            this.balance.Size = new Size(700, 38);
            this.balance.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.balance.Text = "Outstanding balance";
            this.balance.Font = new Font("Geist", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.balance.ForeColor = Color.FromArgb(56, 37, 42);
            this.balance.BackColor = Color.FromArgb(246, 236, 226);
            this.balance.TextAlign = ContentAlignment.MiddleLeft;
            this.balance.Padding = new Padding(10, 0, 0, 0);
            this.Controls.Add(this.balance);
            this.records = new DataGridView();
            this.records.Name = "records";
            this.records.Location = new Point(24, 78);
            this.records.Size = new Size(700, 72);
            this.records.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.records.AllowUserToAddRows = false;
            this.records.AllowUserToDeleteRows = false;
            this.records.AllowUserToResizeRows = false;
            this.records.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.records.ReadOnly = true;
            this.records.RowHeadersVisible = false;
            this.records.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.records.AllowUserToResizeColumns = false;
            this.records.AllowUserToOrderColumns = false;
            this.records.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.records.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.records.MultiSelect = false;
            this.records.EnableHeadersVisualStyles = false;
            this.records.BorderStyle = BorderStyle.None;
            this.records.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.records.BackgroundColor = Color.FromArgb(255, 251, 244);
            this.records.GridColor = Color.FromArgb(246, 236, 226);
            this.records.ColumnHeadersHeight = 35;
            this.records.RowTemplate.Height = 37;
            this.records.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(246, 236, 226);
            this.records.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 236, 226);
            this.records.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            this.records.ColumnHeadersDefaultCellStyle.Font = new Font("Geist", 11F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.records.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            this.records.DefaultCellStyle.BackColor = Color.FromArgb(255, 251, 244);
            this.records.DefaultCellStyle.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.records.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            this.Controls.Add(this.records);
            this.ChargeColumn = new DataGridViewTextBoxColumn();
            this.ChargeColumn.Name = "ChargeColumn";
            this.ChargeColumn.HeaderText = "Charge";
            this.ChargeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ChargeColumn.FillWeight = 42F;
            this.records.Columns.Add(this.ChargeColumn);
            this.AmountColumn = new DataGridViewTextBoxColumn();
            this.AmountColumn.Name = "AmountColumn";
            this.AmountColumn.HeaderText = "Amount";
            this.AmountColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.AmountColumn.FillWeight = 24F;
            this.records.Columns.Add(this.AmountColumn);
            this.StatusColumn = new DataGridViewTextBoxColumn();
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.StatusColumn.FillWeight = 34F;
            this.records.Columns.Add(this.StatusColumn);
            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Location = new Point(24, 166);
            this.actions.Size = new Size(700, 37);
            this.actions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.actions.WrapContents = false;
            this.actions.Margin = Padding.Empty;
            this.Controls.Add(this.actions);
            this.CurrentLoansButton = new Button();
            this.CurrentLoansButton.Name = "CurrentLoansButton";
            this.CurrentLoansButton.AutoSize = true;
            this.CurrentLoansButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.CurrentLoansButton.MinimumSize = new Size(0, 35);
            this.CurrentLoansButton.Padding = new Padding(9, 0, 9, 0);
            this.CurrentLoansButton.Margin = new Padding(0, 0, 7, 0);
            this.CurrentLoansButton.FlatStyle = FlatStyle.Flat;
            this.CurrentLoansButton.FlatAppearance.BorderSize = 0;
            this.CurrentLoansButton.BackColor = Color.FromArgb(112, 31, 56);
            this.CurrentLoansButton.ForeColor = Color.FromArgb(255, 251, 244);
            this.CurrentLoansButton.Font = new Font("Geist", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.CurrentLoansButton.Text = "Current loans";
            this.CurrentLoansButton.UseVisualStyleBackColor = false;
            this.CurrentLoansButton.Cursor = Cursors.Hand;
            this.actions.Controls.Add(this.CurrentLoansButton);
            this.ResumeLayout(false);
        }
    }
}
