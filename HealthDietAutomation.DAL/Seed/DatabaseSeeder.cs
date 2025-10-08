using System;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.Models.Entities;
using HealthDietAutomation.BLL.Services;

namespace HealthDietAutomation.DAL.Seed
{
    /// <summary>
    /// Database seeder for Dietitian-Patient Automation System
    /// </summary>
    public class DatabaseSeeder
    {
        private readonly HealthDietDbContext _context;

        public DatabaseSeeder()
        {
            _context = new HealthDietDbContext();
        }

        public void SeedAll()
        {
            SeedUsers();
            SeedFoods();
            SeedExercises();
        }

        private void SeedUsers()
        {
            if (_context.Users.Any()) return;

            var authService = new AuthService();

            // Create admin user
            var admin = new User
            {
                Username = "admin",
                PasswordHash = authService.HashPassword("admin123"),
                Role = "Admin",
                Email = "admin@healthdiet.com",
                Phone = "0555 000 00 00",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(admin);
            _context.SaveChanges();

            // Create dietitian users
            var dietitian1 = new User
            {
                Username = "diyetisyen1",
                PasswordHash = authService.HashPassword("diyet123"),
                Role = "Dietitian",
                Email = "ayse.demir@healthdiet.com",
                Phone = "0555 111 11 11",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(dietitian1);
            _context.SaveChanges();

            var dietitianProfile1 = new DietitianProfile
            {
                UserId = dietitian1.UserId,
                FullName = "Dyt. Ayþe Demir",
                Specialization = "Kilo Yönetimi ve Obezite",
                LicenseNumber = "DYT-2018-12345",
                Qualifications = "Beslenme ve Diyetetik Yüksek Lisans",
                YearsOfExperience = 8,
                Bio = "8 yýllýk deneyime sahip kilo yönetimi uzmaný",
                ConsultationFee = 500m,
                IsAvailableForNewPatients = true,
                UpdatedAt = DateTime.Now
            };
            _context.DietitianProfiles.Add(dietitianProfile1);

            var dietitian2 = new User
            {
                Username = "diyetisyen2",
                PasswordHash = authService.HashPassword("diyet123"),
                Role = "Dietitian",
                Email = "mehmet.yilmaz@healthdiet.com",
                Phone = "0555 222 22 22",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(dietitian2);
            _context.SaveChanges();

            var dietitianProfile2 = new DietitianProfile
            {
                UserId = dietitian2.UserId,
                FullName = "Dyt. Mehmet Yýlmaz",
                Specialization = "Spor Beslenmesi",
                LicenseNumber = "DYT-2016-67890",
                Qualifications = "Spor Bilimleri ve Beslenme Uzmaný",
                YearsOfExperience = 10,
                Bio = "Sporcular ve aktif yaþam tarzý için beslenme uzmaný",
                ConsultationFee = 600m,
                IsAvailableForNewPatients = true,
                UpdatedAt = DateTime.Now
            };
            _context.DietitianProfiles.Add(dietitianProfile2);

            // Create patient users
            var patient1 = new User
            {
                Username = "hasta1",
                PasswordHash = authService.HashPassword("hasta123"),
                Role = "Patient",
                Email = "zeynep.kaya@email.com",
                Phone = "0555 333 33 33",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(patient1);
            _context.SaveChanges();

            var patientProfile1 = new UserProfile
            {
                UserId = patient1.UserId,
                FullName = "Zeynep Kaya",
                Age = 28,
                Gender = "Kadýn",
                Height = 165,
                Weight = 75,
                TargetWeight = 60,
                ChronicDiseases = "Yok",
                Allergies = "Fýndýk",
                ActivityLevel = "Light",
                DailyCalorieGoal = 1600,
                DailyWaterGoal = 2000,
                UpdatedAt = DateTime.Now
            };
            _context.UserProfiles.Add(patientProfile1);

            var patient2 = new User
            {
                Username = "hasta2",
                PasswordHash = authService.HashPassword("hasta123"),
                Role = "Patient",
                Email = "ali.ozturk@email.com",
                Phone = "0555 444 44 44",
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _context.Users.Add(patient2);
            _context.SaveChanges();

            var patientProfile2 = new UserProfile
            {
                UserId = patient2.UserId,
                FullName = "Ali Öztürk",
                Age = 35,
                Gender = "Erkek",
                Height = 178,
                Weight = 95,
                TargetWeight = 80,
                ChronicDiseases = "Tip 2 Diyabet",
                Allergies = "Yok",
                ActivityLevel = "Moderate",
                DailyCalorieGoal = 2000,
                DailyWaterGoal = 2500,
                UpdatedAt = DateTime.Now
            };
            _context.UserProfiles.Add(patientProfile2);

            _context.SaveChanges();

            // Add some available slots for dietitians
            AddDietitianSlots(dietitian1.UserId);
            AddDietitianSlots(dietitian2.UserId);
        }

        private void AddDietitianSlots(int dietitianId)
        {
            var slots = new[]
            {
                new AvailableSlot { DietitianId = dietitianId, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0), IsActive = true, CreatedAt = DateTime.Now },
                new AvailableSlot { DietitianId = dietitianId, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = DateTime.Now },
                new AvailableSlot { DietitianId = dietitianId, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0), IsActive = true, CreatedAt = DateTime.Now },
                new AvailableSlot { DietitianId = dietitianId, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(17, 0, 0), IsActive = true, CreatedAt = DateTime.Now },
                new AvailableSlot { DietitianId = dietitianId, DayOfWeek = DayOfWeek.Friday, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0), IsActive = true, CreatedAt = DateTime.Now },
            };

            _context.AvailableSlots.AddRange(slots);
            _context.SaveChanges();
        }

        private void SeedFoods()
        {
            if (_context.Foods.Any()) return;

            var foods = new[]
            {
                new Food { Name = "Yulaf Ezmesi", Category = "Breakfast", CaloriesPer100g = 389, ProteinPer100g = 16.9m, FatPer100g = 6.9m, CarbsPer100g = 66.3m, FiberPer100g = 10.6m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Tavuk Göðsü (Izgara)", Category = "Lunch", CaloriesPer100g = 165, ProteinPer100g = 31m, FatPer100g = 3.6m, CarbsPer100g = 0m, FiberPer100g = 0m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Somon Balýðý", Category = "Dinner", CaloriesPer100g = 208, ProteinPer100g = 20m, FatPer100g = 13m, CarbsPer100g = 0m, FiberPer100g = 0m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Brokoli", Category = "Lunch", CaloriesPer100g = 34, ProteinPer100g = 2.8m, FatPer100g = 0.4m, CarbsPer100g = 7m, FiberPer100g = 2.6m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Kahverengi Pirinç", Category = "Lunch", CaloriesPer100g = 370, ProteinPer100g = 7.9m, FatPer100g = 2.9m, CarbsPer100g = 77.2m, FiberPer100g = 3.5m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Yumurta", Category = "Breakfast", CaloriesPer100g = 155, ProteinPer100g = 13m, FatPer100g = 11m, CarbsPer100g = 1.1m, FiberPer100g = 0m, Unit = "adet", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Yunan Yoðurdu", Category = "Snack", CaloriesPer100g = 59, ProteinPer100g = 10m, FatPer100g = 0.4m, CarbsPer100g = 3.6m, FiberPer100g = 0m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Badem", Category = "Snack", CaloriesPer100g = 579, ProteinPer100g = 21m, FatPer100g = 50m, CarbsPer100g = 22m, FiberPer100g = 12.5m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Elma", Category = "Snack", CaloriesPer100g = 52, ProteinPer100g = 0.3m, FatPer100g = 0.2m, CarbsPer100g = 14m, FiberPer100g = 2.4m, Unit = "adet", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Muz", Category = "Snack", CaloriesPer100g = 89, ProteinPer100g = 1.1m, FatPer100g = 0.3m, CarbsPer100g = 23m, FiberPer100g = 2.6m, Unit = "adet", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Ispanak", Category = "Lunch", CaloriesPer100g = 23, ProteinPer100g = 2.9m, FatPer100g = 0.4m, CarbsPer100g = 3.6m, FiberPer100g = 2.2m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Kinoa", Category = "Lunch", CaloriesPer100g = 368, ProteinPer100g = 14.1m, FatPer100g = 6.1m, CarbsPer100g = 64.2m, FiberPer100g = 7m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Avokado", Category = "Snack", CaloriesPer100g = 160, ProteinPer100g = 2m, FatPer100g = 15m, CarbsPer100g = 9m, FiberPer100g = 7m, Unit = "gram", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Süt (Yarým Yaðlý)", Category = "Breakfast", CaloriesPer100g = 50, ProteinPer100g = 3.4m, FatPer100g = 1.8m, CarbsPer100g = 4.8m, FiberPer100g = 0m, Unit = "ml", IsActive = true, CreatedAt = DateTime.Now },
                new Food { Name = "Tam Buðday Ekmeði", Category = "Breakfast", CaloriesPer100g = 247, ProteinPer100g = 13m, FatPer100g = 3.4m, CarbsPer100g = 41m, FiberPer100g = 7m, Unit = "dilim", IsActive = true, CreatedAt = DateTime.Now }
            };

            _context.Foods.AddRange(foods);
            _context.SaveChanges();
        }

        private void SeedExercises()
        {
            if (_context.Exercises.Any()) return;

            var exercises = new[]
            {
                new Exercise { Name = "Koþu (Orta Tempo)", Category = "Cardio", CaloriesPerHour = 600, IntensityLevel = "Medium", Description = "Orta tempoda koþu", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Yürüyüþ (Hýzlý)", Category = "Cardio", CaloriesPerHour = 300, IntensityLevel = "Low", Description = "Hýzlý tempoda yürüyüþ", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Bisiklet", Category = "Cardio", CaloriesPerHour = 500, IntensityLevel = "Medium", Description = "Bisiklet sürme", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Yüzme", Category = "Cardio", CaloriesPerHour = 550, IntensityLevel = "Medium", Description = "Yüzme", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Aðýrlýk Antrenmaný", Category = "Strength", CaloriesPerHour = 400, IntensityLevel = "High", Description = "Genel aðýrlýk antrenmaný", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Yoga", Category = "Flexibility", CaloriesPerHour = 200, IntensityLevel = "Low", Description = "Yoga ve esneme", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Pilates", Category = "Flexibility", CaloriesPerHour = 250, IntensityLevel = "Medium", Description = "Pilates egzersizleri", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "HIIT", Category = "Cardio", CaloriesPerHour = 700, IntensityLevel = "High", Description = "Yüksek yoðunluklu interval antrenman", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Dans", Category = "Cardio", CaloriesPerHour = 350, IntensityLevel = "Medium", Description = "Dans egzersizi", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Futbol", Category = "Sports", CaloriesPerHour = 600, IntensityLevel = "High", Description = "Futbol maçý", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Basketbol", Category = "Sports", CaloriesPerHour = 550, IntensityLevel = "High", Description = "Basketbol maçý", IsActive = true, CreatedAt = DateTime.Now },
                new Exercise { Name = "Tenis", Category = "Sports", CaloriesPerHour = 450, IntensityLevel = "Medium", Description = "Tenis maçý", IsActive = true, CreatedAt = DateTime.Now }
            };

            _context.Exercises.AddRange(exercises);
            _context.SaveChanges();
        }
    }
}
