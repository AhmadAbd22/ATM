namespace Project_Final
{
    public partial class FastCash : Form
    {
        public FastCash()
        {
            InitializeComponent();
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ProcessWithdrawal(double amount)
        {
            try
            {
                if (MyUtilities.account == null)
                {
                    MyUtilities.ShowErrorMessage("Account not found");
                    return;
                }

                bool successful = MyUtilities.account.WithdrawAmount(amount);
                if (successful)
                {
                    this.Hide();
                    var page = new Homepagecs();
                    page.Show();
                }
            }
            catch (Exception ex)
            {
                MyUtilities.ShowErrorMessage($"Error processing withdrawal: {ex.Message}");
            }
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            ProcessWithdrawal(500);
        }

        private void button4_Click(object? sender, EventArgs e)
        {
            ProcessWithdrawal(1000);
        }

        private void button5_Click(object? sender, EventArgs e)
        {
            ProcessWithdrawal(2000);
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            ProcessWithdrawal(5000);
        }

        private void button7_Click(object? sender, EventArgs e)
        {
            ProcessWithdrawal(10000);
        }

        private void button8_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var withdraw = new Withdraw();
            withdraw.Show();
        }

        private void button9_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var homepagecs = new Homepagecs();
            homepagecs.Show();
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
