using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Exercise tracking service
    /// </summary>
    public class ExerciseService
    {
        private readonly ExerciseLogRepository _exerciseLogRepository;
        private readonly Repository<Exercise> _exerciseRepository;
        private readonly HealthDietDbContext _context;

        public ExerciseService()
        {
            _context = new HealthDietDbContext();
            _exerciseLogRepository = new ExerciseLogRepository(_context);
            _exerciseRepository = new Repository<Exercise>(_context);
        }

        /// <summary>
        /// Add exercise log
        /// </summary>
        public bool AddExerciseLog(int userId, int exerciseId, DateTime exerciseDate, 
            int durationMinutes, string notes, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var exercise = _exerciseRepository.GetById(exerciseId);
                if (exercise == null)
                {
                    errorMessage = "Egzersiz bulunamadý";
                    return false;
                }

                // Calculate calories burned based on duration
                int caloriesBurned = (exercise.CaloriesPerHour * durationMinutes) / 60;

                var log = new ExerciseLog
                {
                    UserId = userId,
                    ExerciseId = exerciseId,
                    ExerciseDate = exerciseDate,
                    DurationMinutes = durationMinutes,
                    CaloriesBurned = caloriesBurned,
                    Notes = notes,
                    CreatedAt = DateTime.Now
                };

                _exerciseLogRepository.Add(log);
                _exerciseLogRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Egzersiz kaydý eklenirken hata oluþtu: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Get exercise logs by user
        /// </summary>
        public List<ExerciseLog> GetUserExerciseLogs(int userId)
        {
            return _exerciseLogRepository.GetByUserId(userId).ToList();
        }

        /// <summary>
        /// Get exercise logs by date range
        /// </summary>
        public List<ExerciseLog> GetExerciseLogsByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            return _exerciseLogRepository.GetByUserAndDateRange(userId, startDate, endDate).ToList();
        }

        /// <summary>
        /// Get today's calories burned
        /// </summary>
        public int GetTodayCaloriesBurned(int userId)
        {
            return _exerciseLogRepository.GetTodayCaloriesBurned(userId);
        }

        /// <summary>
        /// Delete exercise log
        /// </summary>
        public bool DeleteExerciseLog(int logId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                _exerciseLogRepository.Delete(logId);
                _exerciseLogRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Silme iþlemi baþarýsýz: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Get all exercises
        /// </summary>
        public List<Exercise> GetAllExercises()
        {
            return _exerciseRepository.Query().Where(e => e.IsActive).OrderBy(e => e.Name).ToList();
        }
    }
}
