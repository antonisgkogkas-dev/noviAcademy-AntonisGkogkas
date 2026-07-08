using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using WorldRank.Wallets;

public class InMemoryWalletRepository : IWalletRepository
{
    private readonly List<(Wallet Wallet, Guid PlayerId)> _wallets = new List<(Wallet, Guid)>();
    private readonly ILogger<InMemoryWalletRepository> _logger;


    public InMemoryWalletRepository(ILogger<InMemoryWalletRepository> logger)
    {
        _logger = logger;
    }

    public void Add(Wallet wallet, Guid playerId)
    {
   
        _logger.LogInformation("Attempting to add wallet [{Currency}] for Player {PlayerId}", wallet.Currency, playerId);

        try
        {
            var existingWallets = GetByPlayerId(playerId);
            if (existingWallets.Any(w => w.Currency == wallet.Currency))
            {
                _logger.LogWarning("Validation failed: Player {PlayerId} already has a {Currency} wallet.", playerId, wallet.Currency);
                return;
            }

            _wallets.Add((wallet, playerId));
            _logger.LogInformation("Wallet [{Currency}] successfully linked to Player {PlayerId}", wallet.Currency, playerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding wallet for Player {PlayerId}", playerId);
            throw;
        }
    }

    public IEnumerable<Wallet> GetByPlayerId(Guid playerId)
    {
        return _wallets
            .Where(w => w.PlayerId == playerId)
            .Select(w => w.Wallet);
    }
}
