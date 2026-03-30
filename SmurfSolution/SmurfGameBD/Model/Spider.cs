using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Spider: Bug
    {


        [Display(Name = "Possede Web Actif")]
        public bool PossedeSiteWebActif { get; set; } 
    }
}
