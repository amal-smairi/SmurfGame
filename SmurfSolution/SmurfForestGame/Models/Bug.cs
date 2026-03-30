namespace SmurfForestGame.Models;

public abstract class Bug : Creature
{
    public BugType BugType { get; set; }
}

public class Spider : Bug
{
    public Spider()
    {
        BugType   = BugType.Spider;
        Name      = "Spider";
        MaxHealth = 60;
        Health    = 60;
        Damage    = 15;
        Speed     = 1;
    }
}

public class BzzFly : Bug
{
    public BzzFly()
    {
        BugType   = BugType.BzzFly;
        Name      = "BzzFly";
        MaxHealth = 40;
        Health    = 40;
        Damage    = 25;
        Speed     = 2;
    }
}
