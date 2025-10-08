using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Meal tracking and management service
    /// </summary>
    public class MealService
    {
        private readonly MealRepository _mealRepository;
        private readonly Repository<Food> _foodRepository;
        private readonly HealthDietDbContext _context;

        public MealService()
        {
            _context = new HealthDietDbContext();
            _mealRepository = new MealRepository(_context);
            _foodRepository = new Repository<Food>(_context);
        }

        /// <summary>
        /// Add new meal entry
        /// </summary>
        public bool AddMeal(int userId, int foodId, DateTime mealDate, string mealType, 
            decimal quantity, string notes, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var food = _foodRepository.GetById(foodId);
                if (food == null)
                {
                    errorMessage = "Yiyecek bulunamadý";
                    return false;
                }

                // Calculate nutritional values based on quantity (per 100g)
                decimal factor = quantity / 100m;
                var meal = new Meal
                {
                    UserId = userId,
                    FoodId = foodId,
                    MealDate = mealDate,
                    MealType = mealType,
                    Quantity = quantity,
                    Unit = food.Unit,
                    TotalCalories = (int)(food.CaloriesPer100g * factor),
                    TotalProtein = food.ProteinPer100g * factor,
                    TotalFat = food.FatPer100g * factor,
                    TotalCarbs = food.CarbsPer100g * factor,
                    Notes = notes,
                    CreatedAt = DateTime.Now
                };

                _mealRepository.Add(meal);
                _mealRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Öðün eklenirken hata oluþtu: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Get all meals for user
        /// </summary>
        public List<Meal> GetUserMeals(int userId)
        {
            return _mealRepository.GetByUserId(userId).ToList();
        }

        /// <summary>
        /// Get today's meals
        /// </summary>
        public List<Meal> GetTodayMeals(int userId)
        {
            return _mealRepository.GetTodayMeals(userId).ToList();
        }

        /// <summary>
        /// Get meals by date range
        /// </summary>
        public List<Meal> GetMealsByDateRange(int userId, DateTime startDate, DateTime endDate)
        {
            return _mealRepository.GetByUserAndDateRange(userId, startDate, endDate).ToList();
        }

        /// <summary>
        /// Get today's total calories
        /// </summary>
        public int GetTodayCalories(int userId)
        {
            return _mealRepository.GetTodayCalories(userId);
        }

        /// <summary>
        /// Delete meal
        /// </summary>
        public bool DeleteMeal(int mealId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                _mealRepository.Delete(mealId);
                _mealRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Silme iþlemi baþarýsýz: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Get all foods
        /// </summary>
        public List<Food> GetAllFoods()
        {
            return _foodRepository.Query().Where(f => f.IsActive).OrderBy(f => f.Name).ToList();
        }

        /// <summary>
        /// Search foods
        /// </summary>
        public List<Food> SearchFoods(string searchText)
        {
            return _foodRepository.Query()
                .Where(f => f.IsActive && f.Name.Contains(searchText))
                .OrderBy(f => f.Name)
                .ToList();
        }
    }
}
