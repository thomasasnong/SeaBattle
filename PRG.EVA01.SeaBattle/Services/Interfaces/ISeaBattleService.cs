using PRG.EVA01.SeaBattle.ViewModels.SeaBattle;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface ISeaBattleService
    {
        Task<ThrowBombViewModel?> GetThrowBombViewModelAsync(int gameId, string? userId, bool isAdmin);
        Task<ThrowBombViewModel?> ThrowBombAsync(ThrowBombViewModel throwBombViewModel, string? userId, bool isAdmin);
    }
}
