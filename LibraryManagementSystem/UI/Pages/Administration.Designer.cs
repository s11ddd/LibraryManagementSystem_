using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.AdministrationPanels;

namespace LibraryManagementSystem.UI.Pages
{
    partial class Administration
    {
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Administration));
            this.heading = new Label();
            this.bell = new PictureBox();
            this.workspace = new Panel();
            this.rules = new BorrowingRulesView();
            this.accounts = new UserAccountsView();
            this.confirmation = new Label();
            this.SuspendLayout();
            this.workspace.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(815, 768);
            this.AutoScroll = true;
            this.BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.heading.Name = "heading";
            this.heading.AutoSize = true;
            this.heading.Location = new Point(31, 31);
            this.heading.MinimumSize = new Size(0, 48);
            this.heading.Padding = new Padding(0, 0, 0, 4);
            this.heading.Font = new Font("Geist", 33F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.heading.BackColor = Color.Transparent;
            this.heading.ForeColor = Color.FloralWhite;
            this.heading.TextAlign = ContentAlignment.MiddleLeft;
            this.heading.Text = "Administration";
            this.bell.Location = new Point(724, 48);
            this.bell.Size = new Size(27, 27);
            this.bell.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.bell.SizeMode = PictureBoxSizeMode.Zoom;
            this.bell.BackColor = Color.Transparent;
            this.bell.Image = (Image)resources.GetObject("bell.Image");
            this.workspace.Name = "workspace";
            this.workspace.Location = new Point(34, 104);
            this.workspace.Size = new Size(748, 436);
            this.workspace.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.workspace.BackColor = Color.FromArgb(255, 251, 244);
            this.confirmation.Name = "confirmation";
            this.confirmation.Location = new Point(24, 25);
            this.confirmation.Size = new Size(700, 33);
            this.confirmation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.confirmation.Visible = false;
            this.confirmation.Text = "";
            this.confirmation.TextAlign = ContentAlignment.MiddleLeft;
            this.confirmation.ForeColor = Color.FromArgb(56, 37, 42);
            this.confirmation.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.confirmation.Padding = new Padding(9, 0, 0, 0);
            this.workspace.Controls.Add(this.confirmation);
            this.rules.Name = "rules";
            this.rules.Location = new Point(24, 25);
            this.rules.Size = new Size(700, 387);
            this.rules.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.rules.Visible = true;
            this.workspace.Controls.Add(this.rules);
            this.accounts.Name = "accounts";
            this.accounts.Location = new Point(24, 25);
            this.accounts.Size = new Size(700, 322);
            this.accounts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.accounts.Visible = false;
            this.workspace.Controls.Add(this.accounts);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.bell);
            this.Controls.Add(this.workspace);
            this.workspace.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Label heading;
        private PictureBox bell;
        private Panel workspace;
        private Label confirmation;
        private BorrowingRulesView rules;
        private UserAccountsView accounts;
    }
}
