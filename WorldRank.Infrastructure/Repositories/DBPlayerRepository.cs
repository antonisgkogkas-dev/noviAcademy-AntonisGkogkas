using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using WorldRank.Application.Interfaces; 
using WorldRank.Domain.Entities;
using WorldRank.Infrastructure.Persistence.Context;

namespace WorldRank.Infrastructure.Persistence.Repositories;

public class DBPlayerRepository : IPlayerRepository
{
    private readonly WorldRankDbContext _context;

    public DBPlayerRepository(WorldRankDbContext context)
    {
        _context = context;
    }

    public void AddPlayer(Player player)
    {
        _context.Players.Add(player);
        _context.SaveChanges(); 
    }

    public IEnumerable<Player> GetAllPlayers()
    {
        return _context.Players.AsNoTracking().ToList();
    }

    public Player? FindPlayer(int id)
    {
        return _context.Players.FirstOrDefault(p => p.Id == id);
    }

    public void DeletePlayer(int id)
    {
        var player = _context.Players.FirstOrDefault(p => p.Id == id);
        if (player != null)
        {
            _context.Players.Remove(player);
            _context.SaveChanges(); 
        }
    }

    public IEnumerable<IGrouping<int, Player>> GroupPlayersByScore()
    {
        return _context.Players.AsNoTracking().ToList().GroupBy(p => p.Score);
    }
}