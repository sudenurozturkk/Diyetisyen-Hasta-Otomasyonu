using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Repository for DietPlan management
    /// </summary>
    public class DietPlanRepository : Repository<DietPlan>
    {
        public DietPlanRepository(HealthDietDbContext context) : base(context)
        {
        }

        public IEnumerable<DietPlan> GetByPatientId(int patientId)
        {
            return _dbSet.Where(dp => dp.PatientId == patientId)
                        .OrderByDescending(dp => dp.CreatedAt)
                        .ToList();
        }

        public IEnumerable<DietPlan> GetByDietitianId(int dietitianId)
        {
            return _dbSet.Where(dp => dp.DietitianId == dietitianId)
                        .OrderByDescending(dp => dp.CreatedAt)
                        .ToList();
        }

        public DietPlan GetActivePlanForPatient(int patientId)
        {
            var today = DateTime.Today;
            return _dbSet.FirstOrDefault(dp => dp.PatientId == patientId &&
                                              dp.IsActive &&
                                              dp.StartDate <= today &&
                                              dp.EndDate >= today);
        }

        public IEnumerable<DietPlan> GetActivePlans(int dietitianId)
        {
            return _dbSet.Where(dp => dp.DietitianId == dietitianId && dp.IsActive)
                        .OrderBy(dp => dp.Patient.Profile.FullName)
                        .ToList();
        }
    }
}
