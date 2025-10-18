namespace Project_Final
{
    public partial class BalanceInquiry : Form
    {
        public BalanceInquiry()
        {
            InitializeComponent();
            if (MyUtilities.account != null)
            {
                labelBalanceacc.Text = MyUtilities.account.getAccountNumber().ToString();
                labelBalnceName.Text = MyUtilities.account.getUsername();
                labelBalnceAvail.Text = MyUtilities.account.getBalance().ToString();
            }
            else
            {
                MyUtilities.ShowErrorMessage("Account not found");
                this.Close();
            }
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void labelBalnceAvail_Click(object sender, EventArgs e)
        {

        }

        private void BalanceInquiry_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var homepagecs = new Homepagecs();
            homepagecs.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }
    }
}
