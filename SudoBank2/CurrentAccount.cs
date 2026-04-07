using System;

public class CurrentAccount : BankAccount
{
    public decimal OverdraftLimit { get; set; }

    public CurrentAccount(string accNo, string accHolder, decimal balance, decimal overdraft)
        : base(accNo, accHolder, balance)
    {
        OverdraftLimit = overdraft;
    }

    public override void PrintStatement()
    {
        base.PrintStatement();
        Console.WriteLine("Account Type: Current");
        Console.WriteLine("Overdraft Limit: " + OverdraftLimit);
        Console.WriteLine("----------------------------");
    }
}