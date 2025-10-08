using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Meal repository with custom queries
    /// </summary>
    public class MealRepository : Repository<Meal>
    {
        public MealRepository(HealthDietDbContext context) : base(context)
        {
        }

        public IEnumerable<Meal> GetByUserId(int userId)
        {
            return _dbSet.Where(m => m.UserId == userId)
                        .OrderByDescending(m => m.MealDate)
                        .ToList();
        }

        public IEnumerable<Meal> GetByUserAndDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            return _dbSet.Where(m => m.UserId == userId && 
                                    m.MealDate >= startDate && 
                                    m.MealDate <= endDate)
                        .OrderByDescending(m => m.MealDate)
                        .ToList();
        }

        public IEnumerable<Meal> GetTodayMeals(int userId)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return _dbSet.Where(m => m.UserId == userId && 
                                    m.MealDate >= today && 
                                    m.MealDate < tomorrow)
                        .OrderBy(m => m.MealDate)
                        .ToList();
        }

        public int GetTodayCalories(int userId)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return _dbSet.Where(m => m.UserId == userId && 
                                    m.MealDate >= today && 
                                    m.MealDate < tomorrow)
                        .Sum(m => (int?)m.TotalCalories) ?? 0;
        }
    }
}
