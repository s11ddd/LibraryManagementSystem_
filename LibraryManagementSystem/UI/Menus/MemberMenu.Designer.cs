namespace LibraryManagementSystem.UI.Menus
{
    partial class MemberMenu
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MemberMenu));
            this.mascot = new System.Windows.Forms.PictureBox();
            this.libraryLabel = new System.Windows.Forms.Label();
            this.roleLabel = new System.Windows.Forms.Label();
            this.accountButton = new System.Windows.Forms.Button();
            this.catalogButton = new System.Windows.Forms.Button();
            this.signoutButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.Name = "MemberMenu";
            this.Size = new System.Drawing.Size(265, 768);
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.mascot.Name = "mascot";
            this.mascot.Location = new System.Drawing.Point(35, 20);
            this.mascot.Size = new System.Drawing.Size(194, 172);
            this.mascot.BackColor = System.Drawing.Color.Transparent;
            this.mascot.Image = ((System.Drawing.Image)(resources.GetObject("mascot.Image")));
            this.mascot.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.libraryLabel.Name = "libraryLabel";
            this.libraryLabel.Location = new System.Drawing.Point(32, 192);
            this.libraryLabel.Size = new System.Drawing.Size(210, 48);
            this.libraryLabel.BackColor = System.Drawing.Color.Transparent;
            this.libraryLabel.Text = "Library";
            this.libraryLabel.Font = new System.Drawing.Font("Geist", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.libraryLabel.ForeColor = System.Drawing.Color.FromArgb(255, 251, 244);
            this.libraryLabel.UseCompatibleTextRendering = false;
            this.libraryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Location = new System.Drawing.Point(35, 239);
            this.roleLabel.Size = new System.Drawing.Size(200, 25);
            this.roleLabel.BackColor = System.Drawing.Color.Transparent;
            this.roleLabel.Text = "Library Member";
            this.roleLabel.Font = new System.Drawing.Font("Geist", 10F, System.Drawing.FontStyle.Regular);
            this.roleLabel.ForeColor = System.Drawing.Color.FromArgb(255, 251, 244);
            this.roleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.accountButton.Name = "accountButton";
            this.accountButton.Location = new System.Drawing.Point(35, 299);
            this.accountButton.Size = new System.Drawing.Size(208, 35);
            this.accountButton.BackColor = System.Drawing.Color.FromArgb(255, 251, 244);
            this.accountButton.Text = "My account";
            this.accountButton.Font = new System.Drawing.Font("Geist", 10F, System.Drawing.FontStyle.Bold);
            this.accountButton.ForeColor = System.Drawing.Color.FromArgb(112, 31, 56);
            this.accountButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.accountButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.accountButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.accountButton.FlatAppearance.BorderSize = 0;
            this.accountButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.accountButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(112, 31, 56);
            this.catalogButton.Name = "catalogButton";
            this.catalogButton.Location = new System.Drawing.Point(35, 336);
            this.catalogButton.Size = new System.Drawing.Size(208, 35);
            this.catalogButton.BackColor = System.Drawing.Color.Transparent;
            this.catalogButton.Text = "Catalog";
            this.catalogButton.Font = new System.Drawing.Font("Geist", 10F, System.Drawing.FontStyle.Regular);
            this.catalogButton.ForeColor = System.Drawing.Color.FromArgb(255, 251, 244);
            this.catalogButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.catalogButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.catalogButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.catalogButton.FlatAppearance.BorderSize = 0;
            this.catalogButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.catalogButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(112, 31, 56);
            this.signoutButton.Name = "signoutButton";
            this.signoutButton.Location = new System.Drawing.Point(35, 709);
            this.signoutButton.Size = new System.Drawing.Size(208, 35);
            this.signoutButton.BackColor = System.Drawing.Color.Transparent;
            this.signoutButton.Text = "Sign out";
            this.signoutButton.Font = new System.Drawing.Font("Geist", 10F, System.Drawing.FontStyle.Regular);
            this.signoutButton.ForeColor = System.Drawing.Color.FromArgb(255, 251, 244);
            this.signoutButton.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.signoutButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.signoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signoutButton.FlatAppearance.BorderSize = 0;
            this.signoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signoutButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(112, 31, 56);
            this.Controls.Add(this.mascot);
            this.Controls.Add(this.libraryLabel);
            this.Controls.Add(this.roleLabel);
            this.Controls.Add(this.accountButton);
            this.Controls.Add(this.catalogButton);
            this.Controls.Add(this.signoutButton);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;

            this.memberServicesLabel = new System.Windows.Forms.Label();
            this.memberServicesLabel.Name = "memberServicesLabel";
            this.memberServicesLabel.Text = "MEMBER SERVICES";
            this.memberServicesLabel.BackColor = System.Drawing.Color.Transparent;
            this.memberServicesLabel.ForeColor = System.Drawing.Color.FromArgb(255, 192, 190);
            this.memberServicesLabel.Font = new System.Drawing.Font("Geist", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.memberServicesLabel.Location = new System.Drawing.Point(44, 275);
            this.memberServicesLabel.Size = new System.Drawing.Size(195, 22);
            this.memberServicesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Controls.Add(this.memberServicesLabel);
            this.accountButton.TabIndex = 0;
            this.catalogButton.TabIndex = 1;
            this.signoutButton.TabIndex = 2;
            this.signoutButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.PictureBox mascot;
        private System.Windows.Forms.Label libraryLabel;
        private System.Windows.Forms.Label roleLabel;
        private System.Windows.Forms.Button accountButton;
        private System.Windows.Forms.Button catalogButton;
        private System.Windows.Forms.Button signoutButton;
        private System.Windows.Forms.Label memberServicesLabel;
    }
}
