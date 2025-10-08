using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Service for diet plan management
    /// </summary>
    public class DietPlanService
    {
        private readonly DietPlanRepository _dietPlanRepository;
        private readonly Repository<DietPlanMeal> _planMealRepository;
        private readonly Repository<PlanModificationRequest> _modificationRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly Repository<Food> _foodRepository;
        private readonly HealthDietDbContext _context;

        public DietPlanService()
        {
            _context = new HealthDietDbContext();
            _dietPlanRepository = new DietPlanRepository(_context);
            _planMealRepository = new Repository<DietPlanMeal>(_context);
            _modificationRepository = new Repository<PlanModificationRequest>(_context);
            _notificationRepository = new NotificationRepository(_context);
            _foodRepository = new Repository<Food>(_context);
        }

        /// <summary>
        /// Dietitian creates a new diet plan for patient
        /// </summary>
        public bool CreateDietPlan(int dietitianId, int patientId, string planName, DateTime startDate, 
            DateTime endDate, int targetCalories, string description, string goals, string restrictions, 
            out int planId, out string errorMessage)
        {
            errorMessage = string.Empty;
            planId = 0;

            try
            {
                var dietPlan = new DietPlan
                {
                    DietitianId = dietitianId,
                    PatientId = patientId,
                    PlanName = planName,
                    StartDate = startDate,
                    EndDate = endDate,
                    TargetCalories = targetCalories,
                    Description = description,
                    Goals = goals,
                    Restrictions = restrictions,
                    Status = "Active",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _dietPlanRepository.Add(dietPlan);
                _dietPlanRepository.SaveChanges();

                planId = dietPlan.PlanId;

                // Notify patient
                CreateNotification(
                    patientId,
                    dietitianId,
                    "DietPlanCreated",
                    "Yeni Diyet Planý",
                    $"Sizin için yeni bir diyet planý oluþturuldu: {planName}",
                    "High",
                    planId,
                    "DietPlan"
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Plan oluþturma hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Add meal to diet plan
        /// </summary>
        public bool AddMealToPlan(int planId, int dayOfWeek, string mealType, TimeSpan mealTime, 
            int foodId, decimal quantity, string notes, int displayOrder, out string errorMessage)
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

                // Calculate nutritional values
                decimal factor = quantity / 100m;
                var planMeal = new DietPlanMeal
                {
                    PlanId = planId,
                    DayOfWeek = dayOfWeek,
                    MealType = mealType,
                    MealTime = mealTime,
                    FoodId = foodId,
                    Quantity = quantity,
                    Unit = food.Unit,
                    Calories = (int)(food.CaloriesPer100g * factor),
                    Protein = food.ProteinPer100g * factor,
                    Fat = food.FatPer100g * factor,
                    Carbs = food.CarbsPer100g * factor,
                    Notes = notes,
                    DisplayOrder = displayOrder
                };

                _planMealRepository.Add(planMeal);
                _planMealRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Öðün eklenemedi: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get active diet plan for patient
        /// </summary>
        public DietPlan GetActivePlanForPatient(int patientId)
        {
            return _dietPlanRepository.GetActivePlanForPatient(patientId);
        }

        /// <summary>
        /// Get all plans for patient
        /// </summary>
        public List<DietPlan> GetPatientPlans(int patientId)
        {
            return _dietPlanRepository.GetByPatientId(patientId).ToList();
        }

        /// <summary>
        /// Get all plans created by dietitian
        /// </summary>
        public List<DietPlan> GetDietitianPlans(int dietitianId)
        {
            return _dietPlanRepository.GetByDietitianId(dietitianId).ToList();
        }

        /// <summary>
        /// Get meals for a specific plan
        /// </summary>
        public List<DietPlanMeal> GetPlanMeals(int planId)
        {
            return _planMealRepository.Query()
                .Where(pm => pm.PlanId == planId)
                .OrderBy(pm => pm.DayOfWeek)
                .ThenBy(pm => pm.MealTime)
                .ThenBy(pm => pm.DisplayOrder)
                .ToList();
        }

        /// <summary>
        /// Patient requests modification to diet plan
        /// </summary>
        public bool RequestModification(int patientId, int planId, int? planMealId, string requestType, 
            string reason, string suggestedChange, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var plan = _dietPlanRepository.GetById(planId);
                if (plan == null)
                {
                    errorMessage = "Plan bulunamadý";
                    return false;
                }

                var request = new PlanModificationRequest
                {
                    PatientId = patientId,
                    DietitianId = plan.DietitianId,
                    PlanId = planId,
                    PlanMealId = planMealId,
                    RequestType = requestType,
                    Reason = reason,
                    SuggestedChange = suggestedChange,
                    Status = "Pending",
                    RequestDate = DateTime.Now
                };

                _modificationRepository.Add(request);
                _modificationRepository.SaveChanges();

                // Notify dietitian
                CreateNotification(
                    plan.DietitianId,
                    patientId,
                    "PlanModificationRequest",
                    "Plan Deðiþiklik Talebi",
                    $"Hastanýz diet planýnda deðiþiklik talep etti: {reason}",
                    "Normal",
                    request.RequestId,
                    "PlanModificationRequest"
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Talep oluþturulamadý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Dietitian approves modification request
        /// </summary>
        public bool ApproveModification(int requestId, string response, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var request = _modificationRepository.GetById(requestId);
                if (request == null)
                {
                    errorMessage = "Talep bulunamadý";
                    return false;
                }

                request.Status = "Approved";
                request.DietitianResponse = response;
                request.ResponseDate = DateTime.Now;

                _modificationRepository.SaveChanges();

                // Notify patient
                CreateNotification(
                    request.PatientId,
                    request.DietitianId,
                    "ModificationApproved",
                    "Deðiþiklik Onaylandý",
                    $"Plan deðiþiklik talebiniz onaylandý: {response}",
                    "Normal",
                    requestId,
                    "PlanModificationRequest"
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Onaylama hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get pending modification requests for dietitian
        /// </summary>
        public List<PlanModificationRequest> GetPendingModifications(int dietitianId)
        {
            return _modificationRepository.Query()
                .Where(r => r.DietitianId == dietitianId && r.Status == "Pending")
                .OrderByDescending(r => r.RequestDate)
                .ToList();
        }

        /// <summary>
        /// Create notification
        /// </summary>
        private void CreateNotification(int recipientId, int senderId, string type, string title, 
            string message, string priority, int? relatedEntityId, string relatedEntityType)
        {
            var notification = new Notification
            {
                RecipientUserId = recipientId,
                SenderUserId = senderId,
                Type = type,
                Title = title,
                Message = message,
                Priority = priority,
                IsRead = false,
                Status = "Pending",
                RelatedEntityId = relatedEntityId,
                RelatedEntityType = relatedEntityType,
                CreatedAt = DateTime.Now
            };

            _notificationRepository.Add(notification);
            _notificationRepository.SaveChanges();
        }
    }
}
