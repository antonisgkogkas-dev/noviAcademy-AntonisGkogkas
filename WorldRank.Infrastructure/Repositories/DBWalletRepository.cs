using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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

    public async Task AddAsync(Wallet wallet, CancellationToken cancellationToken)
    {
        await _context.Wallets.AddAsync(wallet, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Wallet>> GetAllWalletsByPlayerIdAsync(int playerId, CancellationToken cancellationToken)
    {
        return await _context.Wallets
            .AsNoTracking()
            .Where(w => w.PlayerId == playerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Wallet?> GetWalletAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        return await _context.Wallets
            .FirstOrDefaultAsync(w => w.PlayerId == playerId && w.Currency == currency, cancellationToken);
    }

    public async Task UpdateBalanceAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        var wallet = await GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            wallet.SetBalance(amount);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task DepositAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        var wallet = await GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            wallet.Deposit(amount);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task WithdrawAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        var wallet = await GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            wallet.Withdraw(amount);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task BlockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        var wallet = await GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            wallet.Block();
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task UnblockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        var wallet = await GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            wallet.Unblock();
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<Wallet?> GetWalletByIdAsync(int Id, CancellationToken cancellationToken)
    {
        return await _context.Wallets.FirstOrDefaultAsync(w => w.Id == Id, cancellationToken);
    }
}
