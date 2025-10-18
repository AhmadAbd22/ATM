namespace Project_Final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            accountNumberText.KeyDown += accountNumberText_KeyDown!;
            accountPinText.KeyDown += accountPinText_KeyDown!;
        }

        private void label1_Click(object? sender, EventArgs e) { }

        private void panel1_Paint(object? sender, PaintEventArgs e) { }

        private void accountNumberText_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                accountPinText.Focus();
            }
        }

        private void accountPinText_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoginButton.PerformClick();
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(accountNumberText.Text) || 
                    string.IsNullOrWhiteSpace(accountPinText.Text))
                {
                    MyUtilities.ShowErrorMessage("Please fill out all fields");
                    return;
                }

                if (!int.TryParse(accountNumberText.Text, out int enteredAccountNo))
                {
                    MyUtilities.ShowErrorMessage("Please enter a valid Account Number");
                    return;
                }

                if (!int.TryParse(accountPinText.Text, out int enteredPin))
                {
                    MyUtilities.ShowErrorMessage("Please enter a valid PIN");
                    return;
                }

                Account? account = VerifyCredentials(enteredAccountNo, enteredPin);

                if (account != null)
                {
                    MyUtilities.account = account;
                    this.Hide();
                    var homePage = new Homepagecs();
                    homePage.Show();
                }
                else
                {
                    MyUtilities.ShowErrorMessage("Incorrect Account Number or PIN");
                }
            }
            catch (Exception ex)
            {
                MyUtilities.ShowErrorMessage($"An error occurred: {ex.Message}");
            }
        }

        private Account? VerifyCredentials(int accountNumber, int pin)
        {
            return MyUtilities.accounts.FirstOrDefault(account => 
                account.getAccountNumber() == accountNumber && account.getPin() == pin);
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object? sender, EventArgs e) { }

        private void accountPinText_TextChanged(object? sender, EventArgs e) { }

        private void pictureBox5_Click(object? sender, EventArgs e) { }

        private void pictureBox4_Click(object? sender, EventArgs e) { }
    }
}
