using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.Repositories.Interfaces
{
    public interface ISeaBattleRepository
    {
        Task<Game?> GetGameWithBoatsAsync(int gameId, string? userId, bool isAdmin);
        Task<Game?> GetGameWithBoatsAndLocationsAsync(int gameId, string? userId, bool isAdmin);
        void AddGameLog(GameLog gameLog);
        Task SaveChangesAsync();
    }
}
