using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Weekly diet plan created by dietitian for patient
    /// </summary>
    [Table("DietPlans")]
    public class DietPlan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlanId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DietitianId { get; set; }

        [Required]
        [StringLength(200)]
        public string PlanName { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public int TargetCalories { get; set; }

        [StringLength(50)]
        public string Status { get; set; } // Active, Completed, Pending, Cancelled

        [StringLength(1000)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Goals { get; set; }

        [StringLength(500)]
        public string Restrictions { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual User Patient { get; set; }

        [ForeignKey("DietitianId")]
        public virtual User Dietitian { get; set; }

        public virtual ICollection<DietPlanMeal> Meals { get; set; }
    }
}
