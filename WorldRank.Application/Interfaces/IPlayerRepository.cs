using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Domain.Entities;

namespace WorldRank.Application.Interfaces;

public interface IPlayerRepository
{
    Task AddPlayerAsync(Player player, CancellationToken cancellationToken);
    Task<IEnumerable<Player>> GetAllPlayersAsync(CancellationToken cancellationToken);
    Task<Player?> FindPlayerAsync(int id, CancellationToken cancellationToken);
    Task DeletePlayerAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<IGrouping<int, Player>>> GroupPlayersByScoreAsync(CancellationToken cancellationToken);
}
