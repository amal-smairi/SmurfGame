using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class BluePotion: Item
    {
        [Range(1, 20)]
        [Display(Name = "Points de soin global")]
        public int PointsDeSoinGlobal { get; set; } = 5;

        [Required]
        [StringLength(20)]
        public string Couleur { get; set; } 

        [Display(Name = "Rayon d'effet")]
        public int RayonEffet { get; set; } 

    }
}
