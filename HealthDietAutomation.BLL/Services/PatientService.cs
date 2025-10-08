using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    public class PatientService
    {
        private readonly HealthDietDbContext _context;
        private readonly UserRepository _userRepository;
        private readonly AuthService _authService;

        public PatientService()
        {
            _context = new HealthDietDbContext();
            _userRepository = new UserRepository(_context);
            _authService = new AuthService();
        }

        /// <summary>
        /// Create a new patient account (Dietitian only)
        /// </summary>
        public bool CreatePatient(
            int dietitianId,
            string name,
            string surname,
            DateTime dateOfBirth,
            decimal height,
            decimal weight,
            decimal? targetWeight,
            string healthInfo,
            string goals,
            string username,
            string password,
            out int patientId,
            out string errorMessage)
        {
            patientId = 0;
            errorMessage = string.Empty;

            try
            {
                // Validate dietitian role
                var dietitian = _userRepository.GetById(dietitianId);
                if (dietitian == null || dietitian.Role != "Dietitian")
                {
                    errorMessage = "Sadece diyetisyenler hasta oluþturabilir.";
                    return false;
                }

                // Check if username already exists
                var existingUser = _userRepository.GetByUsername(username);
                if (existingUser != null)
                {
                    errorMessage = "Bu kullanýcý adý zaten kullanýlýyor.";
                    return false;
                }

                // Create user account
                int userId;
                if (!_authService.RegisterPatient(username, password, $"{name} {surname}", out userId, out errorMessage))
                {
                    return false;
                }

                // Create patient profile
                var patient = new Patient
                {
                    UserId = userId,
                    Name = name,
                    Surname = surname,
                    DateOfBirth = dateOfBirth,
                    Height = height,
                    Weight = weight,
                    TargetWeight = targetWeight,
                    HealthInfo = healthInfo,
                    Goals = goals,
                    AssignedDietitianId = dietitianId,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                _context.Set<Patient>().Add(patient);
                _context.SaveChanges();

                patientId = patient.PatientId;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Hasta oluþturulurken hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get all patients assigned to a dietitian
        /// </summary>
        public List<Patient> GetDietitianPatients(int dietitianId)
        {
            return _context.Set<Patient>()
                .Where(p => p.AssignedDietitianId == dietitianId && p.IsActive)
                .OrderBy(p => p.Surname)
                .ThenBy(p => p.Name)
                .ToList();
        }

        /// <summary>
        /// Get patient by ID
        /// </summary>
        public Patient GetPatientById(int patientId)
        {
            return _context.Set<Patient>()
                .FirstOrDefault(p => p.PatientId == patientId);
        }

        /// <summary>
        /// Get patient by UserId
        /// </summary>
        public Patient GetPatientByUserId(int userId)
        {
            return _context.Set<Patient>()
                .FirstOrDefault(p => p.UserId == userId);
        }

        /// <summary>
        /// Update patient information
        /// </summary>
        public bool UpdatePatient(
            int patientId,
            string name,
            string surname,
            DateTime dateOfBirth,
            decimal height,
            decimal weight,
            decimal? targetWeight,
            string healthInfo,
            string goals,
            out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var patient = GetPatientById(patientId);
                if (patient == null)
                {
                    errorMessage = "Hasta bulunamadý.";
                    return false;
                }

                patient.Name = name;
                patient.Surname = surname;
                patient.DateOfBirth = dateOfBirth;
                patient.Height = height;
                patient.Weight = weight;
                patient.TargetWeight = targetWeight;
                patient.HealthInfo = healthInfo;
                patient.Goals = goals;
                patient.LastUpdatedDate = DateTime.Now;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Güncelleme hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Delete (deactivate) patient
        /// </summary>
        public bool DeletePatient(int patientId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var patient = GetPatientById(patientId);
                if (patient == null)
                {
                    errorMessage = "Hasta bulunamadý.";
                    return false;
                }

                patient.IsActive = false;
                patient.LastUpdatedDate = DateTime.Now;

                // Also deactivate user account
                var user = _userRepository.GetById(patient.UserId);
                if (user != null)
                {
                    user.IsActive = false;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Silme hatasý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Search patients by name
        /// </summary>
        public List<Patient> SearchPatients(int dietitianId, string searchTerm)
        {
            return _context.Set<Patient>()
                .Where(p => p.AssignedDietitianId == dietitianId && 
                           p.IsActive &&
                           (p.Name.Contains(searchTerm) || p.Surname.Contains(searchTerm)))
                .OrderBy(p => p.Surname)
                .ToList();
        }

        /// <summary>
        /// Get patient statistics
        /// </summary>
        public PatientStatistics GetPatientStatistics(int patientId)
        {
            var patient = GetPatientById(patientId);
            if (patient == null) return null;

            var stats = new PatientStatistics
            {
                PatientId = patientId,
                CurrentWeight = patient.Weight,
                TargetWeight = patient.TargetWeight ?? 0,
                WeightDifference = patient.TargetWeight.HasValue ? patient.Weight - patient.TargetWeight.Value : 0,
                BMI = patient.BMI,
                BMICategory = patient.BMICategory,
                Age = patient.Age
            };

            return stats;
        }
    }

    public class PatientStatistics
    {
        public int PatientId { get; set; }
        public decimal CurrentWeight { get; set; }
        public decimal TargetWeight { get; set; }
        public decimal WeightDifference { get; set; }
        public decimal BMI { get; set; }
        public string BMICategory { get; set; }
        public int Age { get; set; }
    }
}
