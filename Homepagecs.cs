namespace Project_Final
{
    public partial class Homepagecs : Form
    {

        public Homepagecs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonWithdraw_Click(object sender, EventArgs e)
        {
            this.Hide();
            Withdraw WithdrawShow = new Withdraw();
            WithdrawShow.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            BalanceInquiry ba = new BalanceInquiry();
            ba.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            FastCash fastCash = new FastCash();
            fastCash.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            PINChange pinChange = new PINChange();
            pinChange.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
