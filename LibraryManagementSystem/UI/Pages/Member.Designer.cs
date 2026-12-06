using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages
{
    partial class Member
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Member));
            this.heading = new System.Windows.Forms.Label();
            this.bell = new System.Windows.Forms.PictureBox();
            this.workspace = new System.Windows.Forms.Panel();
            this.directory = new LibraryManagementSystem.UI.Pages.MemberPanels.MemberDirectoryView();
            this.record = new LibraryManagementSystem.UI.Pages.MemberPanels.MemberRecordView();
            this.overdue = new LibraryManagementSystem.UI.Pages.MemberPanels.OverdueAccountView();
            this.registration = new LibraryManagementSystem.UI.Pages.MemberPanels.MemberRegistrationView();
            this.editor = new LibraryManagementSystem.UI.Pages.MemberPanels.EditMemberView();
            ((System.ComponentModel.ISupportInitialize)(this.bell)).BeginInit();
            this.workspace.SuspendLayout();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.BackColor = System.Drawing.Color.Transparent;
            this.heading.Font = new System.Drawing.Font("Geist", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.heading.Location = new System.Drawing.Point(31, 37);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(530, 48);
            this.heading.TabIndex = 0;
            this.heading.Text = "Members";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bell
            // 
            this.bell.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bell.BackColor = System.Drawing.Color.Transparent;
            this.bell.Image = ((System.Drawing.Image)(resources.GetObject("bell.Image")));
            this.bell.Location = new System.Drawing.Point(724, 48);
            this.bell.Name = "bell";
            this.bell.Size = new System.Drawing.Size(27, 27);
            this.bell.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bell.TabIndex = 1;
            this.bell.TabStop = false;
            // 
            // workspace
            // 
            this.workspace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.workspace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.workspace.Controls.Add(this.directory);
            this.workspace.Controls.Add(this.record);
            this.workspace.Controls.Add(this.overdue);
            this.workspace.Controls.Add(this.registration);
            this.workspace.Controls.Add(this.editor);
            this.workspace.Location = new System.Drawing.Point(34, 104);
            this.workspace.Name = "workspace";
            this.workspace.Size = new System.Drawing.Size(748, 285);
            this.workspace.TabIndex = 2;
            // 
            // directory
            // 
            this.directory.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.directory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.directory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.directory.Location = new System.Drawing.Point(24, 25);
            this.directory.Name = "directory";
            this.directory.Size = new System.Drawing.Size(700, 237);
            this.directory.TabIndex = 0;
            this.directory.Load += new System.EventHandler(this.directory_Load);
            // 
            // record
            // 
            this.record.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.record.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.record.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.record.Location = new System.Drawing.Point(24, 25);
            this.record.Name = "record";
            this.record.Size = new System.Drawing.Size(700, 310);
            this.record.TabIndex = 1;
            this.record.Visible = false;
            // 
            // overdue
            // 
            this.overdue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.overdue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.overdue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.overdue.Location = new System.Drawing.Point(24, 25);
            this.overdue.Name = "overdue";
            this.overdue.Size = new System.Drawing.Size(700, 178);
            this.overdue.TabIndex = 2;
            this.overdue.Visible = false;
            // 
            // registration
            // 
            this.registration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.registration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.registration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.registration.Location = new System.Drawing.Point(24, 25);
            this.registration.Name = "registration";
            this.registration.Size = new System.Drawing.Size(700, 337);
            this.registration.TabIndex = 3;
            this.registration.Visible = false;
            // 
            // editor
            // 
            this.editor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.editor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.editor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.editor.Location = new System.Drawing.Point(24, 25);
            this.editor.Name = "editor";
            this.editor.Size = new System.Drawing.Size(700, 337);
            this.editor.TabIndex = 4;
            this.editor.Visible = false;
            // 
            // Member
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.heading);
            this.Controls.Add(this.bell);
            this.Controls.Add(this.workspace);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.Name = "Member";
            this.Size = new System.Drawing.Size(815, 768);
            this.Load += new System.EventHandler(this.Member_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bell)).EndInit();
            this.workspace.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label heading;
        private PictureBox bell;
        private Panel workspace;
        private MemberPanels.MemberDirectoryView directory;
        private MemberPanels.MemberRecordView record;
        private MemberPanels.OverdueAccountView overdue;
        private MemberPanels.MemberRegistrationView registration;
        private MemberPanels.EditMemberView editor;
    }
}
