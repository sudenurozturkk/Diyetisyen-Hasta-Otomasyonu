using System.Data.Entity;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL
{
    /// <summary>
    /// Entity Framework DbContext for Dietitian-Patient Automation System
    /// </summary>
    public class HealthDietDbContext : DbContext
    {
        public HealthDietDbContext() : base("name=HealthDietDB")
        {
            // Enable lazy loading
            this.Configuration.LazyLoadingEnabled = true;
            this.Configuration.ProxyCreationEnabled = true;
        }

        // User & Profile DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<DietitianProfile> DietitianProfiles { get; set; }
        
        // Food & Meal DbSets
        public DbSet<Food> Foods { get; set; }
        public DbSet<Meal> Meals { get; set; }
        
        // Exercise DbSets
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<ExerciseLog> ExerciseLogs { get; set; }
        
        // Tracking DbSets
        public DbSet<WaterLog> WaterLogs { get; set; }
        public DbSet<WeightLog> WeightLogs { get; set; }
        
        // Dietitian-Patient System DbSets
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<AvailableSlot> AvailableSlots { get; set; }
        public DbSet<DietPlan> DietPlans { get; set; }
        public DbSet<DietPlanMeal> DietPlanMeals { get; set; }
        public DbSet<DailyLog> DailyLogs { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<PlanModificationRequest> PlanModificationRequests { get; set; }
        
        // New Guest ? Doctor ? Patient DbSets
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<AppointmentRequest> AppointmentRequests { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // User relationships
            modelBuilder.Entity<User>()
                .HasOptional(u => u.Profile)
                .WithRequired(p => p.User);

            // Patient relationships
            modelBuilder.Entity<Patient>()
                .HasRequired(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Patient>()
                .HasOptional(p => p.AssignedDietitian)
                .WithMany()
                .HasForeignKey(p => p.AssignedDietitianId)
                .WillCascadeOnDelete(false);

            // Message relationships
            modelBuilder.Entity<Message>()
                .HasRequired(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.FromUserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Message>()
                .HasRequired(m => m.Recipient)
                .WithMany()
                .HasForeignKey(m => m.ToUserId)
                .WillCascadeOnDelete(false);

            // AppointmentRequest relationships
            modelBuilder.Entity<AppointmentRequest>()
                .HasOptional(ar => ar.Doctor)
                .WithMany()
                .HasForeignKey(ar => ar.DoctorId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<AppointmentRequest>()
                .HasOptional(ar => ar.Patient)
                .WithMany()
                .HasForeignKey(ar => ar.PatientId)
                .WillCascadeOnDelete(false);

            // Meal relationships
            modelBuilder.Entity<Meal>()
                .HasRequired(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Meal>()
                .HasRequired(m => m.Food)
                .WithMany()
                .HasForeignKey(m => m.FoodId)
                .WillCascadeOnDelete(false);

            // Exercise relationships
            modelBuilder.Entity<ExerciseLog>()
                .HasRequired(el => el.User)
                .WithMany()
                .HasForeignKey(el => el.UserId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ExerciseLog>()
                .HasRequired(el => el.Exercise)
                .WithMany()
                .HasForeignKey(el => el.ExerciseId)
                .WillCascadeOnDelete(false);

            // Notification relationships
            modelBuilder.Entity<Notification>()
                .HasRequired(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .WillCascadeOnDelete(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
