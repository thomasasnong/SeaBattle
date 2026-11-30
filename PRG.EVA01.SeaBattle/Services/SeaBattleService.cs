using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Repositories.Interfaces;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.SeaBattle;

namespace PRG.EVA01.SeaBattle.Services
{
    public class SeaBattleService : ISeaBattleService
    {
        private readonly ISeaBattleRepository _seaBattleRepository;

        public SeaBattleService(ISeaBattleRepository seaBattleRepository)
        {
            _seaBattleRepository = seaBattleRepository;
        }

        public async Task<ThrowBombViewModel?> GetThrowBombViewModelAsync(int gameId, string? userId, bool isAdmin)
        {
            var game = await _seaBattleRepository.GetGameWithBoatsAsync(gameId, userId, isAdmin);

            if (game == null)
            {
                return null;
            }

            ThrowBombViewModel viewModel = new ThrowBombViewModel
            {
                GameId = game.Id,
                PlayerName = game.PlayerName,
                StartedPlayingOn = game.StartedPlayingOn,
                NumberOfShotsFired = game.NumberOfShotsFired,
                NumberOfShotsHit = game.NumberOfShotsHit,
                NumberOfBoatsSunk = game.Boats.Count(b => b.Status == BoatStatus.Sunk),
                GameStatus = game.Status,
                ShowFinishedMessage = game.Status != GameStatus.Playing
            };

            return viewModel;
        }

        public async Task<ThrowBombViewModel?> ThrowBombAsync(ThrowBombViewModel throwBombViewModel, string? userId, bool isAdmin)
        {
            int gameId = throwBombViewModel.GameId;
            string letter = "";
            string number = "";

            if (throwBombViewModel.Letter != null)
            {
                letter = throwBombViewModel.Letter.Trim().ToUpper();
            }

            if (throwBombViewModel.Number != null)
            {
                number = throwBombViewModel.Number.Trim();
            }

            bool validLetter = letter == "A" || letter == "B" || letter == "C" || letter == "D" || letter == "E" || letter == "F";
            bool validNumber = number == "1" || number == "2" || number == "3" || number == "4" || number == "5" || number == "6";

            var game = await _seaBattleRepository.GetGameWithBoatsAndLocationsAsync(gameId, userId, isAdmin);

            if (game == null)
            {
                return null;
            }

            ThrowBombViewModel viewModel = new ThrowBombViewModel
            {
                GameId = game.Id,
                PlayerName = game.PlayerName,
                StartedPlayingOn = game.StartedPlayingOn,
                Letter = letter,
                Number = number,
                NumberOfShotsFired = game.NumberOfShotsFired,
                NumberOfShotsHit = game.NumberOfShotsHit,
                NumberOfBoatsSunk = game.Boats.Count(b => b.Status == BoatStatus.Sunk),
                GameStatus = game.Status
            };

            if (game.Status != GameStatus.Playing)
            {
                viewModel.ShowFinishedMessage = true;
                return viewModel;
            }

            if (!validLetter || !validNumber)
            {
                viewModel.Result = "Ongeldige poging";
            }
            else
            {
                Boat? boat = game.Boats.FirstOrDefault(b =>
                b.Location != null &&
                b.Location.Letter == letter &&
                b.Location.Number == number);

                if (boat == null)
                {
                    game.NumberOfShotsFired++;
                    viewModel.Result = "MISS!!!";
                }
                else if (boat.Status == BoatStatus.Active)
                {
                    boat.Status = BoatStatus.Sunk;
                    game.NumberOfShotsFired++;
                    game.NumberOfShotsHit++;
                    viewModel.Result = "HIT!!!";
                }
                else
                {
                    viewModel.Result = "Boot reeds gezonken";
                }

                if (game.NumberOfShotsHit == 3)
                {
                    game.Status = GameStatus.Won;
                    viewModel.ShowGameResult = true;
                }
                else if (game.NumberOfShotsFired >= 10)
                {
                    game.Status = GameStatus.Lost;
                    viewModel.ShowGameResult = true;
                }
            }

            viewModel.NumberOfBoatsSunk = game.Boats.Count(b => b.Status == BoatStatus.Sunk);
            viewModel.NumberOfShotsFired = game.NumberOfShotsFired;
            viewModel.NumberOfShotsHit = game.NumberOfShotsHit;
            viewModel.GameStatus = game.Status;

            GameLog gameLog = new GameLog
            {
                GameId = game.Id,
                PlayerName = game.PlayerName,
                LocationLetter = letter,
                LocationNumber = number,
                Result = viewModel.Result,
                CreatedOn = DateTime.Now
            };

            _seaBattleRepository.AddGameLog(gameLog);
            await _seaBattleRepository.SaveChangesAsync();

            return viewModel;
        }
    }
}
