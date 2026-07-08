using System;
using System.Collections.Generic;
using System.Text;
using WorldRank.Exceptions;

namespace WorldRank.Wallets;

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
           throw new WalletBlockedException("Operation failed. The wallet is blocked.");
        

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than zero.");

        Balance += amount;


    }
    public void Withdraw(decimal amount)
    {
        if (IsBlocked)
            throw new WalletBlockedException("Operation failed. The wallet is blocked.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");

        if (Balance - amount < 0)
            throw new InsufficientFundsException($"Insufficient funds .Available:{Balance},Requwsted : {amount}.");

        Balance -= amount;
    }
}
