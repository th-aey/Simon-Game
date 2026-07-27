namespace Simon_Game.Models
{
    public class ScoreEntry
    {
        public int Id { get; set; }

        /// <summary>FK to the owning <see cref="Player"/>.</summary>
        public int PlayerId { get; set; }
        public Player? Player { get; set; }

        /// <summary>Denormalised player display name at time of play.</summary>
        public string PlayerName { get; set; } = string.Empty;

        /// <summary>Highest level the player completed in this game.</summary>
        public int LevelReached { get; set; }

        /// <summary>When the result was recorded (UTC).</summary>
        public DateTime AchievedAt { get; set; } = DateTime.UtcNow;
    }
}
