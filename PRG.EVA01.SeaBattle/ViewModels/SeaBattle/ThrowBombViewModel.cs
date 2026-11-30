using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.SeaBattle
{
    public class ThrowBombViewModel
    {
        public int GameId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public DateTime StartedPlayingOn { get; set; }

        public string Letter { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public string Location => $"{Letter}/{Number}";

        public string Result { get; set; } = string.Empty;
        public int NumberOfBoatsSunk { get; set; }
        public int NumberOfShotsFired { get; set; }
        public int NumberOfShotsHit { get; set; }

        public GameStatus GameStatus { get; set; } = GameStatus.Playing;
        public bool ShowForm => GameStatus == GameStatus.Playing;

        public bool ShowGameResult { get; set; }

        public bool ShowFinishedMessage { get; set; }
    }
}
