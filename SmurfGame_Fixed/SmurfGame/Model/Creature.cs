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
        // FIX Bug 5: Ancienne contrainte [Range(0, 100)] bloquait la sauvegarde en DB
        // pour Hefty (200 HP) et Papa (150 HP) — EF Core valide les annotations avant SaveChanges.
        [Range(0, int.MaxValue, ErrorMessage = "Les points de vie doivent être positifs")]
        [Display(Name = "Points de vie")]
        public int PointsDeVie { get; set; } = 100;

        [Required]
        // FIX Bug 6: Ancienne contrainte [Range(-10, 10)] bloquait tout déplacement
        // dans le labyrinthe (grille 19x19, colonnes/lignes de 0 à 18).
        [Range(int.MinValue, int.MaxValue)]
        [Display(Name = "Position X")]
        public int PositionX { get; set; }

        [Required]
        [Range(int.MinValue, int.MaxValue)]
        [Display(Name = "Position Y")]
        public int PositionY { get; set; }
    }
}
