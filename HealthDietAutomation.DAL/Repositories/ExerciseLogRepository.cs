using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Exercise log repository with custom queries
    /// </summary>
    public class ExerciseLogRepository : Repository<ExerciseLog>
    {
        public ExerciseLogRepository(HealthDietDbContext context) : base(context)
        {
        }

        public IEnumerable<ExerciseLog> GetByUserId(int userId)
        {
            return _dbSet.Where(e => e.UserId == userId)
                        .OrderByDescending(e => e.ExerciseDate)
                        .ToList();
        }

        public IEnumerable<ExerciseLog> GetByUserAndDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            return _dbSet.Where(e => e.UserId == userId && 
                                    e.ExerciseDate >= startDate && 
                                    e.ExerciseDate <= endDate)
                        .OrderByDescending(e => e.ExerciseDate)
                        .ToList();
        }

        public int GetTodayCaloriesBurned(int userId)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return _dbSet.Where(e => e.UserId == userId && 
                                    e.ExerciseDate >= today && 
                                    e.ExerciseDate < tomorrow)
                        .Sum(e => (int?)e.CaloriesBurned) ?? 0;
        }
    }
}
