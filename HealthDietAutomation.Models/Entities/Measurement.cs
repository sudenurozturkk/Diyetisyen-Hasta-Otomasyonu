using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Patient's body measurements over time
    /// </summary>
    [Table("Measurements")]
    public class Measurement
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MeasurementId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public DateTime MeasurementDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal Weight { get; set; } // kg

        [Column(TypeName = "decimal(5,2)")]
        public decimal? BodyFatPercentage { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? MuscleMassPercentage { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? WaistCircumference { get; set; } // cm

        [Column(TypeName = "decimal(5,2)")]
        public decimal? HipCircumference { get; set; } // cm

        [Column(TypeName = "decimal(5,2)")]
        public decimal? ChestCircumference { get; set; } // cm

        [Column(TypeName = "decimal(5,2)")]
        public decimal? ArmCircumference { get; set; } // cm

        [StringLength(500)]
        public string Notes { get; set; }

        public int? RecordedByDietitianId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual User Patient { get; set; }

        [ForeignKey("RecordedByDietitianId")]
        public virtual User RecordedByDietitian { get; set; }

        // Calculated properties
        [NotMapped]
        public decimal BMI
        {
            get
            {
                if (Patient?.Profile == null) return 0;
                return Weight / ((Patient.Profile.Height / 100) * (Patient.Profile.Height / 100));
            }
        }
    }
}
