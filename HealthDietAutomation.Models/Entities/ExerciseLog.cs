using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Daily exercise activity log
    /// </summary>
    [Table("ExerciseLogs")]
    public class ExerciseLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ExerciseId { get; set; }

        [Required]
        public DateTime ExerciseDate { get; set; }

        [Required]
        public int DurationMinutes { get; set; }

        public int CaloriesBurned { get; set; }

        [StringLength(200)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ExerciseId")]
        public virtual Exercise Exercise { get; set; }
    }
}
