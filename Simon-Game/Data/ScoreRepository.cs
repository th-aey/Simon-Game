using Microsoft.EntityFrameworkCore;
using Simon_Game.Models;

namespace Simon_Game.Data
{
    public class ScoreRepository : IScoreRepository
    {
        private readonly GameDbContext _db;

        public ScoreRepository(GameDbContext db) => _db = db;

        public async Task<ScoreEntry> SubmitResultAsync(string playerName, int levelReached)
        {
            var name = playerName.Trim();

            // Find-or-create the player by display name. When real auth is added,
            // this lookup moves to the authenticated user id instead of a name.
            var player = await _db.Players.FirstOrDefaultAsync(p => p.Name == name);
            if (player is null)
            {
                player = new Player { Name = name };
                _db.Players.Add(player);
                await _db.SaveChangesAsync();
            }

            var entry = new ScoreEntry
            {
                PlayerId = player.Id,
                PlayerName = name,
                LevelReached = levelReached,
                AchievedAt = DateTime.UtcNow
            };
            _db.Scores.Add(entry);
            await _db.SaveChangesAsync();
            return entry;
        }

        public async Task<IReadOnlyList<ScoreEntry>> GetTopScoresAsync(int count = 20)
        {
            return await _db.Scores
                .OrderByDescending(s => s.LevelReached)
                .ThenByDescending(s => s.AchievedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
