using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    partial class ArchivedTitlesView
    {
        private void InitializeComponent()
        {
            this.actions0 = new FlowLayoutPanel();
            this.ActiveCatalogButton = new Button();
            this.TitlesGrid = new DataGridView();
            this.TitlesGridTitle = new DataGridViewTextBoxColumn();
            this.TitlesGridAuthor = new DataGridViewTextBoxColumn();
            this.TitlesGridAction = new DataGridViewTextBoxColumn();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(700, 162);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.ForeColor = Color.FromArgb(56, 37, 42);
            this.actions0.Name = "actions0";
            this.actions0.Location = new Point(0, 0);
            this.actions0.Size = new Size(700, 35);
            this.actions0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.actions0.WrapContents = false;
            this.actions0.FlowDirection = FlowDirection.RightToLeft;
            this.ActiveCatalogButton.Name = "ActiveCatalogButton";
            this.ActiveCatalogButton.Location = new Point(0, 0);
            this.ActiveCatalogButton.Size = new Size(108, 35);
            this.ActiveCatalogButton.Text = "Active catalog";
            this.ActiveCatalogButton.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.ActiveCatalogButton.AutoSize = true;
            this.ActiveCatalogButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.ActiveCatalogButton.MinimumSize = new Size(108, 35);
            this.ActiveCatalogButton.Padding = new Padding(6, 0, 6, 0);
            this.ActiveCatalogButton.Margin = new Padding(9, 0, 0, 0);
            this.ActiveCatalogButton.FlatStyle = FlatStyle.Flat;
            this.ActiveCatalogButton.FlatAppearance.BorderSize = 0;
            this.ActiveCatalogButton.BackColor = Color.FromArgb(246, 236, 226);
            this.ActiveCatalogButton.ForeColor = Color.FromArgb(112, 31, 56);
            this.TitlesGrid.Name = "TitlesGrid";
            this.TitlesGrid.Location = new Point(0, 50);
            this.TitlesGrid.Size = new Size(700, 110);
            this.TitlesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.TitlesGrid.AllowUserToAddRows = false;
            this.TitlesGrid.AllowUserToDeleteRows = false;
            this.TitlesGrid.AllowUserToResizeRows = false;
            this.TitlesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.TitlesGrid.RowHeadersVisible = false;
            this.TitlesGrid.ReadOnly = true;
            this.TitlesGrid.MultiSelect = false;
            this.TitlesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.TitlesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.TitlesGrid.AllowUserToResizeColumns = false;
            this.TitlesGrid.AllowUserToOrderColumns = false;
            this.TitlesGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TitlesGrid.EnableHeadersVisualStyles = false;
            this.TitlesGrid.BorderStyle = BorderStyle.None;
            this.TitlesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.TitlesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.TitlesGrid.ColumnHeadersHeight = 35;
            this.TitlesGrid.RowTemplate.Height = 37;
            this.TitlesGrid.BackgroundColor = Color.FromArgb(255, 251, 244);
            this.TitlesGrid.GridColor = Color.FromArgb(223, 206, 197);
            this.TitlesGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(246, 236, 226);
            this.TitlesGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 236, 226);
            this.TitlesGrid.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.SystemColors.WindowText;
            this.TitlesGrid.DefaultCellStyle.BackColor = Color.FromArgb(255, 251, 244);
            this.TitlesGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 236, 226);
            this.TitlesGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(56, 37, 42);
            this.TitlesGrid.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            this.TitlesGrid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            this.TitlesGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Geist SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.TitlesGrid.DefaultCellStyle.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.TitlesGridTitle.HeaderText = "Title";
            this.TitlesGridTitle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TitlesGridTitle.FillWeight = 297F;
            this.TitlesGrid.Columns.Add(this.TitlesGridTitle);
            this.TitlesGridAuthor.HeaderText = "Author";
            this.TitlesGridAuthor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TitlesGridAuthor.FillWeight = 193F;
            this.TitlesGrid.Columns.Add(this.TitlesGridAuthor);
            this.TitlesGridAction.HeaderText = "Action";
            this.TitlesGridAction.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.TitlesGridAction.FillWeight = 210F;
            this.TitlesGrid.Columns.Add(this.TitlesGridAction);
            this.Controls.Add(this.actions0);
            this.actions0.Controls.Add(this.ActiveCatalogButton);
            this.Controls.Add(this.TitlesGrid);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private FlowLayoutPanel actions0;
        internal Button ActiveCatalogButton;
        internal DataGridView TitlesGrid;
        private DataGridViewTextBoxColumn TitlesGridTitle;
        private DataGridViewTextBoxColumn TitlesGridAuthor;
        private DataGridViewTextBoxColumn TitlesGridAction;
    }
}
