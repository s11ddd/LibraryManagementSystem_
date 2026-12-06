using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Pages
{
    partial class Circulation
    {
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Circulation));
            this.heading = new System.Windows.Forms.Label();
            this.bell = new System.Windows.Forms.PictureBox();
            this.workspace = new System.Windows.Forms.Panel();
            this.tabs = new FlowLayoutPanel();
            this.checkout = new System.Windows.Forms.Button();
            this.returns = new System.Windows.Forms.Button();
            this.renew = new System.Windows.Forms.Button();
            this.processPanel = new System.Windows.Forms.Panel();
            this.checkoutView = new LibraryManagementSystem.UI.Pages.CirculationPanels.CheckoutView();
            this.returnView = new LibraryManagementSystem.UI.Pages.CirculationPanels.ReturnView();
            this.renewView = new LibraryManagementSystem.UI.Pages.CirculationPanels.RenewView();
            ((System.ComponentModel.ISupportInitialize)(this.bell)).BeginInit();
            this.workspace.SuspendLayout();
            this.processPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.BackColor = System.Drawing.Color.Transparent;
            this.heading.Font = new System.Drawing.Font("Geist", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.heading.Location = new System.Drawing.Point(32, 31);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(480, 48);
            this.heading.TabIndex = 0;
            this.heading.Text = "Circulation";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bell
            // 
            this.bell.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bell.BackColor = System.Drawing.Color.Transparent;
            this.bell.Image = ((System.Drawing.Image)(resources.GetObject("bell.Image")));
            this.bell.Location = new System.Drawing.Point(722, 43);
            this.bell.Name = "bell";
            this.bell.Size = new System.Drawing.Size(36, 36);
            this.bell.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bell.TabIndex = 1;
            this.bell.TabStop = false;
            // 
            // workspace
            // 
            this.workspace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.workspace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.tabs.Name = "tabs";
            this.tabs.Location = new Point(24, 24);
            this.tabs.AutoSize = true;
            this.tabs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.tabs.WrapContents = false;
            this.workspace.Controls.Add(this.tabs);
            this.tabs.Controls.Add(this.checkout);
            this.tabs.Controls.Add(this.returns);
            this.tabs.Controls.Add(this.renew);
            this.workspace.Controls.Add(this.processPanel);
            this.workspace.Location = new System.Drawing.Point(34, 104);
            this.workspace.Name = "workspace";
            this.workspace.Size = new System.Drawing.Size(748, 461);
            this.workspace.TabIndex = 2;
            // 
            // checkout
            // 
            this.checkout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.checkout.FlatAppearance.BorderSize = 0;
            this.checkout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkout.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.checkout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.checkout.Location = new System.Drawing.Point(24, 24);
            this.checkout.Name = "checkout";
            this.checkout.Size = new System.Drawing.Size(91, 35);
            this.checkout.TabIndex = 0;
            this.checkout.AutoSize = true;
            this.checkout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.checkout.MinimumSize = new Size(91, 35);
            this.checkout.Padding = new Padding(7, 0, 7, 0);
            this.checkout.Margin = new Padding(0, 0, 0, 0);
            this.checkout.Text = "Check out";
            this.checkout.UseVisualStyleBackColor = false;
            // 
            // returns
            // 
            this.returns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(237)))), ((int)(((byte)(228)))));
            this.returns.FlatAppearance.BorderSize = 0;
            this.returns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.returns.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.returns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.returns.Location = new System.Drawing.Point(122, 24);
            this.returns.Name = "returns";
            this.returns.Size = new System.Drawing.Size(91, 35);
            this.returns.TabIndex = 1;
            this.returns.AutoSize = true;
            this.returns.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.returns.MinimumSize = new Size(91, 35);
            this.returns.Padding = new Padding(7, 0, 7, 0);
            this.returns.Margin = new Padding(7, 0, 0, 0);
            this.returns.Text = "Return";
            this.returns.UseVisualStyleBackColor = false;
            // 
            // renew
            // 
            this.renew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(237)))), ((int)(((byte)(228)))));
            this.renew.FlatAppearance.BorderSize = 0;
            this.renew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.renew.Font = new System.Drawing.Font("Geist SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.renew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.renew.Location = new System.Drawing.Point(220, 24);
            this.renew.Name = "renew";
            this.renew.Size = new System.Drawing.Size(91, 35);
            this.renew.TabIndex = 2;
            this.renew.AutoSize = true;
            this.renew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.renew.MinimumSize = new Size(91, 35);
            this.renew.Padding = new Padding(7, 0, 7, 0);
            this.renew.Margin = new Padding(7, 0, 0, 0);
            this.renew.Text = "Renew";
            this.renew.UseVisualStyleBackColor = false;
            this.renew.Click += new System.EventHandler(this.renew_Click);
            // 
            // processPanel
            // 
            this.processPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.processPanel.Controls.Add(this.checkoutView);
            this.processPanel.Controls.Add(this.returnView);
            this.processPanel.Controls.Add(this.renewView);
            this.processPanel.Location = new System.Drawing.Point(24, 75);
            this.processPanel.Name = "processPanel";
            this.processPanel.Size = new System.Drawing.Size(700, 362);
            this.processPanel.TabIndex = 3;
            // 
            // checkoutView
            // 
            this.checkoutView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.checkoutView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkoutView.Font = new System.Drawing.Font("Geist", 10F);
            this.checkoutView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.checkoutView.Location = new System.Drawing.Point(0, 0);
            this.checkoutView.Name = "checkoutView";
            this.checkoutView.Size = new System.Drawing.Size(700, 362);
            this.checkoutView.TabIndex = 0;
            this.checkoutView.Load += new System.EventHandler(this.checkoutView_Load);
            // 
            // returnView
            // 
            this.returnView.AssessedFine = null;
            this.returnView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.returnView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.returnView.Font = new System.Drawing.Font("Geist", 10F);
            this.returnView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.returnView.Location = new System.Drawing.Point(0, 0);
            this.returnView.Name = "returnView";
            this.returnView.ReturnDate = null;
            this.returnView.Size = new System.Drawing.Size(700, 362);
            this.returnView.TabIndex = 1;
            this.returnView.Visible = false;
            // 
            // renewView
            // 
            this.renewView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(244)))));
            this.renewView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.renewView.Font = new System.Drawing.Font("Geist", 10F);
            this.renewView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.renewView.Location = new System.Drawing.Point(0, 0);
            this.renewView.Name = "renewView";
            this.renewView.NewDueDate = null;
            this.renewView.RenewalsAfterConfirmation = null;
            this.renewView.Size = new System.Drawing.Size(700, 362);
            this.renewView.TabIndex = 2;
            this.renewView.Visible = false;
            // 
            // Circulation
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(31)))), ((int)(((byte)(56)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.heading);
            this.Controls.Add(this.bell);
            this.Controls.Add(this.workspace);
            this.Font = new System.Drawing.Font("Geist", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(37)))), ((int)(((byte)(42)))));
            this.Name = "Circulation";
            this.Size = new System.Drawing.Size(815, 768);
            ((System.ComponentModel.ISupportInitialize)(this.bell)).EndInit();
            this.workspace.ResumeLayout(false);
            this.processPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label heading;
        private PictureBox bell;
        private Panel workspace;
        private FlowLayoutPanel tabs;
        private Button checkout;
        private Button returns;
        private Button renew;
        private Panel processPanel;
        private CirculationPanels.CheckoutView checkoutView;
        private CirculationPanels.ReturnView returnView;
        private CirculationPanels.RenewView renewView;
    }
}
