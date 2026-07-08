using System;
using System.Collections.Generic;
using System.Text;
using WorldRank.Wallets;

public interface IWalletRepository
{
    void Add(Wallet wallet, Guid playerId);
    IEnumerable<Wallet> GetByPlayerId(Guid playerId);
}