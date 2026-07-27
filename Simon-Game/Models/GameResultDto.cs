using System.ComponentModel.DataAnnotations;

namespace Simon_Game.Models
{
    public class GameResultDto
    {
        [Required]
        [StringLength(20, MinimumLength = 1)]
        public string PlayerName { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int LevelReached { get; set; }
    }
}
