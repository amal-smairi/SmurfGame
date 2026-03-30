using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmurfForestGame.Models;

public abstract class Creature
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int GridX { get; set; }
    public int GridY { get; set; }
    public int Speed { get; set; }
    public int Damage { get; set; }

    [NotMapped]
    public bool IsAlive => Health > 0;

    public virtual void TakeDamage(int amount) =>
        Health = Math.Max(0, Health - amount);

    public virtual void Heal(int amount) =>
        Health = Math.Min(MaxHealth, Health + amount);
}
