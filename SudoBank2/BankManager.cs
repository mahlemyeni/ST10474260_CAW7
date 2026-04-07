using System;
using System.Collections.Generic;

public class BankManager
{
    private List<BankAccount> _accounts = new List<BankAccount>();

    public void Create(BankAccount account)
    {
        if (account == null)
        {
            throw new Exception("Account cannot be null");
        }

        _accounts.Add(account);
    }

    public BankAccount Read(string accountNumber)
    {
        foreach (var account in _accounts)
        {
            if (account.AccountNumber == accountNumber)
            {
                return account;
            }
        }

        throw new Exception("Account not found");
    }

    public void Update(BankAccount account)
    {
        BankAccount existing = Read(account.AccountNumber);
        existing.AccountHolder = account.AccountHolder;
        existing.Balance = account.Balance;
    }

    public void Delete(string accountNumber)
    {
        BankAccount accountToRemove = Read(accountNumber);
        _accounts.Remove(accountToRemove);
    }

    public void PrintAllAccounts()
    {
        foreach (var account in _accounts)
        {
            account.PrintStatement();
        }
    }
}