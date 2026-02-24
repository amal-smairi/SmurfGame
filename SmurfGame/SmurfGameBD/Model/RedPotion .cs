using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class RedPotion: Item
    {
        [Range(10, 50)]
        [Display(Name = "Points de soin")]
        public int PointsDeSoin { get; set; } 

        [Required]
        [StringLength(20)]
        public string Couleur { get; set; } 


    }
}
