using WorldRank.Domain.Enums;

namespace WorldRank.Application.DTOs;

public class CreateWalletRequest
{
    public int PlayerId { get; set; }
    public Currency Currency { get; set; }
    public decimal Balance { get; set; }
    public bool IsBlocked { get; set; }
}

public class WalletResponse
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Currency Currency { get; set; }
    public decimal Balance { get; set; }
    public bool IsBlocked { get; set; }
}