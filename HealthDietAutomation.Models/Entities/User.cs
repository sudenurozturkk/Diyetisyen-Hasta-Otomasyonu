using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthDietAutomation.Models.Entities
{
    /// <summary>
    /// Represents a user in the system (Patient or Dietitian)
    /// </summary>
    [Table("Users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Kullanýcý adý zorunludur")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanýcý adý 3-50 karakter olmalýdýr")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Þifre zorunludur")]
        [StringLength(100, ErrorMessage = "Þifre en fazla 100 karakter olabilir")]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; } // Patient, Dietitian, Admin

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastLoginAt { get; set; }

        // Navigation property
        public virtual UserProfile Profile { get; set; }

        // For Dietitian
        public virtual DietitianProfile DietitianProfile { get; set; }
    }
}
