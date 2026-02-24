using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Model
{
    public class Smurf : Creature
    {
        [Range(1, 100)]
        public int Level { get; set; } = 1;

        public bool IsLeader { get; set; } = false;

        [Range(0, int.MaxValue)]
        public int SalsepareilleCollected { get; set; } = 0;
    }
}
