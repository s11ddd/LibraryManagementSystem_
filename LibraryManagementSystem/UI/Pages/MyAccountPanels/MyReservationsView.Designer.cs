using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.MyAccountPanels
{
    partial class MyReservationsView
    {
        internal DataGridView records;
        private DataGridViewTextBoxColumn TitleColumn;
        private DataGridViewTextBoxColumn PlacedColumn;
        private DataGridViewTextBoxColumn StatusColumn;
        private FlowLayoutPanel actions;
        internal Button BrowseCatalogButton;
        internal Button CurrentLoansButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(748, 172);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.records = new DataGridView();
            this.records.Name = "records";
            this.records.Location = new Point(24, 24);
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
            this.TitleColumn = new DataGridViewTextBoxColumn();
            this.TitleColumn.Name = "TitleColumn";
            this.TitleColumn.HeaderText = "Title";
            this.TitleColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TitleColumn.FillWeight = 42F;
            this.records.Columns.Add(this.TitleColumn);
            this.PlacedColumn = new DataGridViewTextBoxColumn();
            this.PlacedColumn.Name = "PlacedColumn";
            this.PlacedColumn.HeaderText = "Placed";
            this.PlacedColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PlacedColumn.FillWeight = 24F;
            this.records.Columns.Add(this.PlacedColumn);
            this.StatusColumn = new DataGridViewTextBoxColumn();
            this.StatusColumn.Name = "StatusColumn";
            this.StatusColumn.HeaderText = "Status";
            this.StatusColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.StatusColumn.FillWeight = 34F;
            this.records.Columns.Add(this.StatusColumn);
            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Location = new Point(24, 113);
            this.actions.Size = new Size(700, 37);
            this.actions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.actions.WrapContents = false;
            this.actions.Margin = Padding.Empty;
            this.Controls.Add(this.actions);
            this.BrowseCatalogButton = new Button();
            this.BrowseCatalogButton.Name = "BrowseCatalogButton";
            this.BrowseCatalogButton.AutoSize = true;
            this.BrowseCatalogButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.BrowseCatalogButton.MinimumSize = new Size(0, 35);
            this.BrowseCatalogButton.Padding = new Padding(9, 0, 9, 0);
            this.BrowseCatalogButton.Margin = new Padding(0, 0, 7, 0);
            this.BrowseCatalogButton.FlatStyle = FlatStyle.Flat;
            this.BrowseCatalogButton.FlatAppearance.BorderSize = 0;
            this.BrowseCatalogButton.BackColor = Color.FromArgb(112, 31, 56);
            this.BrowseCatalogButton.ForeColor = Color.FromArgb(255, 251, 244);
            this.BrowseCatalogButton.Font = new Font("Geist", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.BrowseCatalogButton.Text = "Browse catalog";
            this.BrowseCatalogButton.UseVisualStyleBackColor = false;
            this.BrowseCatalogButton.Cursor = Cursors.Hand;
            this.actions.Controls.Add(this.BrowseCatalogButton);
            this.CurrentLoansButton = new Button();
            this.CurrentLoansButton.Name = "CurrentLoansButton";
            this.CurrentLoansButton.AutoSize = true;
            this.CurrentLoansButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.CurrentLoansButton.MinimumSize = new Size(0, 35);
            this.CurrentLoansButton.Padding = new Padding(9, 0, 9, 0);
            this.CurrentLoansButton.Margin = new Padding(0, 0, 7, 0);
            this.CurrentLoansButton.FlatStyle = FlatStyle.Flat;
            this.CurrentLoansButton.FlatAppearance.BorderSize = 0;
            this.CurrentLoansButton.BackColor = Color.FromArgb(246, 236, 226);
            this.CurrentLoansButton.ForeColor = Color.FromArgb(112, 31, 56);
            this.CurrentLoansButton.Font = new Font("Geist", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.CurrentLoansButton.Text = "Current loans";
            this.CurrentLoansButton.UseVisualStyleBackColor = false;
            this.CurrentLoansButton.Cursor = Cursors.Hand;
            this.actions.Controls.Add(this.CurrentLoansButton);
            this.ResumeLayout(false);
        }
    }
}
