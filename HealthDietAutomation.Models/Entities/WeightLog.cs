using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Weight tracking history
    /// </summary>
    [Table("WeightLogs")]
    public class WeightLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime LogDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(6,2)")]
        public decimal Weight { get; set; } // kg

        [StringLength(100)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
