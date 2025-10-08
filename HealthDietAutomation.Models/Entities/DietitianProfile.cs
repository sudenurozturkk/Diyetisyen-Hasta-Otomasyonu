using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Dietitian professional profile
    /// </summary>
    [Table("DietitianProfiles")]
    public class DietitianProfile
    {
        [Key, ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(50)]
        public string Specialization { get; set; } // Weight Loss, Sports Nutrition, Clinical, etc.

        [StringLength(50)]
        public string LicenseNumber { get; set; }

        [StringLength(200)]
        public string Qualifications { get; set; }

        public int YearsOfExperience { get; set; }

        [StringLength(500)]
        public string Bio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? ConsultationFee { get; set; }

        public bool IsAvailableForNewPatients { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation property
        public virtual User User { get; set; }
    }
}
