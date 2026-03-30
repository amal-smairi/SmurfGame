using System.ComponentModel.DataAnnotations;

namespace SmurfForestGame.Models;

public class Score
{
    [Key]
    public int       Id              { get; set; }
    public string    PlayerName      { get; set; } = "";
    public SmurfType SmurfType       { get; set; }
    public int       Points          { get; set; }
    public int       BerriesEaten    { get; set; }
    public int       PotionsUsed     { get; set; }
    public bool      Won             { get; set; }
    public int       DurationSeconds { get; set; }
    public DateTime  PlayedAt        { get; set; } = DateTime.Now;

    public string SmurfDisplay => SmurfType switch
    {
        SmurfType.Papa      => "👴 Grand Schtroumpf",
        SmurfType.Brainy    => "🤓 À Lunettes",
        SmurfType.Hefty     => "💪 Costaud",
        SmurfType.Smurfette => "👧 Schtroumpfette",
        _ => "?"
    };

    public string DurationDisplay
    {
        get
        {
            var ts = TimeSpan.FromSeconds(DurationSeconds);
            return $"{ts.Minutes:D2}:{ts.Seconds:D2}";
        }
    }
}
