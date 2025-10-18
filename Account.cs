namespace Project_Final
{
    public class Account
    {
        private string Username;
        private int AccountNumber;  // Changed from long to int to match usage
        private double Balance;
        private int Pin;
        internal bool IsNullorEmpty;

        public Account(string username, int accountNumber, double balance, int pin, bool IsNullOrEmpty = false)
        {
            Username = username;
            AccountNumber = accountNumber;
            Balance = balance;
            Pin = pin;
            IsNullorEmpty = IsNullOrEmpty;
        }

        public string getUsername()
        {
            return Username;
        }

        public int getAccountNumber()  // Changed return type from long to int
        {
            return AccountNumber;
        }

        public double getBalance()
        {
            return Balance;
        }

        public int getPin()
        {
            return Pin;
        }

        public bool CheckPin(int enteredPin, int enteredAccountNumber)  // Changed parameter type from long to int
        {
            return Pin == enteredPin && AccountNumber == enteredAccountNumber;
        }


        public void ChangePin(int changedPin)
        {
            Pin = changedPin;
        }

        public bool WithdrawAmount(double withdraw)
        {
            if (withdraw <= 0)
            {
                MyUtilities.ShowErrorMessage("Please enter a positive amount");
                return false;
            }
            else if (withdraw > Balance)
            {
                MyUtilities.ShowErrorMessage("Insufficient Balance");
                return false;
            }
            else if (withdraw < 500 || withdraw % 500 != 0)
            {
                MyUtilities.ShowErrorMessage("Amount must be in multiples of 500");
                return false;
            }
            else if (withdraw > 20000)
            {
                MyUtilities.ShowErrorMessage("Daily amount limit exceeded");
                return false;
            }
            else
            {
                Balance -= withdraw;
                MyUtilities.ShowInfoMessage("Withdrawal Successful");
                return true;
            }
        }

    }
}
