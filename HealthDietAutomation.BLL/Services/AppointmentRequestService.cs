using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    public class AppointmentRequestService
    {
        private readonly HealthDietDbContext _context;
        private readonly NotificationService _notificationService;

        public AppointmentRequestService()
        {
            _context = new HealthDietDbContext();
            _notificationService = new NotificationService();
        }

        /// <summary>
        /// Guest creates appointment request (no login required)
        /// </summary>
        public bool CreateRequest(
            string name,
            string surname,
            string phone,
            DateTime requestedDate,
            out int requestId,
            out string errorMessage)
        {
            requestId = 0;
            errorMessage = string.Empty;

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(name))
                {
                    errorMessage = "Lütfen adýnýzý girin.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(surname))
                {
                    errorMessage = "Lütfen soyadýnýzý girin.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
                {
                    errorMessage = "Lütfen geçerli bir telefon numarasý girin.";
                    return false;
                }

                if (requestedDate < DateTime.Now)
                {
                    errorMessage = "Randevu tarihi geçmiþ bir tarih olamaz.";
                    return false;
                }

                var request = new AppointmentRequest
                {
                    Name = name.Trim(),
                    Surname = surname.Trim(),
                    Phone = phone.Trim(),
                    RequestedDate = requestedDate,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                _context.Set<AppointmentRequest>().Add(request);
                _context.SaveChanges();

                requestId = request.RequestId;

                // Notify all doctors
                var doctors = _context.Users.Where(u => u.Role == "Dietitian" && u.IsActive).ToList();
                foreach (var doctor in doctors)
                {
                    _notificationService.CreateNotification(
                        doctor.UserId,
                        null,
                        "AppointmentRequest",
                        "Yeni Randevu Talebi",
                        $"{request.FullName} adlý kiþiden yeni randevu talebi geldi.",
                        "AppointmentRequest",
                        requestId,
                        out string notifError
                    );
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Randevu talebi oluþturulurken hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get all pending appointment requests
        /// </summary>
        public List<AppointmentRequest> GetPendingRequests()
        {
            return _context.Set<AppointmentRequest>()
                .Where(r => r.Status == "Pending")
                .OrderBy(r => r.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Get all appointment requests for a doctor
        /// </summary>
        public List<AppointmentRequest> GetDoctorRequests(int doctorId)
        {
            return _context.Set<AppointmentRequest>()
                .Where(r => r.DoctorId == doctorId || r.DoctorId == null)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        /// <summary>
        /// Approve appointment request
        /// </summary>
        public bool ApproveRequest(int requestId, int doctorId, string notes, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var request = _context.Set<AppointmentRequest>().Find(requestId);
                if (request == null)
                {
                    errorMessage = "Randevu talebi bulunamadý.";
                    return false;
                }

                request.Status = "Approved";
                request.DoctorId = doctorId;
                request.DoctorNotes = notes;
                request.ResponseDate = DateTime.Now;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Onaylama hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Deny appointment request
        /// </summary>
        public bool DenyRequest(int requestId, int doctorId, string reason, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var request = _context.Set<AppointmentRequest>().Find(requestId);
                if (request == null)
                {
                    errorMessage = "Randevu talebi bulunamadý.";
                    return false;
                }

                request.Status = "Denied";
                request.DoctorId = doctorId;
                request.DoctorNotes = reason;
                request.ResponseDate = DateTime.Now;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Reddetme hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Link request to created patient account
        /// </summary>
        public bool LinkToPatient(int requestId, int patientId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var request = _context.Set<AppointmentRequest>().Find(requestId);
                if (request == null)
                {
                    errorMessage = "Randevu talebi bulunamadý.";
                    return false;
                }

                request.PatientId = patientId;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Baðlama hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get request by ID
        /// </summary>
        public AppointmentRequest GetRequestById(int requestId)
        {
            return _context.Set<AppointmentRequest>().Find(requestId);
        }
    }
}
