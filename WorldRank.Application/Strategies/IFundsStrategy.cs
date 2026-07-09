using WorldRank.Domain.Entities;

namespace WorldRank.Application.Strategies;


public interface IFundsStrategy
{
    public FundsOperation Operation { get; }

    void Execute(Wallet wallet, decimal amount);

}
