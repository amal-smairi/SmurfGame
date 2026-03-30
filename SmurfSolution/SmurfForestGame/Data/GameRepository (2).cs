using SmurfForestGame.Models;

namespace SmurfForestGame.Data;

public class GameRepository
{
    public void SaveScore(Score score)
    {
        using var ctx = new ForestGameContext();
        ctx.Scores.Add(score);
        ctx.SaveChanges();
    }

    public List<Score> GetTopScores(int count = 20)
    {
        using var ctx = new ForestGameContext();
        return ctx.Scores
            .OrderByDescending(s => s.Points)
            .ThenBy(s => s.DurationSeconds)
            .Take(count)
            .ToList();
    }
}
