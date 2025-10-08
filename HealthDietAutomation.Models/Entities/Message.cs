using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    [Table("Messages")]
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        public int FromUserId { get; set; }

        public int ToUserId { get; set; }

        [Required]
        [MaxLength(1000)]
        public string MessageText { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsSeen { get; set; }

        public DateTime? SeenDate { get; set; }

        // Navigation properties
        [ForeignKey("FromUserId")]
        public virtual User Sender { get; set; }

        [ForeignKey("ToUserId")]
        public virtual User Recipient { get; set; }
    }
}
