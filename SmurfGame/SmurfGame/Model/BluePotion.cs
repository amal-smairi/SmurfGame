using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    // Soigne TOUTES les créatures de la forêt lorsqu'elle est activée
    public class BluePotion : Item
    {
        [Range(1, int.MaxValue)]
        public int GlobalHealAmount { get; set; } = 10;
    }
}
