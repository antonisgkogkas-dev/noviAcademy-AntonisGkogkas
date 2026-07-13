using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WorldRank.Domain.Entities;
using WorldRank.Domain.Enums; 
using WorldRank.Application.Interfaces;
using WorldRank.Infrastructure.Persistence.Context; 

namespace WorldRank.Infrastructure.Persistence.Repositories;

public class DBWalletRepository : IWalletRepository
{
    private readonly WorldRankDbContext _context;

    public DBWalletRepository(WorldRankDbContext context)
    {
        _context = context;
    }

    public void Add(Wallet wallet)
    {
        _context.Wallets.Add(wallet);
        _context.SaveChanges();
    }

    public List<Wallet> GetAllWalletsByPlayerId(int playerId)
    {
        return _context.Wallets
        .AsNoTracking()
        .Where(w => w.PlayerId == playerId)
        .ToList();
    }

    public Wallet GetWallet(int playerId, Currency currency)
    {
        return _context.Wallets
            .FirstOrDefault(w => w.PlayerId == playerId && w.Currency == currency);
    }

    public void UpdateBalance(int playerId, Currency currency, decimal amount)
    {
        var wallet = GetWallet(playerId, currency);
        if (wallet != null)
        {
            wallet.SetBalance(amount);
            _context.SaveChanges();
        }
    }

    public void Deposit(int playerId, Currency currency, decimal amount)
    {
        var wallet = GetWallet(playerId, currency);
        if (wallet != null)
        {
            wallet.Deposit(amount);
            _context.SaveChanges();
        }
    }

    public void Withdraw(int playerId, Currency currency, decimal amount)
    {
        var wallet = GetWallet(playerId, currency);
        if (wallet != null)
        {
            wallet.Withdraw(amount);
            _context.SaveChanges();
        }
    }

    public void Block(int playerId, Currency currency)
    {
        var wallet = GetWallet(playerId, currency);
        if (wallet != null)
        {
            wallet.Block();
            _context.SaveChanges();
        }
    }

    public void Unblock(int playerId, Currency currency)
    {
        var wallet = GetWallet(playerId, currency);
        if (wallet != null)
        {
            wallet.Unblock();
            _context.SaveChanges();
        }
    }
}
