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

        [Required]
        [Range(-10, 10)]
        [Display(Name = "Position X")]
        public int PositionX { get; set; }

        [Required]
        [Range(-10, 10)]
        [Display(Name = "Position Y")]
        public int PositionY { get; set; }

        // Propriété commune pour tous les items (soin unitaire)
        [Range(0, 100)]
        public int PointsDeSoin { get; set; } = 0;

        // Foreign Key
        public int? SmurfId { get; set; }

        // Navigation property
        [ForeignKey("SmurfId")]
        public Smurf? Smurf { get; set; }
    }
}