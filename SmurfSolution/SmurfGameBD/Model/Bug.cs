using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Bug : Creature
    {


        [Range(1, 10)]
        [Display(Name = "Niveau de danger")]
        public int NiveauDanger { get; set; } 

        [Display(Name = "Est venimeux")]
        public bool EstVenimeux { get; set; } = false;

        [Range(1, 5)]
        [Display(Name = "Vitesse de déplacement")]
        public int Vitesse { get; set; } 
    }

}
