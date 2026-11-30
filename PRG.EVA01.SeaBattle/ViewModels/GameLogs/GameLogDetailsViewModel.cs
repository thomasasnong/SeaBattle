namespace PRG.EVA01.SeaBattle.ViewModels.GameLogs
{
    public class GameLogDetailsViewModel
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public string PlayerName { get; set; } = string.Empty;
        public string LocationLetter { get; set; } = string.Empty;
        public string LocationNumber { get; set; } = string.Empty;
        public string Location { get { return $"{LocationLetter}/{LocationNumber}"; } }
        public string Result { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
    }
}
