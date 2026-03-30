using Microsoft.EntityFrameworkCore;
using SmurfForestGame.Models;

namespace SmurfForestGame.Data;

public class ForestGameContext : DbContext
{
    public DbSet<Score> Scores { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder opts)
        => opts.UseSqlite("Data Source=smurfgame.db");

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Score>(e =>
        {
            e.ToTable("Scores");
            e.HasKey(s => s.Id);
            e.Property(s => s.PlayerName).IsRequired().HasMaxLength(50);
            e.Property(s => s.Points).HasDefaultValue(0);
            e.Property(s => s.PlayedAt).HasDefaultValueSql("datetime('now')");
        });
    }
}
