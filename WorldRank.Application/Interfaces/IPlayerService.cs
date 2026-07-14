using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.DTOs;

namespace WorldRank.Application.Interfaces;

public interface IPlayerService
{
    Task<PlayerResponse> AddPlayerAsync(CreatePlayerRequest request, CancellationToken cancellationToken);
    Task<IEnumerable<PlayerResponse>> GetAllPlayersAsync(CancellationToken cancellationToken);
    Task<PlayerResponse?> FindPlayerAsync(int id, CancellationToken cancellationToken);
    Task DeletePlayerAsync(int id, CancellationToken cancellationToken);
}