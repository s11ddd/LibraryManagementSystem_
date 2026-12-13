using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    partial class ConfirmSignOutDialog
    {
        private void InitializeComponent()
        {
            this.actions = new FlowLayoutPanel();
            this.cancelButton = new Button();
            this.confirmButton = new Button();
            this.Heading = new Label();
            this.messageLabel = new Label();
            this.close = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(452, 145);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.ForeColor = Color.FromArgb(56, 37, 42);
            this.actions.Name = "actions";
            this.actions.Location = new Point(21, 89);
            this.actions.Size = new Size(410, 35);
            this.actions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.actions.WrapContents = false;
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Location = new Point(0, 0);
            this.cancelButton.Size = new Size(68, 35);
            this.cancelButton.Text = "Cancel";
            this.cancelButton.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.cancelButton.AutoSize = true;
            this.cancelButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.cancelButton.MinimumSize = new Size(68, 35);
            this.cancelButton.Padding = new Padding(6, 0, 6, 0);
            this.cancelButton.Margin = new Padding(0, 0, 9, 0);
            this.cancelButton.FlatStyle = FlatStyle.Flat;
            this.cancelButton.FlatAppearance.BorderSize = 0;
            this.cancelButton.BackColor = Color.FromArgb(246, 236, 226);
            this.cancelButton.ForeColor = Color.FromArgb(112, 31, 56);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Location = new Point(0, 0);
            this.confirmButton.Size = new Size(81, 35);
            this.confirmButton.Text = "Sign out";
            this.confirmButton.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.confirmButton.AutoSize = true;
            this.confirmButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.confirmButton.MinimumSize = new Size(81, 35);
            this.confirmButton.Padding = new Padding(6, 0, 6, 0);
            this.confirmButton.Margin = new Padding(0, 0, 9, 0);
            this.confirmButton.FlatStyle = FlatStyle.Flat;
            this.confirmButton.FlatAppearance.BorderSize = 0;
            this.confirmButton.BackColor = Color.FromArgb(112, 31, 56);
            this.confirmButton.ForeColor = Color.FromArgb(255, 251, 244);
            this.Heading.Name = "Heading";
            this.Heading.Location = new Point(18, 19);
            this.Heading.Size = new Size(380, 29);
            this.Heading.Font = new Font("Geist SemiBold", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.Heading.Text = "Sign out?";
            this.Heading.TextAlign = ContentAlignment.MiddleLeft;
            this.Heading.BackColor = Color.Transparent;
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Location = new Point(18, 55);
            this.messageLabel.Size = new Size(412, 24);
            this.messageLabel.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.messageLabel.Text = "Are you sure you want to sign out of your account?";
            this.messageLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.messageLabel.BackColor = Color.Transparent;
            this.messageLabel.AutoEllipsis = true;
            this.AcceptButton = this.cancelButton;
            this.Text = "Sign out";
            this.close.Name = "close";
            this.close.Location = new Point(410, 9);
            this.close.Size = new Size(30, 30);
            this.close.Text = "×";
            this.close.FlatStyle = FlatStyle.Flat;
            this.close.FlatAppearance.BorderSize = 0;
            this.close.DialogResult = DialogResult.Cancel;
            this.close.Font = new Font("Geist", 18F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.CancelButton = this.cancelButton;
            this.cancelButton.DialogResult = DialogResult.Cancel;
            this.confirmButton.DialogResult = DialogResult.OK;
            this.Controls.Add(this.actions);
            this.actions.Controls.Add(this.cancelButton);
            this.actions.Controls.Add(this.confirmButton);
            this.Controls.Add(this.Heading);
            this.Controls.Add(this.messageLabel);
            this.Controls.Add(this.close);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private FlowLayoutPanel actions;
        private Button cancelButton;
        private Button confirmButton;
        private Label Heading;
        private Label messageLabel;
        private Button close;
    }
}
