using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmurfGameBD.Model
{
    public class Item
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'objet est obligatoire")]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Nom de l'objet")]
        public string Nom { get; set; }

        [StringLength(200)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Range(-10, 10)]
        [Display(Name = "Position X")]
        public int PositionX { get; set; }

        [Required]
        [Range(-10, 10)]
        [Display(Name = "Position Y")]
        public int PositionY { get; set; }

        [Range(1, 50)]
        [Display(Name = "Valeur")]
        public int Valeur { get; set; } = 1;

        // Foreign Key
        public int? SmurfId { get; set; }

        // Navigation property
        [ForeignKey("SmurfId")]
        public Smurf? Smurf { get; set; }
    }
}
