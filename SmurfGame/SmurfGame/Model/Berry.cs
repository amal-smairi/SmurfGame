
using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    // Soigne n'importe quelle créature qui marche dessus
    public class Berry : Item
    {
        [Range(1, int.MaxValue)]
        public int HealAmount { get; set; } = 15;
    }
}
