using System.Windows.Forms;

namespace LibraryManagementSystem.UI.Dialogs
{
    public partial class ConfirmPayment : Form
    {
        public ConfirmPayment()
        {
            DoubleBuffered = true;
            InitializeComponent();
            RoundedCorners.Apply(summary, 7);
            RoundedCorners.Apply(BackButton, 7);
            RoundedCorners.Apply(confirm, 7);
            CirculationDialogShape.Apply(this);
        }

        internal void Display(string description, string method, decimal balance, decimal amount)
        {
            Heading.Text = $"Record this {amount:0.00} payment?";
            chargeDescription.Text = description;
            summaryText1.Text = balance.ToString("0.00");
            summaryText2.Text = method + " payment";
            summaryText3.Text = amount.ToString("0.00");
            remainingValue.Text = (balance - amount).ToString("0.00");
        }
    }
}
