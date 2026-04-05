using System;
using System.ComponentModel.DataAnnotations;

namespace SmurfGameBD.Model
{
    public class ScoreRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string PlayerName { get; set; } = "Schtroumpf";

        [Range(0, int.MaxValue)]
        public int Score { get; set; } = 0;

        [Range(1, 99)]
        public int Level { get; set; } = 1;

        [Range(0, 200)]
        public int HpRestant { get; set; } = 100;

        public DateTime DatePartie { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string CouleurBonnet { get; set; } = "Blanc";

        /// <summary>Type de smurf utilisé lors de la partie</summary>
        public SmurfType TypeSmurf { get; set; } = SmurfType.Normal;

        /// <summary>Durée de la partie en secondes</summary>
        public int DureeSecondes { get; set; } = 0;
    }
}
