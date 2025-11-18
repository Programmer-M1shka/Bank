class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            Console.WriteLine("=== Banking System ===\n");

            // Example 1: Successful registration
            Console.WriteLine("1. Successful registration:");
            var bank1 = new Bank("George", "secure123", "1234", "GE29TB1234567890123456", 1000);
            bank1.CheckBalance();

            // Example 2: Deposit money
            Console.WriteLine("2. Deposit money:");
            bank1.Deposit(500);
            bank1.CheckBalance();

            // Example 3: Successful withdrawal
            Console.WriteLine("3. Successful withdrawal:");
            bank1.Withdraw(300);
            bank1.CheckBalance();

        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}\n");
        }

        // Example 4: InvalidPasswordException
        try
        {
            Console.WriteLine("4. Attempt to register with same username and password:");
            var bank2 = new Bank("nino", "nino", "5678", "GE29TB9876543210987654", 500);
        }
        catch (InvalidPasswordException ex)
        {
            Console.WriteLine($"❌ {ex.Message}\n");
        }

        // Example 5: NotEnoughMoneyException
        try
        {
            Console.WriteLine("5. Attempt to withdraw more than balance:");
            var bank3 = new Bank("Nina", "pass456", "9999", "GE29TB1111222233334444", 100);
            bank3.Withdraw(200);
        }
        catch (NotEnoughMoneyException ex)
        {
            Console.WriteLine($"❌ {ex.Message}\n");
        }

        // Example 6: BankruptException
        try
        {
            Console.WriteLine("6. Complete depletion of funds:");
            var bank4 = new Bank("David", "mypass789", "7777", "GE29TB5555666677778888", 250);
            bank4.CheckBalance();
            bank4.Withdraw(250); // Balance becomes 0
        }
        catch (BankruptException ex)
        {
            Console.WriteLine($"❌ {ex.Message}\n");
        }

        Console.WriteLine("\n=== Program Finished ===");
        Console.ReadKey();
    }
}