using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    partial class MemberLoginDialog
    {
        private Button togglePassword;

        private void InitializeComponent()
        {
            this.heading = new Label();
            this.card = new Label();
            this.password = new Label();
            this.instructions = new Label();
            this.view = new Button();
            this.close = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(452, 189);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.ForeColor = Color.FromArgb(56, 37, 42);
            this.heading.Name = "heading";
            this.heading.Location = new Point(18, 21);
            this.heading.Size = new Size(370, 26);
            this.heading.Text = "Member login created";
            this.heading.Font = new Font("Geist SemiBold", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.heading.TextAlign = ContentAlignment.MiddleLeft;
            this.heading.BackColor = Color.Transparent;
            this.card.Name = "card";
            this.card.Location = new Point(18, 59);
            this.card.Size = new Size(414, 18);
            this.card.Text = "Library card number:";
            this.card.Font = new Font("Geist", 12.2F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.card.TextAlign = ContentAlignment.MiddleLeft;
            this.card.BackColor = Color.Transparent;
            this.password.Name = "password";
            this.password.Location = new Point(18, 83);
            this.password.Size = new Size(380, 22);
            this.password.Text = "Temporary password:";
            this.password.Font = new Font("Geist", 12.2F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.password.TextAlign = ContentAlignment.MiddleLeft;
            this.password.BackColor = Color.Transparent;
            this.instructions.Name = "instructions";
            this.instructions.Location = new Point(18, 104);
            this.instructions.Size = new Size(417, 20);
            this.instructions.Text = "Share privately. The member must change it at first sign-in.";
            this.instructions.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.instructions.TextAlign = ContentAlignment.MiddleLeft;
            this.instructions.BackColor = Color.Transparent;
            this.view.Name = "view";
            this.view.Location = new Point(21, 134);
            this.view.Size = new Size(170, 35);
            this.view.MinimumSize = new Size(170, 35);
            this.view.AutoSize = true;
            this.view.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.view.Padding = new Padding(7, 0, 7, 0);
            this.view.Text = "View member record";
            this.view.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.view.FlatStyle = FlatStyle.Flat;
            this.view.FlatAppearance.BorderSize = 0;
            this.view.UseVisualStyleBackColor = false;
            this.view.BackColor = Color.FromArgb(112, 31, 56);
            this.view.ForeColor = Color.FromArgb(255, 251, 244);
            this.close.Name = "close";
            this.close.Location = new Point(410, 9);
            this.close.Size = new Size(30, 30);
            this.close.Text = "×";
            this.close.Font = new Font("Geist", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.close.FlatStyle = FlatStyle.Flat;
            this.close.FlatAppearance.BorderSize = 0;
            this.close.UseVisualStyleBackColor = false;
            this.close.BackColor = Color.FromArgb(255, 251, 244);
            this.close.ForeColor = Color.FromArgb(112, 31, 56);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.card);
            this.togglePassword = new Button();
            this.togglePassword.Name = "togglePassword";
            this.togglePassword.Location = new Point(401, 80);
            this.togglePassword.Size = new Size(28, 28);
            this.togglePassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.togglePassword.FlatStyle = FlatStyle.Flat;
            this.togglePassword.FlatAppearance.BorderSize = 0;
            this.togglePassword.Cursor = Cursors.Hand;
            this.togglePassword.AccessibleName = "Show temporary password";
            this.Controls.Add(this.togglePassword);
            this.Controls.Add(this.password);
            this.Controls.Add(this.instructions);
            this.Controls.Add(this.view);
            this.Controls.Add(this.close);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label heading;
        private Label card;
        private Label password;
        private Label instructions;
        private Button view;
        private Button close;
    }
}
