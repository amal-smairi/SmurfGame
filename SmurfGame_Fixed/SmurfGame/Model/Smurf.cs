using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmurfGameBD.Model
{
    /// <summary>Type de Schtroumpf — détermine les stats de jeu</summary>
    public enum SmurfType
    {
        Normal    = 0,
        Hefty     = 1,   // Costaud
        Brainy    = 2,   // À Lunettes
        Smurfette = 3,   // Schtroumpfette
        Papa      = 4    // Grand Schtroumpf
    }

    public class Smurf : Creature
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Couleur du bonnet")]
        public string CouleurBonnet { get; set; } = "Blanc";

        [Range(0, int.MaxValue)]
        public int SalsepareilleCollected { get; set; } = 0;

        [Display(Name = "Est le Grand Schtroumpf")]
        public bool EstGrandSchtroumpf { get; set; } = false;

        /// <summary>Type de personnage sélectionné par le joueur</summary>
        public SmurfType TypeSmurf { get; set; } = SmurfType.Normal;

        public virtual List<Item?> Items { get; set; } = new();
    }
}
