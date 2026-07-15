using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.DTOs;
using WorldRank.Application.Interfaces;
using WorldRank.Domain.Entities;
using WorldRank.Domain.Enums;

namespace WorldRank.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ICache _cache;

    public WalletService(IWalletRepository walletRepository, ICache cache)
    {
        _walletRepository = walletRepository;
        _cache = cache;
    }

    public async Task<WalletResponse> AddAsync(CreateWalletRequest request, CancellationToken cancellationToken)
    {

        var wallet = new Wallet(
        request.PlayerId,
        request.Currency,
        request.Balance,
        request.IsBlocked
        );

        await _walletRepository.AddAsync(wallet, cancellationToken);
        await _cache.RemoveAsync($"Wallets_Player_{request.PlayerId}", cancellationToken);

        return MapToResponse(wallet);
    }

    public async Task<List<WalletResponse>> GetAllWalletsByPlayerIdAsync(int playerId, CancellationToken cancellationToken)
    {
        var cacheKey = $"Wallets_Player_{playerId}";

        var cached = await _cache.GetAsync<List<Wallet>>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return cached.Select(MapToResponse).ToList();
        }

        var wallets = await _walletRepository.GetAllWalletsByPlayerIdAsync(playerId, cancellationToken);
        await _cache.SetAsync(cacheKey, wallets, TimeSpan.FromMinutes(5), cancellationToken);

        return wallets.Select(MapToResponse).ToList();
    }

    public async Task<WalletResponse?> GetWalletAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        var cacheKey = $"Wallet_{playerId}_{currency}";

        var cached = await _cache.GetAsync<Wallet>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return MapToResponse(cached);
        }

        var wallet = await _walletRepository.GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet == null) return null;

        await _cache.SetAsync(cacheKey, wallet, TimeSpan.FromMinutes(5), cancellationToken);

        return MapToResponse(wallet);
    }

    public async Task<WalletResponse?> GetWalletByIdAsync(int id, CancellationToken cancellationToken)
    {
        var cacheKey = $"Wallet_Id_{id}";

        var cached = await _cache.GetAsync<Wallet>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return MapToResponse(cached);
        }

        var wallet = await _walletRepository.GetWalletByIdAsync(id, cancellationToken);
        if (wallet == null) return null;

        await _cache.SetAsync(cacheKey, wallet, TimeSpan.FromMinutes(5), cancellationToken);

        return MapToResponse(wallet);
    }

    public async Task DepositAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        await _walletRepository.DepositAsync(playerId, currency, amount, cancellationToken);
        await InvalidateCacheAsync(playerId, currency, cancellationToken);
    }

    public async Task WithdrawAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        await _walletRepository.WithdrawAsync(playerId, currency, amount, cancellationToken);
        await InvalidateCacheAsync(playerId, currency, cancellationToken);
    }

    public async Task BlockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        await _walletRepository.BlockAsync(playerId, currency, cancellationToken);
        await InvalidateCacheAsync(playerId, currency, cancellationToken);
    }

    public async Task UnblockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        await _walletRepository.UnblockAsync(playerId, currency, cancellationToken);
        await InvalidateCacheAsync(playerId, currency, cancellationToken);
    }

    private async Task InvalidateCacheAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        await _cache.RemoveAsync($"Wallets_Player_{playerId}", cancellationToken);
        await _cache.RemoveAsync($"Wallet_{playerId}_{currency}", cancellationToken);
    }

    private static WalletResponse MapToResponse(Wallet wallet)
    {
        return new WalletResponse
        {
            Id = wallet.Id,
            PlayerId = wallet.PlayerId,
            Currency = wallet.Currency,
            Balance = wallet.Balance,
            IsBlocked = wallet.IsBlocked
        };
    }
}