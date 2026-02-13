
// <-----------------------Mini Banking Project------------------------------> //


using HelloWorld.Console;

Console.WriteLine("Select Account Type:");
Console.WriteLine("1. Savings Account");
Console.WriteLine("2. Current Account");
int accOption = int.Parse(Console.ReadLine()!);

if (accOption == 1)
{
    Console.WriteLine("Enter account name");
    string accName = Console.ReadLine() ?? string.Empty;
    Savings savings = new Savings(accName);

    Console.WriteLine("\n");

    Console.WriteLine($"Account created: {savings.accountName}, Account no: SA1001");
    Console.WriteLine($"Current Balance: {savings.Balance} Tk");

    Console.WriteLine("\n");


    while (true)
    {
        Console.WriteLine("Select Options: ");
        Console.WriteLine("1. Deposit");
        Console.WriteLine("2. Withdraw");
        Console.WriteLine("0. Exit");
        int option = int.Parse(Console.ReadLine()!);

        if (option == 1)
        {
            Console.WriteLine("Enter the amount to deposit:");
            int amount = int.Parse(Console.ReadLine()!);

            if (amount < 0)
            {
                Console.WriteLine("Please enter a valid positive amount\n");
            }
            else
            {
                savings.WantToDeposit(amount);

                Console.WriteLine($"Deposit successfull");
                Console.WriteLine($"Current balance: {savings.Balance}\n");
            }

        }
        else if (option == 2)
        {
            Console.WriteLine("Enter the amount for withdraw:");
            int amount = int.Parse(Console.ReadLine()!);

            if (amount > savings.Balance)
            {
                Console.WriteLine("You don't have sufficient balance for withdraw\n");
            }
            else
            {
                savings.WantToWithdraw(amount);

                Console.WriteLine($"Withdraw successfull");
                Console.WriteLine($"Current balance: {savings.Balance}\n");
            }
        }

        else if (option == 0)
        {
            Console.WriteLine("Thank you for using our banking system");
            break;
        }

    }

}
else
{
    Console.WriteLine("Enter account name");
    string accName = Console.ReadLine() ?? string.Empty;
    Current current = new Current(accName);

    Console.WriteLine("\n");

    Console.WriteLine($"Account created: {current.AccountName}, Account no: SA2002");
    Console.WriteLine($"Current Balance: {current.Balance} Tk");

    Console.WriteLine("\n");



    while (true)
    {
        Console.WriteLine("Select Options: ");
        Console.WriteLine("1. Deposit");
        Console.WriteLine("2. Withdraw");
        Console.WriteLine("0. Exit");
        int option = int.Parse(Console.ReadLine()!);

        if (option == 1)
        {
            Console.WriteLine("Enter the amount to deposit:");
            int amount = int.Parse(Console.ReadLine()!);

            if (amount < 0)
            {
                Console.WriteLine("Please enter a valid positive amount\n");
            }
            else
            {
                current.WantToDeposit(amount);

                Console.WriteLine($"Deposit successfull");
                Console.WriteLine($"Current balance: {current.Balance}\n");
            }

        }
        else if (option == 2)
        {
            Console.WriteLine("Enter the amount for withdraw:");
            int amount = int.Parse(Console.ReadLine()!);

            if (amount > current.Balance)
            {
                Console.WriteLine("You don't have sufficient balance for withdraw\n");
            }
            else
            {
                current.WantToWithdraw(amount);

                Console.WriteLine($"Withdraw successfull");
                Console.WriteLine($"Current balance: {current.Balance}\n");
            }
        }

        else if (option == 0)
        {
            Console.WriteLine("Thank you for using our banking system");
            break;
        }

    }
}

