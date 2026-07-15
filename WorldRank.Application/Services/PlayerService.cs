using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.DTOs;
using WorldRank.Application.Interfaces;
using WorldRank.Domain.Entities;

namespace WorldRank.Application.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly ICache _cache;

    public PlayerService(IPlayerRepository playerRepository, ICache cache)
    {
        _playerRepository = playerRepository;
        _cache = cache;
    }

    public async Task<PlayerResponse> AddPlayerAsync(CreatePlayerRequest request, CancellationToken cancellationToken)
    {
        var player = new Player(0, request.Name);

        await _playerRepository.AddPlayerAsync(player, cancellationToken);
        await _cache.RemoveAsync("AllPlayersKey", cancellationToken);

        return new PlayerResponse
        {
            Id = player.Id,
            Name = player.Name,
            Score = player.Score
        };
    }

    public async Task<IEnumerable<PlayerResponse>> GetAllPlayersAsync(CancellationToken cancellationToken)
    {
        var cached = await _cache.GetAsync<IEnumerable<Player>>("AllPlayersKey", cancellationToken);
        if (cached != null)
        {
            return cached.Select(p => new PlayerResponse { Id = p.Id, Name = p.Name, Score = p.Score });
        }

        var players = await _playerRepository.GetAllPlayersAsync(cancellationToken);
        await _cache.SetAsync("AllPlayersKey", players, TimeSpan.FromMinutes(5), cancellationToken);

        return players.Select(p => new PlayerResponse { Id = p.Id, Name = p.Name, Score = p.Score });
    }

    public async Task<PlayerResponse?> FindPlayerAsync(int id, CancellationToken cancellationToken)
    {
        var cacheKey = $"Player_{id}";
        var cached = await _cache.GetAsync<Player>(cacheKey, cancellationToken);
        if (cached != null)
        {
            return new PlayerResponse { Id = cached.Id, Name = cached.Name, Score = cached.Score };
        }

        var player = await _playerRepository.FindPlayerAsync(id, cancellationToken);
        if (player == null) return null;

        await _cache.SetAsync(cacheKey, player, TimeSpan.FromMinutes(5), cancellationToken);

        return new PlayerResponse { Id = player.Id, Name = player.Name, Score = player.Score };
    }

    public async Task DeletePlayerAsync(int id, CancellationToken cancellationToken)
    {
        await _playerRepository.DeletePlayerAsync(id, cancellationToken);
        await _cache.RemoveAsync("AllPlayersKey", cancellationToken);
        await _cache.RemoveAsync($"Player_{id}", cancellationToken);
    }
}
