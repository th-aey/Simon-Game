namespace Simon_Game.Models
{
    public class Player
    {
        public int Id { get; set; }

        /// <summary>The display name shown on the leaderboard.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>When this player was first seen.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>All game results recorded for this player.</summary>
        public ICollection<ScoreEntry> Scores { get; set; } = new List<ScoreEntry>();
    }
}
