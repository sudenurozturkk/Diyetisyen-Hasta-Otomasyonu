using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Patient request to modify diet plan
    /// </summary>
    [Table("PlanModificationRequests")]
    public class PlanModificationRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DietitianId { get; set; }

        [Required]
        public int PlanId { get; set; }

        public int? PlanMealId { get; set; }

        [Required]
        [StringLength(50)]
        public string RequestType { get; set; } // Replace, Remove, Add, Modify

        [Required]
        [StringLength(1000)]
        public string Reason { get; set; }

        [StringLength(500)]
        public string SuggestedChange { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // Pending, Approved, Rejected

        [StringLength(500)]
        public string DietitianResponse { get; set; }

        public DateTime RequestDate { get; set; }

        public DateTime? ResponseDate { get; set; }

        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual User Patient { get; set; }

        [ForeignKey("DietitianId")]
        public virtual User Dietitian { get; set; }

        [ForeignKey("PlanId")]
        public virtual DietPlan DietPlan { get; set; }

        [ForeignKey("PlanMealId")]
        public virtual DietPlanMeal PlanMeal { get; set; }
    }
}
