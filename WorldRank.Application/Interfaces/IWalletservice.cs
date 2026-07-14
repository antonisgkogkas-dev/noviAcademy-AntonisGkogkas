using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.DTOs;
using WorldRank.Domain.Enums;

namespace WorldRank.Application.Interfaces;

public interface IWalletService
{
    Task<WalletResponse> AddAsync(CreateWalletRequest request, CancellationToken cancellationToken);
    Task<List<WalletResponse>> GetAllWalletsByPlayerIdAsync(int playerId, CancellationToken cancellationToken);
    Task<WalletResponse?> GetWalletAsync(int playerId, Currency currency, CancellationToken cancellationToken);
    Task<WalletResponse?> GetWalletByIdAsync(int id, CancellationToken cancellationToken);
    Task DepositAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken);
    Task WithdrawAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken);
    Task BlockAsync(int playerId, Currency currency, CancellationToken cancellationToken);
    Task UnblockAsync(int playerId, Currency currency, CancellationToken cancellationToken);
}
