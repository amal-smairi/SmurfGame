using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Smurf: Creature
    {

        [Required]
        [StringLength(20)]
        [Display(Name = "Couleur du bonnet")]
        public string CouleurBonnet { get; set; } = "Blanc";

        [Range(1, 100)]
        [Display(Name = "Niveau de sagesse")]
        public int NiveauSagesse { get; set; } = 1;

        [Display(Name = "Est le Grand Schtroumpf")]
        public bool EstGrandSchtroumpf { get; set; } = false;

        public virtual List<Item?> Items { get; set; } 
    }
}
