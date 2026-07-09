using WorldRank.Domain.Entities;

namespace WorldRank.Application.Strategies;

public class ISubtractFundsStrategy : IFundsStrategy
{
    public FundsOperation Operation => FundsOperation.Subtract;
    public void Execute(Wallet wallet, decimal amount) => wallet.SubtractFunds(amount);
}
