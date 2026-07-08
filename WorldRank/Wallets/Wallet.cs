using System;
using System.Collections.Generic;
using System.Text;

public class Wallet
{
    public decimal Balance { get; private set; }
    public Currency Currency { get; set; }
    public bool IsBlocked { get; set; }

    public Wallet(Currency currency, decimal initialBalance = 0)
    {
        if (initialBalance < 0)
        {
            throw new ArgumentException("Starting balance cannot be negative.");
        }
        Currency = currency;
        Balance = initialBalance;
        IsBlocked = false;
    }
    public void Deposit(decimal amount)
    {
        if (IsBlocked)
        { 
            Console.WriteLine("Wallet is blocked.");
            return;
        }

        if (amount > 0)
        {
            Balance += amount;
        }
    
    }
    public bool Withdraw(decimal amount)
    {
        if (IsBlocked)
        {
            Console.WriteLine("Wallet is blocked.");
            return false;
        }

        if (amount <= 0)
        {
            return false;
        }

        if (Balance - amount < 0)
        {
            Console.WriteLine("Insufficient balance! The action was cancelled.");
            return false;
        }

        Balance -= amount;
        return true;
    }
}
