using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Repositories.Interfaces;

namespace PRG.EVA01.SeaBattle.Repositories
{
    public class SeaBattleRepository : ISeaBattleRepository
    {
        private readonly SeaBattleDbContext _context;
        public SeaBattleRepository(SeaBattleDbContext context)
        {
            _context = context;
        }

        public async Task<Game?> GetGameWithBoatsAsync(int gameId, string? userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return await _context.Games
                    .Include(g => g.Boats)
                    .FirstOrDefaultAsync(g => g.Id == gameId);
            }

            return await _context.Games
                .Include(g => g.Boats)
                .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        }

        public async Task<Game?> GetGameWithBoatsAndLocationsAsync(int gameId, string? userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return await _context.Games
                    .Include(g => g.Boats)
                    .ThenInclude(b => b.Location)
                    .FirstOrDefaultAsync(g => g.Id == gameId);
            }

            return await _context.Games
                .Include(g => g.Boats)
                .ThenInclude(b => b.Location)
                .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        }

        public void AddGameLog(GameLog gameLog)
        {
            _context.GameLogs.Add(gameLog);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
