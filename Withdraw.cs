namespace Project_Final
{
    public partial class Withdraw : Form
    {
        public Withdraw()
        {
            InitializeComponent();
            if (MyUtilities.account != null)
            {
                labelBalance.Text = MyUtilities.account.getBalance().ToString();
            }
            else
            {
                MyUtilities.ShowErrorMessage("Account not found");
                this.Close();
            }
        }

        private void Withdraw_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textWithdrawAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textWithdrawAmount.Text))
            {
                MyUtilities.ShowErrorMessage("Please enter an amount");
                return;
            }

            if (!double.TryParse(textWithdrawAmount.Text, out double withdrawAmount))
            {
                MyUtilities.ShowErrorMessage("Please enter a valid number");
                return;
            }

            if (withdrawAmount <= 0)
            {
                MyUtilities.ShowErrorMessage("Please enter an amount greater than zero");
                return;
            }

            if (withdrawAmount % 500 != 0)
            {
                MyUtilities.ShowErrorMessage("Amount must be in multiples of 500");
                return;
            }
            if (MyUtilities.account == null)
            {
                MyUtilities.ShowErrorMessage("Account not found");
                return;
            }
            bool successful = MyUtilities.account.WithdrawAmount(withdrawAmount);
            
            if (successful)
            {
                this.Hide();
                Homepagecs page = new Homepagecs();
                page.Show();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Homepagecs homepagecs = new Homepagecs();
            homepagecs.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
