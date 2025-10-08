using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Notification system for patient-dietitian communication
    /// </summary>
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NotificationId { get; set; }

        [Required]
        public int RecipientUserId { get; set; }

        public int? SenderUserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } // AppointmentRequest, DietPlanChange, PlanModificationRequest, Message, Reminder

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; }

        [StringLength(50)]
        public string Priority { get; set; } // Low, Normal, High, Urgent

        public bool IsRead { get; set; }

        public DateTime? ReadAt { get; set; }

        [StringLength(50)]
        public string Status { get; set; } // Pending, Approved, Rejected, Completed

        // Reference to related entity
        public int? RelatedEntityId { get; set; }

        [StringLength(50)]
        public string RelatedEntityType { get; set; } // Appointment, DietPlan, DailyLog

        public DateTime CreatedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        // Navigation properties
        [ForeignKey("RecipientUserId")]
        public virtual User Recipient { get; set; }

        [ForeignKey("SenderUserId")]
        public virtual User Sender { get; set; }
    }
}
