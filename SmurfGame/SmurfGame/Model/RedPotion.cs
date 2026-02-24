using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    // Soigne uniquement les Schtroumpfs, avec un effet amplifié par rapport à la baie
    public class RedPotion : Item
    {
        [Range(1, int.MaxValue)]
        public int HealAmount { get; set; } = 30;

        [Range(1.0, 10.0)]
        public double Amplifier { get; set; } = 2.0;
    }
}
