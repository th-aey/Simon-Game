using Microsoft.EntityFrameworkCore;
using Simon_Game.Models;

namespace Simon_Game.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

        public DbSet<Player> Players => Set<Player>();
        public DbSet<ScoreEntry> Scores => Set<ScoreEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Player>(e =>
            {
                e.Property(p => p.Name).IsRequired().HasMaxLength(20);
                e.HasIndex(p => p.Name).IsUnique();
            });

            modelBuilder.Entity<ScoreEntry>(e =>
            {
                e.Property(s => s.PlayerName).IsRequired().HasMaxLength(20);
                e.HasOne(s => s.Player)
                 .WithMany(p => p.Scores)
                 .HasForeignKey(s => s.PlayerId)
                 .OnDelete(DeleteBehavior.Cascade);
                // Leaderboard reads order by level then recency.
                e.HasIndex(s => new { s.LevelReached, s.AchievedAt });
            });
        }
    }
}
