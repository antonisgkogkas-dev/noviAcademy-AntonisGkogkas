using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorldRank.Domain.Entities;
using WorldRank.Application.Interfaces;
using WorldRank.Infrastructure.Persistence.Context;

namespace WorldRank.Infrastructure.Persistence.Repositories;

public class DBPlayerRepository : IPlayerRepository
{
    private readonly WorldRankDbContext _context;

    public DBPlayerRepository(WorldRankDbContext context)
    {
        _context = context;
    }

    public async Task AddPlayerAsync(Player player, CancellationToken cancellationToken)
    {
        await _context.Players.AddAsync(player, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Player>> GetAllPlayersAsync(CancellationToken cancellationToken)
    {
        return await _context.Players.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Player?> FindPlayerAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Players.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task DeletePlayerAsync(int id, CancellationToken cancellationToken)
    {
        var player = await _context.Players.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (player != null)
        {
            _context.Players.Remove(player);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IEnumerable<IGrouping<int, Player>>> GroupPlayersByScoreAsync(CancellationToken cancellationToken)
    {
        var players = await _context.Players.AsNoTracking().ToListAsync(cancellationToken);
        return players.GroupBy(p => p.Score);
    }
}