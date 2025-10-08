using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Appointment between patient and dietitian
    /// </summary>
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DietitianId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public int DurationMinutes { get; set; } // Default 30-60 minutes

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // Pending, Confirmed, Completed, Cancelled, Rejected

        [StringLength(50)]
        public string AppointmentType { get; set; } // Initial, FollowUp, CheckIn

        [StringLength(500)]
        public string Notes { get; set; }

        [StringLength(500)]
        public string PatientNotes { get; set; }

        [StringLength(500)]
        public string DietitianNotes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [ForeignKey("PatientId")]
        public virtual User Patient { get; set; }

        [ForeignKey("DietitianId")]
        public virtual User Dietitian { get; set; }
    }
}
