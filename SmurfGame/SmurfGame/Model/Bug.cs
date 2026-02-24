using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    public abstract class Bug : Creature
    {
        [Range(0, int.MaxValue)]
        public int AttackDamage { get; set; } = 10;

        [Range(0, int.MaxValue)]
        public double MoveRange { get; set; } = 1.0;
    }
}
