using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.Models
{
    public enum GameStatus
    {
        Playing,
        Won,
        Lost
    }
    public class Game
    {
        public int Id { get; set; }
        [Required]
        public string PlayerName { get; set; } = string.Empty;
        public DateTime StartedPlayingOn { get; set; } = DateTime.Now;
        public int NumberOfShotsFired { get; set; }
        public int NumberOfShotsHit { get; set; }
        public GameStatus Status { get; set; } = GameStatus.Playing;
        public ICollection<Boat> Boats { get; set; } = new List<Boat>();
        public string UserId { get; set; } = string.Empty;
        public virtual IdentityUser? User { get; set; }
    }
}
