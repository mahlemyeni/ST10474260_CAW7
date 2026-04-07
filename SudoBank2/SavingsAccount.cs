using System;

public class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; set; }

    public SavingsAccount(string accNo, string accHolder, decimal balance, decimal rate)
        : base(accNo, accHolder, balance)
    {
        InterestRate = rate;
    }

    public override void CalculateInterest()
    {
        Balance += Balance * InterestRate;
    }

    public override void PrintStatement()
    {
        base.PrintStatement();
        Console.WriteLine("Account Type: Savings");
        Console.WriteLine("Interest Rate: " + InterestRate);
        Console.WriteLine("----------------------------");
    }
}