using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Patient's daily food log
    /// </summary>
    [Table("DailyLogs")]
    public class DailyLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public DateTime LogDate { get; set; }

        [Required]
        [StringLength(50)]
        public string MealType { get; set; }

        public int? FoodId { get; set; }

        [StringLength(200)]
        public string FoodDescription { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? Quantity { get; set; }

        [StringLength(50)]
        public string Unit { get; set; }

        public int EstimatedCalories { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        public bool IsForbiddenFood { get; set; } // Patient ate something not in plan

        public bool IsFromDietPlan { get; set; }

        public int? PlanMealId { get; set; }

        // Water intake
        public int? WaterIntakeML { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual User Patient { get; set; }

        [ForeignKey("FoodId")]
        public virtual Food Food { get; set; }

        [ForeignKey("PlanMealId")]
        public virtual DietPlanMeal PlanMeal { get; set; }
    }
}
