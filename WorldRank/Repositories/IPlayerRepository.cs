using System.Collections.Generic;
using System;
using System.Linq;
using WorldRank;


public interface IPlayerRepository
{
    void AddPlayer(Player p);
    Player FindPlayer(Guid playerId);
    void deletePlayer(Guid   playerId);
    IEnumerable<IGrouping<int, Player>> GrouplayersByScore();
}