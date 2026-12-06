namespace LibraryManagementSystem.UI
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menu = new LibraryManagementSystem.UI.Menus.LibrarianMenu();
            this.dashboard = new LibraryManagementSystem.UI.Pages.Dashboard();
            this.pageHost = new System.Windows.Forms.Panel();
            this.circulation = new LibraryManagementSystem.UI.Pages.Circulation();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("menu.BackgroundImage")));
            this.menu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(265, 768);
            this.menu.TabIndex = 0;
            // 
            // dashboard
            // 
            this.dashboard.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("dashboard.BackgroundImage")));
            this.dashboard.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.dashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboard.Name = "dashboard";
            this.dashboard.Size = new System.Drawing.Size(815, 768);
            this.dashboard.TabIndex = 1;
            this.dashboard.Load += new System.EventHandler(this.dashboard_Load);
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.MinimumSize = new System.Drawing.Size(920, 685);
            this.ClientSize = new System.Drawing.Size(1080, 768);
            this.pageHost.Name = "pageHost";
            this.pageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.circulation.Name = "circulation";
            this.circulation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.circulation.Visible = false;
            this.members = new LibraryManagementSystem.UI.Pages.Member();
            this.pageHost.Controls.Add(this.dashboard);
            this.members.Name = "members";
            this.members.Dock = System.Windows.Forms.DockStyle.Fill;
            this.members.Visible = false;
            this.catalog = new LibraryManagementSystem.UI.Pages.Catalog();
            this.catalog.Name = "catalog";
            this.catalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.catalog.Visible = false;
            this.inventory = new LibraryManagementSystem.UI.Pages.Inventory();
            this.inventory.Name = "inventory";
            this.inventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inventory.Visible = false;
            this.fines = new LibraryManagementSystem.UI.Pages.Fines();
            this.fines.Name = "fines";
            this.fines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fines.Visible = false;
            this.administration = new LibraryManagementSystem.UI.Pages.Administration();
            this.administration.Name = "administration";
            this.administration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.administration.Visible = false;
            this.pageHost.Controls.Add(this.administration);
            this.reports = new LibraryManagementSystem.UI.Pages.Reports();
            this.reports.Name = "reports";
            this.reports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reports.Visible = false;
            this.pageHost.Controls.Add(this.reports);
            this.pageHost.Controls.Add(this.fines);
            this.pageHost.Controls.Add(this.inventory);
            this.pageHost.Controls.Add(this.catalog);
            this.pageHost.Controls.Add(this.members);
            this.pageHost.Controls.Add(this.circulation);
            this.Controls.Add(this.pageHost);
            this.Controls.Add(this.menu);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System — Librarian";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }
        #endregion

        private LibraryManagementSystem.UI.Pages.Administration administration;
        private LibraryManagementSystem.UI.Pages.Reports reports;
        private LibraryManagementSystem.UI.Pages.Fines fines;
        private LibraryManagementSystem.UI.Pages.Inventory inventory;
        private LibraryManagementSystem.UI.Pages.Catalog catalog;
        private LibraryManagementSystem.UI.Pages.Member members;
        private System.Windows.Forms.Panel pageHost;
        private LibraryManagementSystem.UI.Pages.Circulation circulation;
        private LibraryManagementSystem.UI.Menus.LibrarianMenu menu;
        private LibraryManagementSystem.UI.Pages.Dashboard dashboard;
    }
}
