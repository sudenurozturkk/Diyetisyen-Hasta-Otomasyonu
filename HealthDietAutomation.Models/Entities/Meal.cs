using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Daily meal entry by user
    /// </summary>
    [Table("Meals")]
    public class Meal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MealId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required]
        public DateTime MealDate { get; set; }

        [Required]
        [StringLength(50)]
        public string MealType { get; set; } // Breakfast, Lunch, Dinner, Snack

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Quantity { get; set; } // Amount consumed

        [StringLength(50)]
        public string Unit { get; set; }

        public int TotalCalories { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal TotalProtein { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal TotalFat { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal TotalCarbs { get; set; }

        [StringLength(200)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("FoodId")]
        public virtual Food Food { get; set; }
    }
}
