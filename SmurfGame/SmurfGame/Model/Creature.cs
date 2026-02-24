using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmurfGame.Model
{
    public abstract class Creature
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        public int Health { get; set; } = 100;

        [Required]
        public double X { get; set; }

        [Required]
        public double Y { get; set; }

        public bool IsAlive { get; set; } = true;
    }
}
