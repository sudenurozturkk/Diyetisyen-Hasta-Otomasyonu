using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Food item in the system library
    /// </summary>
    [Table("Foods")]
    public class Food
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FoodId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Category { get; set; } // Breakfast, Lunch, Dinner, Snack

        [Required]
        public int CaloriesPer100g { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal ProteinPer100g { get; set; } // grams

        [Column(TypeName = "decimal(5,2)")]
        public decimal FatPer100g { get; set; } // grams

        [Column(TypeName = "decimal(5,2)")]
        public decimal CarbsPer100g { get; set; } // grams

        [Column(TypeName = "decimal(5,2)")]
        public decimal FiberPer100g { get; set; } // grams

        [StringLength(50)]
        public string Unit { get; set; } // gram, adet, porsiyon

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
