
namespace HelloWorld.Console
{
    public class Banking
    {
        public int Deposit(int balance, int amount)
        {
            return balance + amount;

        }

        public int Withdraw(int balance, int amount)
        {

            return balance - amount;

        }
    }
}
