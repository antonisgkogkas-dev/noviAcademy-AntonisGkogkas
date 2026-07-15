namespace WorldRank.Application.DTOs;

public class CreatePlayerRequest
{
    public string Name { get; set; } = string.Empty;
    public int Score { get; set; }
}

public class PlayerResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Score { get; set; }
}
