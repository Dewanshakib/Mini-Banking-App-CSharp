
namespace HelloWorld.Console
{
    public class Current : Banking
    {
        private int balance;

        public int Balance
        {
            get
            {
                return this.balance;
            }
        }
        public string AccountName { get; set; }

        public Current(string accountName)
        {
            this.AccountName = accountName;
            this.balance = 0;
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
