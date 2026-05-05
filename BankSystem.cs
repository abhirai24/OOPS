using System;
namespace BankSystem
{
    public string AccountNumber { get; private set; }
    public string AccountHolder { get; private set; }   
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber, string accountHolder, decimal initialBalance = 0)
    {  
        if(string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number cannot be empty.", nameof(accountNumber));
      if(string.IsNullOrWhiteSpace(accountHolder))
            throw new ArgumentException("Account holder cannot be empty.", nameof(accountHolder));
        if(initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.", nameof(initialBalance));
        AccountNumber = accountNumber;
        AccountHolder = accountHolder;
        Balance = initialBalance;
    }

    public virtual void Deposit(decimal amount)
    {
        if(amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.", nameof(amount));
        Balance += amount;
    }

    public virtual void Withdraw(decimal amount)
    {
        if(amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));
        if(amount > Balance)
            throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
    }

    public void displayAccountInfo()
    {
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Account Holder: {AccountHolder}");
        Console.WriteLine($"Balance: {Balance:C}");
    }

    public decimal GetBalance()
    {
        return Balance;
    }
}

// extended class for savings account
public class SavingsAccount : BankAccount
{
    private const decimal minimumBalance = 1000;

    public SavingsAccount(string accountNumber, string accountHolder, decimal initialBalance = 0)
        : base(accountNumber, accountHolder, initialBalance)
    {
        if(initialBalance < minimumBalance)
            throw new ArgumentException($"Initial balance must be at least {minimumBalance:C}.", nameof(initialBalance));
    }

    public override void withdraw(decimal amount)
    {
        if(GetBalance() - amount < minimumBalance)
            throw new InvalidOperationException($"Withdrawal would reduce balance below minimum of {minimumBalance:C}.");
        
        base.Withdraw(amount);
    }
}


class Program
{
    public static void Main(string[] args)
    {
        try
        {
            BankAccount account1 = new BankAccount("123456", "John Doe", 500);
            account1.displayAccountInfo(); 
            account1.Deposit(200);
            account1.displayAccountInfo(); 
            account1.Withdraw(100);
            account1.displayAccountInfo();
        }
        catch(Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}