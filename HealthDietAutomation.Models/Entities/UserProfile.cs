using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// User health profile containing personal and health information
    /// </summary>
    [Table("UserProfiles")]
    public class UserProfile
    {
        [Key, ForeignKey("User")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } // Erkek, Kadýn, Diðer

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Height { get; set; } // cm

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal Weight { get; set; } // kg

        [Column(TypeName = "decimal(6,2)")]
        public decimal? TargetWeight { get; set; } // kg

        [StringLength(500)]
        public string ChronicDiseases { get; set; }

        [StringLength(500)]
        public string Allergies { get; set; }

        [StringLength(50)]
        public string ActivityLevel { get; set; } // Sedentary, Light, Moderate, Active, VeryActive

        public int? DailyCalorieGoal { get; set; }

        public int? DailyWaterGoal { get; set; } // ml

        public DateTime UpdatedAt { get; set; }

        // Navigation property
        public virtual User User { get; set; }

        // Calculated properties
        [NotMapped]
        public decimal BMI => Weight / ((Height / 100) * (Height / 100));

        [NotMapped]
        public string BMICategory
        {
            get
            {
                var bmi = BMI;
                if (bmi < 18.5m) return "Zayýf";
                if (bmi < 25m) return "Normal";
                if (bmi < 30m) return "Kilolu";
                return "Obez";
            }
        }
    }
}
