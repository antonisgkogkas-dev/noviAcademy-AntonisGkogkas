using System;
using System.Collections.Generic;
using System.Linq;
using WorldRank;


public class InMemoryPlayerRepository : IPlayerRepository
{
    private readonly List<Player> _players = new List<Player>();

    public void AddPlayer(Player p)
    {
        if (p == null) return;
        _players.Add(p);
    }
    public Player FindPlayer(Guid playerId)
    {
        return _players.FirstOrDefault(p => p.Id == playerId)!;
    }
    public void deletePlayer(Guid playerId)
    {
        var player = FindPlayer(playerId);
        if (player != null)
        {
            _players.Remove(player);
        }
    }
    public IEnumerable<IGrouping<int, Player>> GrouplayersByScore()
    {
        return _players.GroupBy(p => p.Score);
    }
}
