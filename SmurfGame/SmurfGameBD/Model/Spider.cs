using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Spider: Bug
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Type de toile")]
        public string TypeToile { get; set; } 

        [Range(6, 8)]
        [Display(Name = "Nombre de pattes")]
        public int NombrePattes { get; set; } 

        [Display(Name = "Peut grimper")]
        public bool PeutGrimper { get; set; } = true;
    }
}
