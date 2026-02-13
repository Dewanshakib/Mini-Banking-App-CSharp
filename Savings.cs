namespace HelloWorld.Console
{
    public class Savings : Banking
    {
        private int balance;
        public int Balance
        {
            get
            {
                return this.balance;
            }
        }
        public string accountName { get; set; }

        public Savings(string accountName)
        {
            this.accountName = accountName;
            this.balance = 5000;
        }

        public void WantToDeposit(int amount)
        {
            this.balance = this.Deposit(this.balance, amount);

        }

        public void WantToWithdraw(int amount)
        {
            this.balance = this.Withdraw(this.balance, amount);

        }
    }
}
