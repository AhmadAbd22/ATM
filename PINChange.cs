namespace Project_Final
{
    public partial class PINChange : Form
    {
        public PINChange()
        {
            InitializeComponent();
            textCurrentPin.KeyDown += textCurrentPin_KeyDown!;
            textNewPIn.KeyDown += textNewPIn_KeyDown!;
            textConfirmPin.KeyDown += textConfirmPin_KeyDown!;
        }

        private void textCurrentPin_TextChanged(object? sender, EventArgs e)
        {
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textCurrentPin_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textNewPIn.Focus();
            }
        }

        private void textNewPIn_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textConfirmPin.Focus();
            }
        }

        private void textConfirmPin_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                buttonChangePIN.PerformClick();
            }
        }

        private void buttonChangePIN_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textCurrentPin.Text) ||
                    string.IsNullOrWhiteSpace(textNewPIn.Text) ||
                    string.IsNullOrWhiteSpace(textConfirmPin.Text))
                {
                    MyUtilities.ShowErrorMessage("Please fill out all fields");
                    return;
                }

                if (!int.TryParse(textCurrentPin.Text, out int currentPin) ||
                    !int.TryParse(textNewPIn.Text, out int newPin) ||
                    !int.TryParse(textConfirmPin.Text, out int confirmPin))
                {
                    MyUtilities.ShowErrorMessage("Please enter valid numeric values for PINs");
                    return;
                }

                if (currentPin != MyUtilities.account?.getPin())
                {
                    MyUtilities.ShowErrorMessage("Incorrect current PIN");
                    return;
                }

                if (newPin != confirmPin)
                {
                    MyUtilities.ShowErrorMessage("New PINs don't match. Please enter the same PIN in both fields.");
                    return;
                }

                if (newPin < 1000 || newPin > 9999)
                {
                    MyUtilities.ShowErrorMessage("PIN must be a 4-digit number");
                    return;
                }

                var account = MyUtilities.accounts.FirstOrDefault(a => a.getPin() == currentPin);
                if (account != null)
                {
                    account.ChangePin(confirmPin);
                    MyUtilities.ShowInfoMessage("PIN changed successfully");
                    this.Hide();
                    Form1 login = new Form1();
                    login.Show();
                }
            }
            catch (Exception ex)
            {
                MyUtilities.ShowErrorMessage($"An error occurred: {ex.Message}");
            }
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            this.Hide();
            Homepagecs homepagecs = new Homepagecs();
            homepagecs.Show();
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
