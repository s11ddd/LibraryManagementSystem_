using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    partial class NewTitleView
    {
        private void InitializeComponent()
        {
            this.fields0 = new System.Windows.Forms.TableLayoutPanel();
            this.TitleCell = new System.Windows.Forms.Panel();
            this.TitleLabel = new System.Windows.Forms.Label();
            this.TitleBox = new System.Windows.Forms.Panel();
            this.TitleField = new System.Windows.Forms.TextBox();
            this.ResourceTypeCell = new System.Windows.Forms.Panel();
            this.ResourceTypeLabel = new System.Windows.Forms.Label();
            this.ResourceTypeBox = new System.Windows.Forms.Panel();
            this.ResourceTypeField = new System.Windows.Forms.TextBox();
            this.fields75 = new System.Windows.Forms.TableLayoutPanel();
            this.AuthorOrEditorCell = new System.Windows.Forms.Panel();
            this.AuthorOrEditorLabel = new System.Windows.Forms.Label();
            this.AuthorOrEditorBox = new System.Windows.Forms.Panel();
            this.AuthorOrEditorField = new System.Windows.Forms.TextBox();
            this.ISBNCell = new System.Windows.Forms.Panel();
            this.ISBNLabel = new System.Windows.Forms.Label();
            this.ISBNBox = new System.Windows.Forms.Panel();
            this.ISBNField = new System.Windows.Forms.TextBox();
            this.fields150 = new System.Windows.Forms.TableLayoutPanel();
            this.CallNumberCell = new System.Windows.Forms.Panel();
            this.CallNumberLabel = new System.Windows.Forms.Label();
            this.CallNumberBox = new System.Windows.Forms.Panel();
            this.CallNumberField = new System.Windows.Forms.TextBox();
            this.SubjectCell = new System.Windows.Forms.Panel();
            this.SubjectLabel = new System.Windows.Forms.Label();
            this.SubjectBox = new System.Windows.Forms.Panel();
            this.SubjectField = new System.Windows.Forms.TextBox();
            this.fields225 = new System.Windows.Forms.TableLayoutPanel();
            this.PublisherCell = new System.Windows.Forms.Panel();
            this.PublisherLabel = new System.Windows.Forms.Label();
            this.PublisherBox = new System.Windows.Forms.Panel();
            this.PublisherField = new System.Windows.Forms.TextBox();
            this.PublicationYearCell = new System.Windows.Forms.Panel();
            this.PublicationYearLabel = new System.Windows.Forms.Label();
            this.PublicationYearBox = new System.Windows.Forms.Panel();
            this.PublicationYearField = new System.Windows.Forms.TextBox();
            this.actions300 = new System.Windows.Forms.FlowLayoutPanel();
            this.SaveTitleButton = new System.Windows.Forms.Button();
            this.MoreDetailsButton = new System.Windows.Forms.Button();
            this.CancelButton = new System.Windows.Forms.Button();
            this.fields0.SuspendLayout();
            this.TitleCell.SuspendLayout();
            this.TitleBox.SuspendLayout();
            this.ResourceTypeCell.SuspendLayout();
            this.ResourceTypeBox.SuspendLayout();
            this.fields75.SuspendLayout();
            this.AuthorOrEditorCell.SuspendLayout();
            this.AuthorOrEditorBox.SuspendLayout();
            this.ISBNCell.SuspendLayout();
            this.ISBNBox.SuspendLayout();
            this.fields150.SuspendLayout();
            this.CallNumberCell.SuspendLayout();
            this.CallNumberBox.SuspendLayout();
            this.SubjectCell.SuspendLayout();
            this.SubjectBox.SuspendLayout();
            this.fields225.SuspendLayout();
            this.PublisherCell.SuspendLayout();
            this.PublisherBox.SuspendLayout();
            this.PublicationYearCell.SuspendLayout();
            this.PublicationYearBox.SuspendLayout();
            this.actions300.SuspendLayout();
            this.SuspendLayout();
            // 
            // fields0
            // 
            this.fields0.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fields0.ColumnCount = 2;
            this.fields0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields0.Controls.Add(this.TitleCell);
            this.fields0.Controls.Add(this.ResourceTypeCell);
            this.fields0.Location = new System.Drawing.Point(0, 0);
            this.fields0.Name = "fields0";
            this.fields0.RowCount = 1;
            this.fields0.Size = new System.Drawing.Size(700, 60);
            this.fields0.TabIndex = 0;
            // 
            // TitleCell
            // 
            this.TitleCell.Controls.Add(this.TitleLabel);
            this.TitleCell.Controls.Add(this.TitleBox);
            this.TitleCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TitleCell.Location = new System.Drawing.Point(0, 0);
            this.TitleCell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.TitleCell.Name = "TitleCell";
            this.TitleCell.Size = new System.Drawing.Size(342, 60);
            this.TitleCell.TabIndex = 0;
            // 
            // TitleLabel
            // 
            this.TitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.TitleLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TitleLabel.Location = new System.Drawing.Point(0, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(342, 18);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Title";
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TitleBox
            // 
            this.TitleBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.TitleBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.TitleBox.Controls.Add(this.TitleField);
            this.TitleBox.Location = new System.Drawing.Point(0, 21);
            this.TitleBox.Name = "TitleBox";
            this.TitleBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.TitleBox.Size = new System.Drawing.Size(342, 38);
            this.TitleBox.TabIndex = 1;
            // 
            // TitleField
            // 
            this.TitleField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.TitleField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TitleField.Dock = System.Windows.Forms.DockStyle.Top;
            this.TitleField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TitleField.Location = new System.Drawing.Point(9, 9);
            this.TitleField.Name = "TitleField";
            this.TitleField.Size = new System.Drawing.Size(324, 17);
            this.TitleField.TabIndex = 0;
            // 
            // ResourceTypeCell
            // 
            this.ResourceTypeCell.Controls.Add(this.ResourceTypeLabel);
            this.ResourceTypeCell.Controls.Add(this.ResourceTypeBox);
            this.ResourceTypeCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ResourceTypeCell.Location = new System.Drawing.Point(358, 0);
            this.ResourceTypeCell.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ResourceTypeCell.Name = "ResourceTypeCell";
            this.ResourceTypeCell.Size = new System.Drawing.Size(342, 60);
            this.ResourceTypeCell.TabIndex = 1;
            // 
            // ResourceTypeLabel
            // 
            this.ResourceTypeLabel.BackColor = System.Drawing.Color.Transparent;
            this.ResourceTypeLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ResourceTypeLabel.Location = new System.Drawing.Point(0, 0);
            this.ResourceTypeLabel.Name = "ResourceTypeLabel";
            this.ResourceTypeLabel.Size = new System.Drawing.Size(342, 18);
            this.ResourceTypeLabel.TabIndex = 0;
            this.ResourceTypeLabel.Text = "Resource type";
            this.ResourceTypeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ResourceTypeBox
            // 
            this.ResourceTypeBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ResourceTypeBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.ResourceTypeBox.Controls.Add(this.ResourceTypeField);
            this.ResourceTypeBox.Location = new System.Drawing.Point(0, 21);
            this.ResourceTypeBox.Name = "ResourceTypeBox";
            this.ResourceTypeBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.ResourceTypeBox.Size = new System.Drawing.Size(342, 38);
            this.ResourceTypeBox.TabIndex = 1;
            // 
            // ResourceTypeField
            // 
            this.ResourceTypeField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.ResourceTypeField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ResourceTypeField.Dock = System.Windows.Forms.DockStyle.Top;
            this.ResourceTypeField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ResourceTypeField.Location = new System.Drawing.Point(9, 9);
            this.ResourceTypeField.Name = "ResourceTypeField";
            this.ResourceTypeField.Size = new System.Drawing.Size(324, 17);
            this.ResourceTypeField.TabIndex = 0;
            // 
            // fields75
            // 
            this.fields75.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fields75.ColumnCount = 2;
            this.fields75.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields75.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields75.Controls.Add(this.AuthorOrEditorCell);
            this.fields75.Controls.Add(this.ISBNCell);
            this.fields75.Location = new System.Drawing.Point(0, 75);
            this.fields75.Name = "fields75";
            this.fields75.RowCount = 1;
            this.fields75.Size = new System.Drawing.Size(700, 60);
            this.fields75.TabIndex = 1;
            // 
            // AuthorOrEditorCell
            // 
            this.AuthorOrEditorCell.Controls.Add(this.AuthorOrEditorLabel);
            this.AuthorOrEditorCell.Controls.Add(this.AuthorOrEditorBox);
            this.AuthorOrEditorCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AuthorOrEditorCell.Location = new System.Drawing.Point(0, 0);
            this.AuthorOrEditorCell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.AuthorOrEditorCell.Name = "AuthorOrEditorCell";
            this.AuthorOrEditorCell.Size = new System.Drawing.Size(342, 60);
            this.AuthorOrEditorCell.TabIndex = 0;
            // 
            // AuthorOrEditorLabel
            // 
            this.AuthorOrEditorLabel.BackColor = System.Drawing.Color.Transparent;
            this.AuthorOrEditorLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.AuthorOrEditorLabel.Location = new System.Drawing.Point(0, 0);
            this.AuthorOrEditorLabel.Name = "AuthorOrEditorLabel";
            this.AuthorOrEditorLabel.Size = new System.Drawing.Size(342, 18);
            this.AuthorOrEditorLabel.TabIndex = 0;
            this.AuthorOrEditorLabel.Text = "Author or editor";
            this.AuthorOrEditorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AuthorOrEditorBox
            // 
            this.AuthorOrEditorBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AuthorOrEditorBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.AuthorOrEditorBox.Controls.Add(this.AuthorOrEditorField);
            this.AuthorOrEditorBox.Location = new System.Drawing.Point(0, 21);
            this.AuthorOrEditorBox.Name = "AuthorOrEditorBox";
            this.AuthorOrEditorBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.AuthorOrEditorBox.Size = new System.Drawing.Size(342, 38);
            this.AuthorOrEditorBox.TabIndex = 1;
            // 
            // AuthorOrEditorField
            // 
            this.AuthorOrEditorField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.AuthorOrEditorField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AuthorOrEditorField.Dock = System.Windows.Forms.DockStyle.Top;
            this.AuthorOrEditorField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.AuthorOrEditorField.Location = new System.Drawing.Point(9, 9);
            this.AuthorOrEditorField.Name = "AuthorOrEditorField";
            this.AuthorOrEditorField.Size = new System.Drawing.Size(324, 17);
            this.AuthorOrEditorField.TabIndex = 0;
            // 
            // ISBNCell
            // 
            this.ISBNCell.Controls.Add(this.ISBNLabel);
            this.ISBNCell.Controls.Add(this.ISBNBox);
            this.ISBNCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ISBNCell.Location = new System.Drawing.Point(358, 0);
            this.ISBNCell.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.ISBNCell.Name = "ISBNCell";
            this.ISBNCell.Size = new System.Drawing.Size(342, 60);
            this.ISBNCell.TabIndex = 1;
            // 
            // ISBNLabel
            // 
            this.ISBNLabel.BackColor = System.Drawing.Color.Transparent;
            this.ISBNLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ISBNLabel.Location = new System.Drawing.Point(0, 0);
            this.ISBNLabel.Name = "ISBNLabel";
            this.ISBNLabel.Size = new System.Drawing.Size(342, 18);
            this.ISBNLabel.TabIndex = 0;
            this.ISBNLabel.Text = "ISBN";
            this.ISBNLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ISBNBox
            // 
            this.ISBNBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ISBNBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.ISBNBox.Controls.Add(this.ISBNField);
            this.ISBNBox.Location = new System.Drawing.Point(0, 21);
            this.ISBNBox.Name = "ISBNBox";
            this.ISBNBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.ISBNBox.Size = new System.Drawing.Size(342, 38);
            this.ISBNBox.TabIndex = 1;
            // 
            // ISBNField
            // 
            this.ISBNField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.ISBNField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ISBNField.Dock = System.Windows.Forms.DockStyle.Top;
            this.ISBNField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ISBNField.Location = new System.Drawing.Point(9, 9);
            this.ISBNField.Name = "ISBNField";
            this.ISBNField.Size = new System.Drawing.Size(324, 17);
            this.ISBNField.TabIndex = 0;
            // 
            // fields150
            // 
            this.fields150.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fields150.ColumnCount = 2;
            this.fields150.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields150.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields150.Controls.Add(this.CallNumberCell);
            this.fields150.Controls.Add(this.SubjectCell);
            this.fields150.Location = new System.Drawing.Point(0, 150);
            this.fields150.Name = "fields150";
            this.fields150.RowCount = 1;
            this.fields150.Size = new System.Drawing.Size(700, 60);
            this.fields150.TabIndex = 2;
            // 
            // CallNumberCell
            // 
            this.CallNumberCell.Controls.Add(this.CallNumberLabel);
            this.CallNumberCell.Controls.Add(this.CallNumberBox);
            this.CallNumberCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CallNumberCell.Location = new System.Drawing.Point(0, 0);
            this.CallNumberCell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.CallNumberCell.Name = "CallNumberCell";
            this.CallNumberCell.Size = new System.Drawing.Size(342, 60);
            this.CallNumberCell.TabIndex = 0;
            // 
            // CallNumberLabel
            // 
            this.CallNumberLabel.BackColor = System.Drawing.Color.Transparent;
            this.CallNumberLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.CallNumberLabel.Location = new System.Drawing.Point(0, 0);
            this.CallNumberLabel.Name = "CallNumberLabel";
            this.CallNumberLabel.Size = new System.Drawing.Size(342, 18);
            this.CallNumberLabel.TabIndex = 0;
            this.CallNumberLabel.Text = "Call number";
            this.CallNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CallNumberBox
            // 
            this.CallNumberBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CallNumberBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.CallNumberBox.Controls.Add(this.CallNumberField);
            this.CallNumberBox.Location = new System.Drawing.Point(0, 21);
            this.CallNumberBox.Name = "CallNumberBox";
            this.CallNumberBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.CallNumberBox.Size = new System.Drawing.Size(342, 38);
            this.CallNumberBox.TabIndex = 1;
            // 
            // CallNumberField
            // 
            this.CallNumberField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.CallNumberField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CallNumberField.Dock = System.Windows.Forms.DockStyle.Top;
            this.CallNumberField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.CallNumberField.Location = new System.Drawing.Point(9, 9);
            this.CallNumberField.Name = "CallNumberField";
            this.CallNumberField.Size = new System.Drawing.Size(324, 17);
            this.CallNumberField.TabIndex = 0;
            // 
            // SubjectCell
            // 
            this.SubjectCell.Controls.Add(this.SubjectLabel);
            this.SubjectCell.Controls.Add(this.SubjectBox);
            this.SubjectCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SubjectCell.Location = new System.Drawing.Point(358, 0);
            this.SubjectCell.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.SubjectCell.Name = "SubjectCell";
            this.SubjectCell.Size = new System.Drawing.Size(342, 60);
            this.SubjectCell.TabIndex = 1;
            // 
            // SubjectLabel
            // 
            this.SubjectLabel.BackColor = System.Drawing.Color.Transparent;
            this.SubjectLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.SubjectLabel.Location = new System.Drawing.Point(0, 0);
            this.SubjectLabel.Name = "SubjectLabel";
            this.SubjectLabel.Size = new System.Drawing.Size(342, 18);
            this.SubjectLabel.TabIndex = 0;
            this.SubjectLabel.Text = "Subject";
            this.SubjectLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SubjectBox
            // 
            this.SubjectBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SubjectBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.SubjectBox.Controls.Add(this.SubjectField);
            this.SubjectBox.Location = new System.Drawing.Point(0, 21);
            this.SubjectBox.Name = "SubjectBox";
            this.SubjectBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.SubjectBox.Size = new System.Drawing.Size(342, 38);
            this.SubjectBox.TabIndex = 1;
            // 
            // SubjectField
            // 
            this.SubjectField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.SubjectField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SubjectField.Dock = System.Windows.Forms.DockStyle.Top;
            this.SubjectField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.SubjectField.Location = new System.Drawing.Point(9, 9);
            this.SubjectField.Name = "SubjectField";
            this.SubjectField.Size = new System.Drawing.Size(324, 17);
            this.SubjectField.TabIndex = 0;
            // 
            // fields225
            // 
            this.fields225.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fields225.ColumnCount = 2;
            this.fields225.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields225.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.fields225.Controls.Add(this.PublisherCell);
            this.fields225.Controls.Add(this.PublicationYearCell);
            this.fields225.Location = new System.Drawing.Point(0, 225);
            this.fields225.Name = "fields225";
            this.fields225.RowCount = 1;
            this.fields225.Size = new System.Drawing.Size(700, 60);
            this.fields225.TabIndex = 3;
            // 
            // PublisherCell
            // 
            this.PublisherCell.Controls.Add(this.PublisherLabel);
            this.PublisherCell.Controls.Add(this.PublisherBox);
            this.PublisherCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PublisherCell.Location = new System.Drawing.Point(0, 0);
            this.PublisherCell.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.PublisherCell.Name = "PublisherCell";
            this.PublisherCell.Size = new System.Drawing.Size(342, 60);
            this.PublisherCell.TabIndex = 0;
            // 
            // PublisherLabel
            // 
            this.PublisherLabel.BackColor = System.Drawing.Color.Transparent;
            this.PublisherLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.PublisherLabel.Location = new System.Drawing.Point(0, 0);
            this.PublisherLabel.Name = "PublisherLabel";
            this.PublisherLabel.Size = new System.Drawing.Size(342, 18);
            this.PublisherLabel.TabIndex = 0;
            this.PublisherLabel.Text = "Publisher";
            this.PublisherLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PublisherBox
            // 
            this.PublisherBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PublisherBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.PublisherBox.Controls.Add(this.PublisherField);
            this.PublisherBox.Location = new System.Drawing.Point(0, 21);
            this.PublisherBox.Name = "PublisherBox";
            this.PublisherBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.PublisherBox.Size = new System.Drawing.Size(342, 38);
            this.PublisherBox.TabIndex = 1;
            // 
            // PublisherField
            // 
            this.PublisherField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.PublisherField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PublisherField.Dock = System.Windows.Forms.DockStyle.Top;
            this.PublisherField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.PublisherField.Location = new System.Drawing.Point(9, 9);
            this.PublisherField.Name = "PublisherField";
            this.PublisherField.Size = new System.Drawing.Size(324, 17);
            this.PublisherField.TabIndex = 0;
            // 
            // PublicationYearCell
            // 
            this.PublicationYearCell.Controls.Add(this.PublicationYearLabel);
            this.PublicationYearCell.Controls.Add(this.PublicationYearBox);
            this.PublicationYearCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PublicationYearCell.Location = new System.Drawing.Point(358, 0);
            this.PublicationYearCell.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.PublicationYearCell.Name = "PublicationYearCell";
            this.PublicationYearCell.Size = new System.Drawing.Size(342, 60);
            this.PublicationYearCell.TabIndex = 1;
            // 
            // PublicationYearLabel
            // 
            this.PublicationYearLabel.BackColor = System.Drawing.Color.Transparent;
            this.PublicationYearLabel.Font = new System.Drawing.Font("Geist SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.PublicationYearLabel.Location = new System.Drawing.Point(0, 0);
            this.PublicationYearLabel.Name = "PublicationYearLabel";
            this.PublicationYearLabel.Size = new System.Drawing.Size(342, 18);
            this.PublicationYearLabel.TabIndex = 0;
            this.PublicationYearLabel.Text = "Publication year";
            this.PublicationYearLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PublicationYearBox
            // 
            this.PublicationYearBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PublicationYearBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.PublicationYearBox.Controls.Add(this.PublicationYearField);
            this.PublicationYearBox.Location = new System.Drawing.Point(0, 21);
            this.PublicationYearBox.Name = "PublicationYearBox";
            this.PublicationYearBox.Padding = new System.Windows.Forms.Padding(9, 9, 9, 0);
            this.PublicationYearBox.Size = new System.Drawing.Size(342, 38);
            this.PublicationYearBox.TabIndex = 1;
            // 
            // PublicationYearField
            // 
            this.PublicationYearField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(250)))));
            this.PublicationYearField.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.PublicationYearField.Dock = System.Windows.Forms.DockStyle.Top;
            this.PublicationYearField.Font = new System.Drawing.Font("Geist", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.PublicationYearField.Location = new System.Drawing.Point(9, 9);
            this.PublicationYearField.Name = "PublicationYearField";
            this.PublicationYearField.Size = new System.Drawing.Size(324, 17);
            this.PublicationYearField.TabIndex = 0;
            // 
            // actions300
            // 
            this.actions300.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.actions300.Controls.Add(this.SaveTitleButton);
            this.actions300.Controls.Add(this.MoreDetailsButton);
            this.actions300.Controls.Add(this.CancelButton);
            this.actions300.Location = new System.Drawing.Point(0, 300);
            this.actions300.Name = "actions300";
            this.actions300.Size = new System.Drawing.Size(700, 35);
            this.actions300.TabIndex = 4;
            this.actions300.WrapContents = false;
            // 
            // SaveTitleButton
            // 
            this.SaveTitleButton.AutoSize = true;
            this.SaveTitleButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SaveTitleButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.SaveTitleButton.FlatAppearance.BorderSize = 0;
            this.SaveTitleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SaveTitleButton.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.SaveTitleButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.SaveTitleButton.Location = new System.Drawing.Point(0, 0);
            this.SaveTitleButton.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.SaveTitleButton.MinimumSize = new System.Drawing.Size(79, 35);
            this.SaveTitleButton.Name = "SaveTitleButton";
            this.SaveTitleButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.SaveTitleButton.Size = new System.Drawing.Size(85, 35);
            this.SaveTitleButton.TabIndex = 0;
            this.SaveTitleButton.Text = "Save title";
            this.SaveTitleButton.UseVisualStyleBackColor = false;
            // 
            // MoreDetailsButton
            // 
            this.MoreDetailsButton.AutoSize = true;
            this.MoreDetailsButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.MoreDetailsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(236)))), ((int)(((byte)(226)))));
            this.MoreDetailsButton.FlatAppearance.BorderSize = 0;
            this.MoreDetailsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MoreDetailsButton.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.MoreDetailsButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.MoreDetailsButton.Location = new System.Drawing.Point(94, 0);
            this.MoreDetailsButton.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.MoreDetailsButton.MinimumSize = new System.Drawing.Size(96, 35);
            this.MoreDetailsButton.Name = "MoreDetailsButton";
            this.MoreDetailsButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.MoreDetailsButton.Size = new System.Drawing.Size(102, 35);
            this.MoreDetailsButton.TabIndex = 1;
            this.MoreDetailsButton.Text = "More details";
            this.MoreDetailsButton.UseVisualStyleBackColor = false;
            // 
            // CancelButton
            // 
            this.CancelButton.AutoSize = true;
            this.CancelButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(236)))), ((int)(((byte)(226)))));
            this.CancelButton.FlatAppearance.BorderSize = 0;
            this.CancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CancelButton.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.CancelButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.CancelButton.Location = new System.Drawing.Point(205, 0);
            this.CancelButton.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.CancelButton.MinimumSize = new System.Drawing.Size(64, 35);
            this.CancelButton.Name = "CancelButton";
            this.CancelButton.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.CancelButton.Size = new System.Drawing.Size(70, 35);
            this.CancelButton.TabIndex = 2;
            this.CancelButton.Text = "Cancel";
            this.CancelButton.UseVisualStyleBackColor = false;
            // 
            // NewTitleView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.Controls.Add(this.fields0);
            this.Controls.Add(this.fields75);
            this.Controls.Add(this.fields150);
            this.Controls.Add(this.fields225);
            this.Controls.Add(this.actions300);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.Name = "NewTitleView";
            this.Size = new System.Drawing.Size(700, 335);
            this.fields0.ResumeLayout(false);
            this.TitleCell.ResumeLayout(false);
            this.TitleBox.ResumeLayout(false);
            this.TitleBox.PerformLayout();
            this.ResourceTypeCell.ResumeLayout(false);
            this.ResourceTypeBox.ResumeLayout(false);
            this.ResourceTypeBox.PerformLayout();
            this.fields75.ResumeLayout(false);
            this.AuthorOrEditorCell.ResumeLayout(false);
            this.AuthorOrEditorBox.ResumeLayout(false);
            this.AuthorOrEditorBox.PerformLayout();
            this.ISBNCell.ResumeLayout(false);
            this.ISBNBox.ResumeLayout(false);
            this.ISBNBox.PerformLayout();
            this.fields150.ResumeLayout(false);
            this.CallNumberCell.ResumeLayout(false);
            this.CallNumberBox.ResumeLayout(false);
            this.CallNumberBox.PerformLayout();
            this.SubjectCell.ResumeLayout(false);
            this.SubjectBox.ResumeLayout(false);
            this.SubjectBox.PerformLayout();
            this.fields225.ResumeLayout(false);
            this.PublisherCell.ResumeLayout(false);
            this.PublisherBox.ResumeLayout(false);
            this.PublisherBox.PerformLayout();
            this.PublicationYearCell.ResumeLayout(false);
            this.PublicationYearBox.ResumeLayout(false);
            this.PublicationYearBox.PerformLayout();
            this.actions300.ResumeLayout(false);
            this.actions300.PerformLayout();
            this.ResumeLayout(false);

        }

        private TableLayoutPanel fields0;
        private Panel TitleCell;
        internal Label TitleLabel;
        private Panel TitleBox;
        internal TextBox TitleField;
        private Panel ResourceTypeCell;
        internal Label ResourceTypeLabel;
        private Panel ResourceTypeBox;
        internal TextBox ResourceTypeField;
        private TableLayoutPanel fields75;
        private Panel AuthorOrEditorCell;
        internal Label AuthorOrEditorLabel;
        private Panel AuthorOrEditorBox;
        internal TextBox AuthorOrEditorField;
        private Panel ISBNCell;
        internal Label ISBNLabel;
        private Panel ISBNBox;
        internal TextBox ISBNField;
        private TableLayoutPanel fields150;
        private Panel CallNumberCell;
        internal Label CallNumberLabel;
        private Panel CallNumberBox;
        internal TextBox CallNumberField;
        private Panel SubjectCell;
        internal Label SubjectLabel;
        private Panel SubjectBox;
        internal TextBox SubjectField;
        private TableLayoutPanel fields225;
        private Panel PublisherCell;
        internal Label PublisherLabel;
        private Panel PublisherBox;
        internal TextBox PublisherField;
        private Panel PublicationYearCell;
        internal Label PublicationYearLabel;
        private Panel PublicationYearBox;
        internal TextBox PublicationYearField;
        private FlowLayoutPanel actions300;
        internal Button SaveTitleButton;
        internal Button MoreDetailsButton;
        internal Button CancelButton;
    }
}
