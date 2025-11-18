using System;

// Custom Exception კლასები
public class NotEnoughMoneyException : Exception
{
    public NotEnoughMoneyException(decimal balance, decimal requestedAmount)
        : base($"Insufficient funds! Balance: {balance:C}, Requested: {requestedAmount:C}")
    {
    }
}

public class BankruptException : Exception
{
    public BankruptException()
        : base("Balance depleted! You are now bankrupt!")
    {
    }
}

public class InvalidPasswordException : Exception
{
    public InvalidPasswordException()
        : base("Invalid password! Username and password cannot be the same!")
    {
    }
}