using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class WaiveFineDialog : Form
    {
        private decimal accountBalance;
        private decimal limit;
        internal string Reason => reasonField.Text.Trim();
        internal decimal Amount { get; private set; }

        public WaiveFineDialog()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(summary, 7);
            RoundedCorners.Apply(BackButton, 7);
            RoundedCorners.Apply(confirm, 7);
            RoundedCorners.Apply(amountBox, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(reasonBox, 6, Color.FromArgb(223, 206, 197));
            CirculationDialogShape.Apply(this);
            amountField.TextChanged += delegate { UpdatePreview(); };
            reasonField.TextChanged += delegate { UpdatePreview(); };
            UpdatePreview();
        }

        internal void Display(string description, decimal balance, decimal chargeBalance)
        {
            chargeDescription.Text = description;
            accountBalance = balance;
            limit = chargeBalance;
            summaryText1.Text = balance.ToString("0.00");
            amountField.Text = chargeBalance.ToString("0.00");
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            decimal amount;
            bool valid = decimal.TryParse(amountField.Text, out amount) && amount > 0 &&
                         amount <= limit && decimal.Round(amount, 2) == amount;
            Amount = valid ? amount : 0;
            summaryText3.Text = valid ? (accountBalance - amount).ToString("0.00") : "";
            confirm.Enabled = valid && !string.IsNullOrWhiteSpace(reasonField.Text);
        }
    }
}
