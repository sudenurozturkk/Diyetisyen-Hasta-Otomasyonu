using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Exercise type library
    /// </summary>
    [Table("Exercises")]
    public class Exercise
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExerciseId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Category { get; set; } // Cardio, Strength, Flexibility, Sports

        [Required]
        public int CaloriesPerHour { get; set; }

        [StringLength(50)]
        public string IntensityLevel { get; set; } // Low, Medium, High

        [StringLength(200)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
