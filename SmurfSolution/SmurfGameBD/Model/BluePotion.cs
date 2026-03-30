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



    }
}
