namespace SmurfForestGame.Models;

public class Smurf : Creature
{
    public SmurfType SmurfType { get; set; }
    public int Score { get; set; }
    public int BerriesEaten { get; set; }
    public int PotionsUsed { get; set; }

    public static Smurf Create(SmurfType type, string playerName) => type switch
    {
        SmurfType.Papa      => new Smurf { Name=playerName, SmurfType=type, MaxHealth=150, Health=150, Speed=1, Damage=15 },
        SmurfType.Brainy    => new Smurf { Name=playerName, SmurfType=type, MaxHealth=100, Health=100, Speed=2, Damage=10 },
        SmurfType.Hefty     => new Smurf { Name=playerName, SmurfType=type, MaxHealth=200, Health=200, Speed=1, Damage=25 },
        SmurfType.Smurfette => new Smurf { Name=playerName, SmurfType=type, MaxHealth=120, Health=120, Speed=2, Damage=12 },
        _ => throw new ArgumentException("Type invalide")
    };

    public (string DisplayName, string Desc, Color Color) Info() => SmurfType switch
    {
        SmurfType.Papa      => ("Grand Schtroumpf",       "Sage • Santé max élevée",    Color.FromArgb(200,80,80)),
        SmurfType.Brainy    => ("Schtroumpf à Lunettes",  "Rapide • Intelligence +",    Color.FromArgb(80,130,220)),
        SmurfType.Hefty     => ("Schtroumpf Costaud",     "Tank • Dommages élevés",     Color.FromArgb(60,160,60)),
        SmurfType.Smurfette => ("Schtroumpfette",         "Agile • Équilibrée",         Color.FromArgb(220,130,200)),
        _ => ("?","?",Color.Gray)
    };
}
