using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Service for appointment management between patients and dietitians
    /// </summary>
    public class AppointmentService
    {
        private readonly AppointmentRepository _appointmentRepository;
        private readonly Repository<AvailableSlot> _slotRepository;
        private readonly NotificationRepository _notificationRepository;
        private readonly HealthDietDbContext _context;

        public AppointmentService()
        {
            _context = new HealthDietDbContext();
            _appointmentRepository = new AppointmentRepository(_context);
            _slotRepository = new Repository<AvailableSlot>(_context);
            _notificationRepository = new NotificationRepository(_context);
        }

        /// <summary>
        /// Patient requests a new appointment
        /// </summary>
        public bool RequestAppointment(int patientId, int dietitianId, DateTime appointmentDate, 
            int durationMinutes, string appointmentType, string notes, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // Check for conflicts
                if (_appointmentRepository.HasConflictingAppointment(dietitianId, appointmentDate, durationMinutes))
                {
                    errorMessage = "Bu zaman diliminde diyetisyenin baþka bir randevusu var";
                    return false;
                }

                var appointment = new Appointment
                {
                    PatientId = patientId,
                    DietitianId = dietitianId,
                    AppointmentDate = appointmentDate,
                    DurationMinutes = durationMinutes,
                    Status = "Pending",
                    AppointmentType = appointmentType,
                    Notes = notes,
                    CreatedAt = DateTime.Now
                };

                _appointmentRepository.Add(appointment);
                _appointmentRepository.SaveChanges();

                // Create notification for dietitian
                CreateNotification(
                    dietitianId,
                    patientId,
                    "AppointmentRequest",
                    "Yeni Randevu Talebi",
                    $"Yeni bir randevu talebi aldýnýz. Tarih: {appointmentDate:dd.MM.yyyy HH:mm}",
                    "Normal",
                    appointment.AppointmentId,
                    "Appointment"
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Randevu oluþturulurken hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Dietitian approves appointment request
        /// </summary>
        public bool ApproveAppointment(int appointmentId, string dietitianNotes, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var appointment = _appointmentRepository.GetById(appointmentId);
                if (appointment == null)
                {
                    errorMessage = "Randevu bulunamadý";
                    return false;
                }

                appointment.Status = "Confirmed";
                appointment.DietitianNotes = dietitianNotes;
                appointment.UpdatedAt = DateTime.Now;

                _appointmentRepository.SaveChanges();

                // Notify patient
                CreateNotification(
                    appointment.PatientId,
                    appointment.DietitianId,
                    "AppointmentConfirmed",
                    "Randevu Onaylandý",
                    $"Randevunuz onaylandý. Tarih: {appointment.AppointmentDate:dd.MM.yyyy HH:mm}",
                    "High",
                    appointmentId,
                    "Appointment"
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
        /// Dietitian rejects appointment request
        /// </summary>
        public bool RejectAppointment(int appointmentId, string reason, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var appointment = _appointmentRepository.GetById(appointmentId);
                if (appointment == null)
                {
                    errorMessage = "Randevu bulunamadý";
                    return false;
                }

                appointment.Status = "Rejected";
                appointment.DietitianNotes = reason;
                appointment.UpdatedAt = DateTime.Now;

                _appointmentRepository.SaveChanges();

                // Notify patient
                CreateNotification(
                    appointment.PatientId,
                    appointment.DietitianId,
                    "AppointmentRejected",
                    "Randevu Reddedildi",
                    $"Randevunuz reddedildi. Sebep: {reason}",
                    "Normal",
                    appointmentId,
                    "Appointment"
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Reddetme hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get appointments for user (patient or dietitian)
        /// </summary>
        public List<Appointment> GetUserAppointments(int userId, bool isDietitian)
        {
            if (isDietitian)
                return _appointmentRepository.GetByDietitianId(userId).ToList();
            else
                return _appointmentRepository.GetByPatientId(userId).ToList();
        }

        /// <summary>
        /// Get pending appointments for dietitian
        /// </summary>
        public List<Appointment> GetPendingAppointments(int dietitianId)
        {
            return _appointmentRepository.GetPendingAppointments(dietitianId).ToList();
        }

        /// <summary>
        /// Get upcoming confirmed appointments
        /// </summary>
        public List<Appointment> GetUpcomingAppointments(int userId, bool isDietitian)
        {
            return _appointmentRepository.GetUpcomingAppointments(userId, isDietitian).ToList();
        }

        /// <summary>
        /// Dietitian manages available time slots
        /// </summary>
        public bool AddAvailableSlot(int dietitianId, DayOfWeek dayOfWeek, TimeSpan startTime, 
            TimeSpan endTime, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var slot = new AvailableSlot
                {
                    DietitianId = dietitianId,
                    DayOfWeek = dayOfWeek,
                    StartTime = startTime,
                    EndTime = endTime,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _slotRepository.Add(slot);
                _slotRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Zaman dilimi eklenemedi: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get dietitian's available slots
        /// </summary>
        public List<AvailableSlot> GetDietitianSlots(int dietitianId)
        {
            return _slotRepository.Query()
                .Where(s => s.DietitianId == dietitianId && s.IsActive)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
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
