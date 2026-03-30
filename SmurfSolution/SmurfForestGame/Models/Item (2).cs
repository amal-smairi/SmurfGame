namespace SmurfForestGame.Models;

public abstract class Item
{
    public int     Id         { get; set; }
    public int     GridX      { get; set; }
    public int     GridY      { get; set; }
    public bool    IsActive   { get; set; } = true;
    public ItemType ItemType  { get; set; }
    public int     HealAmount { get; set; }

    public abstract void Apply(List<Creature> allCreatures, Creature? activator);
}

public class Berry : Item
{
    public Berry() { ItemType = ItemType.Berry; HealAmount = 15; }

    public override void Apply(List<Creature> all, Creature? activator)
    {
        activator?.Heal(HealAmount);
        IsActive = false;
    }
}

public class RedPotion : Item
{
    public RedPotion() { ItemType = ItemType.RedPotion; HealAmount = 40; }

    public override void Apply(List<Creature> all, Creature? activator)
    {
        if (activator is Smurf s) { s.Heal(HealAmount); s.PotionsUsed++; }
        IsActive = false;
    }
}

public class BluePotion : Item
{
    public BluePotion() { ItemType = ItemType.BluePotion; HealAmount = 20; }

    public override void Apply(List<Creature> all, Creature? activator)
    {
        foreach (var c in all) c.Heal(HealAmount);
        IsActive = false;
    }
}

public class Salsepareille : Item
{
    public Salsepareille() { ItemType = ItemType.Salsepareille; HealAmount = 0; }

    public override void Apply(List<Creature> all, Creature? activator)
    {
        IsActive = false; // win handled by GameViewModel
    }
}
