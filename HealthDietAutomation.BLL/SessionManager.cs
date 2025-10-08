using System;

namespace HealthDietAutomation.BLL
{
    /// <summary>
    /// Session manager to store current logged-in user with role-based helpers
    /// </summary>
    public static class SessionManager
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentUserRole { get; set; }
        public static bool IsLoggedIn => CurrentUserId > 0;

        public static void Login(int userId, string username, string role)
        {
            CurrentUserId = userId;
            CurrentUsername = username;
            CurrentUserRole = role;
        }

        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUsername = null;
            CurrentUserRole = null;
        }

        /// <summary>
        /// Check if current user is admin
        /// </summary>
        public static bool IsAdmin()
        {
            return CurrentUserRole?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
        }

        /// <summary>
        /// Check if current user is dietitian
        /// </summary>
        public static bool IsDietitian()
        {
            return CurrentUserRole?.Equals("Dietitian", StringComparison.OrdinalIgnoreCase) == true;
        }

        /// <summary>
        /// Check if current user is patient
        /// </summary>
        public static bool IsPatient()
        {
            return CurrentUserRole?.Equals("Patient", StringComparison.OrdinalIgnoreCase) == true;
        }

        /// <summary>
        /// Get localized role name
        /// </summary>
        public static string GetLocalizedRole()
        {
            switch (CurrentUserRole?.ToLower())
            {
                case "admin":
                    return "Yönetici";
                case "dietitian":
                    return "Diyetisyen";
                case "patient":
                    return "Hasta";
                default:
                    return "Bilinmiyor";
            }
        }
    }
}
