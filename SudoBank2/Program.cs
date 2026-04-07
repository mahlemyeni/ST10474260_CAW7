using System;

class Program
{
    static void Main(string[] args)
    {
        BankManager manager = new BankManager();

        // Create accounts
        SavingsAccount savings = new SavingsAccount("001", "Alice", 1000, 0.05m);
        CurrentAccount current = new CurrentAccount("002", "Bob", 2000, 500);

        manager.Create(savings);
        manager.Create(current);

        // Calculate interest
        savings.CalculateInterest();

        // Print all accounts
        Console.WriteLine("=== ALL ACCOUNTS ===");
        manager.PrintAllAccounts();

        // Update account
        savings.AccountHolder = "Alice Smith";
        manager.Update(savings);

        Console.WriteLine("\n=== AFTER UPDATE ===");
        manager.PrintAllAccounts();

        // Delete account
        manager.Delete("002");

        Console.WriteLine("\n=== AFTER DELETE ===");
        manager.PrintAllAccounts();

        Console.ReadLine();
    }
}