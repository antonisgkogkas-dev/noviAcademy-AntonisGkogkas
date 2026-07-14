using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.Interfaces;
using WorldRank.Domain.Entities;
using WorldRank.Domain.Enums;

namespace WorldRank.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _walletRepository;
    private readonly ICache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    public WalletService(IWalletRepository walletRepository, ICache cache)
    {
        _walletRepository = walletRepository;
        _cache = cache;
    }

    public async Task AddAsync(Wallet wallet, CancellationToken cancellationToken)
    {
        await _walletRepository.AddAsync(wallet, cancellationToken);
        await _cache.SetAsync($"wallet:{wallet.Id}", wallet, CacheTtl, cancellationToken);
        await _cache.RemoveAsync($"wallets:player:{wallet.PlayerId}", cancellationToken);
    }

    public async Task<Wallet?> GetWalletByIdAsync(int id, CancellationToken cancellationToken)
    {
        string cacheKey = $"wallet:{id}";
        var cached = await _cache.GetAsync<Wallet>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var wallet = await _walletRepository.GetWalletByIdAsync(id, cancellationToken);
        if (wallet != null)
        {
            await _cache.SetAsync(cacheKey, wallet, CacheTtl, cancellationToken);
        }
        return wallet;
    }

    public async Task<List<Wallet>> GetAllWalletsByPlayerIdAsync(int playerId, CancellationToken cancellationToken)
    {
        string cacheKey = $"wallets:player:{playerId}";
        var cached = await _cache.GetAsync<List<Wallet>>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var wallets = await _walletRepository.GetAllWalletsByPlayerIdAsync(playerId, cancellationToken);
        await _cache.SetAsync(cacheKey, wallets, CacheTtl, cancellationToken);
        return wallets;
    }

    public async Task<Wallet?> GetWalletAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        string cacheKey = $"wallet:{playerId}:{currency}";
        var cached = await _cache.GetAsync<Wallet>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var wallet = await _walletRepository.GetWalletAsync(playerId, currency, cancellationToken);
        if (wallet != null)
        {
            await _cache.SetAsync(cacheKey, wallet, CacheTtl, cancellationToken);
        }
        return wallet;
    }

    public async Task DepositAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        await _walletRepository.DepositAsync(playerId, currency, amount, cancellationToken);
        await InvalidateAndWriteThrough(playerId, currency, cancellationToken);
    }

    public async Task WithdrawAsync(int playerId, Currency currency, decimal amount, CancellationToken cancellationToken)
    {
        await _walletRepository.WithdrawAsync(playerId, currency, amount, cancellationToken);
        await InvalidateAndWriteThrough(playerId, currency, cancellationToken);
    }

    public async Task BlockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        await _walletRepository.BlockAsync(playerId, currency, cancellationToken);
        await InvalidateAndWriteThrough(playerId, currency, cancellationToken);
    }

    public async Task UnblockAsync(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        await _walletRepository.UnblockAsync(playerId, currency, cancellationToken);
        await InvalidateAndWriteThrough(playerId, currency, cancellationToken);
    }

    private async Task InvalidateAndWriteThrough(int playerId, Currency currency, CancellationToken cancellationToken)
    {
        var updatedWallet = await _walletRepository.GetWalletAsync(playerId, currency, cancellationToken);
        if (updatedWallet != null)
        {
            await _cache.SetAsync($"wallet:{updatedWallet.Id}", updatedWallet, CacheTtl, cancellationToken);
            await _cache.SetAsync($"wallet:{playerId}:{currency}", updatedWallet, CacheTtl, cancellationToken);
        }
        await _cache.RemoveAsync($"wallets:player:{playerId}", cancellationToken);
    }
}
