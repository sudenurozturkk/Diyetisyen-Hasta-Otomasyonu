using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Repository for Appointment management
    /// </summary>
    public class AppointmentRepository : Repository<Appointment>
    {
        public AppointmentRepository(HealthDietDbContext context) : base(context)
        {
        }

        public IEnumerable<Appointment> GetByPatientId(int patientId)
        {
            return _dbSet.Where(a => a.PatientId == patientId)
                        .OrderByDescending(a => a.AppointmentDate)
                        .ToList();
        }

        public IEnumerable<Appointment> GetByDietitianId(int dietitianId)
        {
            return _dbSet.Where(a => a.DietitianId == dietitianId)
                        .OrderByDescending(a => a.AppointmentDate)
                        .ToList();
        }

        public IEnumerable<Appointment> GetPendingAppointments(int dietitianId)
        {
            return _dbSet.Where(a => a.DietitianId == dietitianId && a.Status == "Pending")
                        .OrderBy(a => a.AppointmentDate)
                        .ToList();
        }

        public IEnumerable<Appointment> GetUpcomingAppointments(int userId, bool isDietitian)
        {
            var today = DateTime.Today;
            if (isDietitian)
            {
                return _dbSet.Where(a => a.DietitianId == userId && 
                                        a.AppointmentDate >= today &&
                                        a.Status == "Confirmed")
                            .OrderBy(a => a.AppointmentDate)
                            .ToList();
            }
            else
            {
                return _dbSet.Where(a => a.PatientId == userId && 
                                        a.AppointmentDate >= today &&
                                        a.Status == "Confirmed")
                            .OrderBy(a => a.AppointmentDate)
                            .ToList();
            }
        }

        public bool HasConflictingAppointment(int dietitianId, DateTime appointmentDate, int durationMinutes)
        {
            var endTime = appointmentDate.AddMinutes(durationMinutes);
            return _dbSet.Any(a => a.DietitianId == dietitianId &&
                                  a.Status != "Cancelled" &&
                                  a.Status != "Rejected" &&
                                  ((a.AppointmentDate >= appointmentDate && a.AppointmentDate < endTime) ||
                                   (a.AppointmentDate.AddMinutes(a.DurationMinutes) > appointmentDate && 
                                    a.AppointmentDate < appointmentDate)));
        }
    }
}
