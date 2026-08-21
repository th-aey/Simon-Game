using Simon_Game.Models;

namespace Simon_Game.Data
{
    public interface IScoreRepository
    {
        /// <summary>Persist a finished game result, creating the player if new.</summary>
        Task<ScoreEntry> SubmitResultAsync(string playerName, int levelReached);

        /// <summary>Top scores for the leaderboard, highest level first, most recent as tiebreaker.</summary>
        Task<IReadOnlyList<ScoreEntry>> GetTopScoresAsync(int count = 20);
    }
}
