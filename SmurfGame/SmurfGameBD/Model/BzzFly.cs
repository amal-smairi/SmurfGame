using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class BzzFly: Bug
    {
        [Range(1, 20)]
        [Display(Name = "Vitesse de vol")]
        public int VitesseVol { get; set; } 

        [Display(Name = "Peut voler")]
        public bool PeutVoler { get; set; } 
        [StringLength(30)]
        [Display(Name = "Bruit émis")]
        public string Bruit { get; set; } = "Bzzzz";
    }
}
