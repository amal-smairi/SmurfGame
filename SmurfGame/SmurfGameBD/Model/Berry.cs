using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Berry: Item
    {
        [Range(1, 10)]
        [Display(Name = "Points de soin")]
        public int PointsDeSoin { get; set; } 

        [Required]
        [StringLength(30)]
        [Display(Name = "Type de baie")]
        public string TypeBaie { get; set; } 
    }
}
