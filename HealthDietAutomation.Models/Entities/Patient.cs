using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    [Table("Patients")]
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        public int UserId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Surname { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public decimal Height { get; set; } // cm

        [Required]
        public decimal Weight { get; set; } // kg

        public decimal? TargetWeight { get; set; } // kg

        [MaxLength(500)]
        public string HealthInfo { get; set; } // Medical conditions, allergies

        [MaxLength(500)]
        public string Goals { get; set; } // Weight loss, muscle gain, etc.

        public int? AssignedDietitianId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        public bool IsActive { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("AssignedDietitianId")]
        public virtual User AssignedDietitian { get; set; }

        // Calculated properties
        [NotMapped]
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        [NotMapped]
        public decimal BMI
        {
            get
            {
                if (Height > 0)
                {
                    var heightInMeters = Height / 100m;
                    return Weight / (heightInMeters * heightInMeters);
                }
                return 0;
            }
        }

        [NotMapped]
        public string BMICategory
        {
            get
            {
                var bmi = BMI;
                if (bmi < 18.5m) return "Zayýf";
                if (bmi < 25m) return "Normal";
                if (bmi < 30m) return "Fazla Kilolu";
                return "Obez";
            }
        }

        [NotMapped]
        public string FullName => $"{Name} {Surname}";
    }
}
