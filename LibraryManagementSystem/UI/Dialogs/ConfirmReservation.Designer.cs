using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    partial class ConfirmReservation
    {
        private void InitializeComponent()
        {
            this.actions = new FlowLayoutPanel();
            this.BackButton = new Button();
            this.confirmButton = new Button();
            this.Heading = new Label();
            this.SelectedTitle = new Label();
            this.close = new Button();
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(452, 174);
            this.BackColor = Color.FromArgb(255, 251, 244);
            this.ForeColor = Color.FromArgb(56, 37, 42);
            this.actions.Name = "actions";
            this.actions.Location = new Point(21, 118);
            this.actions.Size = new Size(431, 35);
            this.actions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.actions.WrapContents = false;
            this.BackButton.Name = "BackButton";
            this.BackButton.Location = new Point(0, 0);
            this.BackButton.Size = new Size(53, 35);
            this.BackButton.Text = "Back";
            this.BackButton.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.BackButton.AutoSize = true;
            this.BackButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.BackButton.MinimumSize = new Size(53, 35);
            this.BackButton.Padding = new Padding(6, 0, 6, 0);
            this.BackButton.Margin = new Padding(0, 0, 9, 0);
            this.BackButton.FlatStyle = FlatStyle.Flat;
            this.BackButton.FlatAppearance.BorderSize = 0;
            this.BackButton.BackColor = Color.FromArgb(246, 236, 226);
            this.BackButton.ForeColor = Color.FromArgb(112, 31, 56);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Location = new Point(0, 0);
            this.confirmButton.Size = new Size(116, 35);
            this.confirmButton.Text = "Confirm reservation";
            this.confirmButton.Font = new Font("Geist SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.confirmButton.AutoSize = true;
            this.confirmButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.confirmButton.MinimumSize = new Size(116, 35);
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
            this.Heading.Text = "Reserve this title?";
            this.Heading.TextAlign = ContentAlignment.MiddleLeft;
            this.Heading.BackColor = Color.Transparent;
            this.SelectedTitle.Name = "SelectedTitle";
            this.SelectedTitle.Location = new Point(18, 55);
            this.SelectedTitle.Size = new Size(412, 24);
            this.SelectedTitle.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.SelectedTitle.Text = "";
            this.SelectedTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.SelectedTitle.BackColor = Color.Transparent;
            this.explanation = new Label();
            this.explanation.Location = new Point(18, 84);
            this.explanation.Size = new Size(412, 27);
            this.explanation.TextAlign = ContentAlignment.MiddleLeft;
            this.explanation.Text = "You will be in line for the next available copy.";
            this.explanation.Font = new Font("Geist", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.Controls.Add(this.explanation);
            this.SelectedTitle.AutoEllipsis = true;
            this.AcceptButton = this.confirmButton;
            this.Text = "Confirm reservation";
            this.close.Name = "close";
            this.close.Location = new Point(410, 9);
            this.close.Size = new Size(30, 30);
            this.close.Text = "×";
            this.close.FlatStyle = FlatStyle.Flat;
            this.close.FlatAppearance.BorderSize = 0;
            this.close.DialogResult = DialogResult.Cancel;
            this.close.Font = new Font("Geist", 18F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.CancelButton = this.close;
            this.BackButton.DialogResult = DialogResult.Cancel;
            this.confirmButton.DialogResult = DialogResult.OK;
            this.Controls.Add(this.actions);
            this.actions.Controls.Add(this.BackButton);
            this.actions.Controls.Add(this.confirmButton);
            this.Controls.Add(this.Heading);
            this.Controls.Add(this.SelectedTitle);
            this.Controls.Add(this.close);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private FlowLayoutPanel actions;
        internal Button BackButton;
        internal Button confirmButton;
        internal Label Heading;
        internal Label SelectedTitle;
        private Label explanation;
        private Button close;
    }
}
