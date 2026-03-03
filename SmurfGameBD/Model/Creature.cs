using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Creature
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères")]
        [Display(Name = "Nom de la créature")]
        public string Nom { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Les points de vie doivent être entre 0 et 100")]
        [Display(Name = "Points de vie")]
        public int PointsDeVie { get; set; } = 100;

        [Required]
        [Range(-10, 10, ErrorMessage = "La position X doit être entre -10 et 10")]
        [Display(Name = "Position X")]
        public int PositionX { get; set; }

        [Required]
        [Range(-10, 10, ErrorMessage = "La position Y doit être entre -10 et 10")]
        [Display(Name = "Position Y")]
        public int PositionY { get; set; }
    }
}
