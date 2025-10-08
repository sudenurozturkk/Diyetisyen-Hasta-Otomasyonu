using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Individual meal in a diet plan
    /// </summary>
    [Table("DietPlanMeals")]
    public class DietPlanMeal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlanMealId { get; set; }

        [Required]
        public int PlanId { get; set; }

        [Required]
        public int DayOfWeek { get; set; } // 0=Sunday, 1=Monday, etc.

        [Required]
        [StringLength(50)]
        public string MealType { get; set; } // Breakfast, Lunch, Dinner, Snack1, Snack2

        [Required]
        public TimeSpan MealTime { get; set; }

        [Required]
        public int FoodId { get; set; }

        [Required]
        [Column(TypeName = "decimal(8,2)")]
        public decimal Quantity { get; set; }

        [StringLength(50)]
        public string Unit { get; set; }

        public int Calories { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal Protein { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal Fat { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal Carbs { get; set; }

        [StringLength(200)]
        public string Notes { get; set; }

        public int DisplayOrder { get; set; }

        // Navigation properties
        [ForeignKey("PlanId")]
        public virtual DietPlan DietPlan { get; set; }

        [ForeignKey("FoodId")]
        public virtual Food Food { get; set; }
    }
}
