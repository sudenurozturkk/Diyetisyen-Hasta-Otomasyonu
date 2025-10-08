using System;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// User repository with custom methods
    /// </summary>
    public class UserRepository : Repository<User>
    {
        public UserRepository(HealthDietDbContext context) : base(context)
        {
        }

        public User GetByUsername(string username)
        {
            return _dbSet.FirstOrDefault(u => u.Username == username);
        }

        public bool UsernameExists(string username)
        {
            return _dbSet.Any(u => u.Username == username);
        }

        public User Authenticate(string username, string passwordHash)
        {
            return _dbSet.FirstOrDefault(u => 
                u.Username == username && 
                u.PasswordHash == passwordHash && 
                u.IsActive);
        }

        public void UpdateLastLogin(int userId)
        {
            var user = GetById(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.Now;
                SaveChanges();
            }
        }
    }
}
