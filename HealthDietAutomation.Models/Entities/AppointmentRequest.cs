using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    [Table("AppointmentRequests")]
    public class AppointmentRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Surname { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; }

        [Required]
        public DateTime RequestedDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } // Pending, Approved, Denied

        public DateTime CreatedAt { get; set; }

        public int? DoctorId { get; set; }

        [MaxLength(500)]
        public string DoctorNotes { get; set; }

        public DateTime? ResponseDate { get; set; }

        public int? PatientId { get; set; } // Set after account creation

        // Navigation properties
        [ForeignKey("DoctorId")]
        public virtual User Doctor { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient Patient { get; set; }

        [NotMapped]
        public string FullName => $"{Name} {Surname}";

        [NotMapped]
        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case "Pending": return "Beklemede";
                    case "Approved": return "Onaylandý";
                    case "Denied": return "Reddedildi";
                    default: return Status;
                }
            }
        }
    }
}
