public class Bank
{
    public decimal Balance { get; private set; }
    public string AccountNumber { get; private set; }
    public string PinCode { get; private set; }
    public string Username { get; private set; }
    private string Password { get; set; }

    // Constructor - Registration
    public Bank(string username, string password, string pinCode, string accountNumber, decimal initialBalance = 0)
    {
        // Check if username and password are the same
        if (username.Equals(password, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidPasswordException();
        }

        Username = username;
        Password = password;
        PinCode = pinCode;
        AccountNumber = accountNumber;
        Balance = initialBalance;
    }

    // Add money
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be a positive number!");
            return;
        }

        Balance += amount;
        Console.WriteLine($"✓ Deposited {amount:C}. New balance: {Balance:C}");
    }

    // Withdraw/Transfer money
    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be a positive number!");
            return;
        }

        // If requested amount exceeds balance
        if (amount > Balance)
        {
            throw new NotEnoughMoneyException(Balance, amount);
        }

        Balance -= amount;
        Console.WriteLine($"✓ Transferred {amount:C}. Remaining balance: {Balance:C}");

        // If balance is depleted
        if (Balance == 0)
        {
            throw new BankruptException();
        }
    }

    // Check balance
    public void CheckBalance()
    {
        Console.WriteLine($"\n--- Account Information ---");
        Console.WriteLine($"Username: {Username}");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Balance: {Balance:C}");
        Console.WriteLine($"---------------------------\n");
    }
}