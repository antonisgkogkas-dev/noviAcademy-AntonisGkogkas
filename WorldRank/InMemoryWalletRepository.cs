using System;
using System.Collections.Generic;
using System.Linq;

public class InMemoryWalletRepository : IWalletRepository
{
    
    private readonly List<(Wallet Wallet, Guid PlayerId)> _wallets = new List<(Wallet, Guid)>();

    public void Add(Wallet wallet, Guid playerId) 
    {
        var existingWallets = GetByPlayerId(playerId);
        if (existingWallets.Any(w => w.Currency == wallet.Currency))
        {
            Console.WriteLine($"P Player already has a { wallet.Currency} wallet !");
            return;
        }

        _wallets.Add((wallet, playerId));
    }

    public IEnumerable<Wallet> GetByPlayerId(Guid playerId) 
    {
        return _wallets
            .Where(w => w.PlayerId == playerId)
            .Select(w => w.Wallet);
    }
}