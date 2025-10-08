using System;
using System.Security.Cryptography;
using System.Text;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Authentication and user management service
    /// </summary>
    public class AuthService
    {
        private readonly UserRepository _userRepository;

        public AuthService()
        {
            var context = new HealthDietDbContext();
            _userRepository = new UserRepository(context);
        }

        /// <summary>
        /// Hash password using SHA256
        /// </summary>
        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Register new user
        /// </summary>
        public bool Register(string username, string password, string fullName, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                {
                    errorMessage = "Kullanýcý adý en az 3 karakter olmalýdýr";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                {
                    errorMessage = "Þifre en az 6 karakter olmalýdýr";
                    return false;
                }

                // Check if username exists
                if (_userRepository.UsernameExists(username))
                {
                    errorMessage = "Bu kullanýcý adý zaten kullanýlýyor";
                    return false;
                }

                // Create user
                var user = new User
                {
                    Username = username,
                    PasswordHash = HashPassword(password),
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _userRepository.Add(user);
                _userRepository.SaveChanges();

                // Create user profile
                var profile = new UserProfile
                {
                    UserId = user.UserId,
                    FullName = fullName,
                    Age = 0,
                    Gender = "Belirtilmedi",
                    Height = 170,
                    Weight = 70,
                    UpdatedAt = DateTime.Now
                };

                var profileRepo = new Repository<UserProfile>(new HealthDietDbContext());
                profileRepo.Add(profile);
                profileRepo.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Kayýt sýrasýnda hata oluþtu: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Register new patient (called by PatientService)
        /// </summary>
        public bool RegisterPatient(string username, string password, string fullName, out int userId, out string errorMessage)
        {
            errorMessage = string.Empty;
            userId = 0;

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                {
                    errorMessage = "Kullanýcý adý en az 3 karakter olmalýdýr";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                {
                    errorMessage = "Þifre en az 6 karakter olmalýdýr";
                    return false;
                }

                // Check if username exists
                if (_userRepository.UsernameExists(username))
                {
                    errorMessage = "Bu kullanýcý adý zaten kullanýlýyor";
                    return false;
                }

                // Create user with Patient role
                var user = new User
                {
                    Username = username,
                    PasswordHash = HashPassword(password),
                    Role = "Patient",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _userRepository.Add(user);
                _userRepository.SaveChanges();

                userId = user.UserId;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Hasta kaydý sýrasýnda hata oluþtu: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Login user
        /// </summary>
        public User Login(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    errorMessage = "Kullanýcý adý ve þifre boþ olamaz";
                    return null;
                }

                string passwordHash = HashPassword(password);
                var user = _userRepository.Authenticate(username, passwordHash);

                if (user == null)
                {
                    errorMessage = "Kullanýcý adý veya þifre hatalý";
                    return null;
                }

                _userRepository.UpdateLastLogin(user.UserId);
                return user;
            }
            catch (Exception ex)
            {
                errorMessage = "Giriþ sýrasýnda hata oluþtu: " + ex.Message;
                return null;
            }
        }
    }
}
