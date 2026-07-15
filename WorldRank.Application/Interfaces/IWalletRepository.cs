using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Domain.Entities;
using WorldRank.Domain.Enums;

namespace WorldRank.Application.Interfaces;

public interface IWalletRepository
{
    Task AddAsync(Wallet wallet, CancellationToken cancellationToken);
    Task<List<Wallet>> GetAllWalletsByPlayerIdAsync(int playerId, CancellationToken cancellationToken);
    Task<Wallet?> GetWalletAsync(int playerId, Currency currency, CancellationToken cancellationToken);
    Task<Wallet?> GetWalletByIdAsync(int id, CancellationToken cancellationToken);
    Task UpdateBalanceAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken);
    Task DepositAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken);
    Task WithdrawAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken);
    Task BlockAsync(int playerId, Currency currency, CancellationToken cancellationToken);
    Task UnblockAsync(int playerId, Currency currency, CancellationToken cancellationToken);
}
