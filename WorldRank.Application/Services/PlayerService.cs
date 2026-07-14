using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WorldRank.Application.Interfaces;
using WorldRank.Domain.Entities;

namespace WorldRank.Application.Services;

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly ICache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    public PlayerService(IPlayerRepository playerRepository, ICache cache)
    {
        _playerRepository = playerRepository;
        _cache = cache;
    }

    public async Task AddPlayerAsync(Player player, CancellationToken cancellationToken)
    {
        await _playerRepository.AddPlayerAsync(player, cancellationToken);
        await _cache.SetAsync($"player:{player.Id}", player, CacheTtl, cancellationToken);
        await _cache.RemoveAsync("players:all", cancellationToken);
    }

    public async Task<IEnumerable<Player>> GetAllPlayersAsync(CancellationToken cancellationToken)
    {
        const string cacheKey = "players:all";
        var cached = await _cache.GetAsync<IEnumerable<Player>>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var players = await _playerRepository.GetAllPlayersAsync(cancellationToken);
        await _cache.SetAsync(cacheKey, players, CacheTtl, cancellationToken);
        return players;
    }

    public async Task<Player?> FindPlayerAsync(int id, CancellationToken cancellationToken)
    {
        string cacheKey = $"player:{id}";
        var cached = await _cache.GetAsync<Player>(cacheKey, cancellationToken);
        if (cached != null) return cached;

        var player = await _playerRepository.FindPlayerAsync(id, cancellationToken);
        if (player != null)
        {
            await _cache.SetAsync(cacheKey, player, CacheTtl, cancellationToken);
        }
        return player;
    }

    public async Task DeletePlayerAsync(int id, CancellationToken cancellationToken)
    {
        await _playerRepository.DeletePlayerAsync(id, cancellationToken);
        await _cache.RemoveAsync($"player:{id}", cancellationToken);
        await _cache.RemoveAsync("players:all", cancellationToken);
    }
}