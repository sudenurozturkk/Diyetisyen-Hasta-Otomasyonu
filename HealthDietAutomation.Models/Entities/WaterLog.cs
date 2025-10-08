using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Daily water intake tracking
    /// </summary>
    [Table("WaterLogs")]
    public class WaterLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime LogDate { get; set; }

        [Required]
        public int AmountML { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
