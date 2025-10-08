using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.DAL.Repositories
{
    /// <summary>
    /// Repository for Notification management
    /// </summary>
    public class NotificationRepository : Repository<Notification>
    {
        public NotificationRepository(HealthDietDbContext context) : base(context)
        {
        }

        public IEnumerable<Notification> GetByRecipientId(int userId)
        {
            return _dbSet.Where(n => n.RecipientUserId == userId)
                        .OrderByDescending(n => n.CreatedAt)
                        .ToList();
        }

        public IEnumerable<Notification> GetUnreadNotifications(int userId)
        {
            return _dbSet.Where(n => n.RecipientUserId == userId && !n.IsRead)
                        .OrderByDescending(n => n.CreatedAt)
                        .ToList();
        }

        public int GetUnreadCount(int userId)
        {
            return _dbSet.Count(n => n.RecipientUserId == userId && !n.IsRead);
        }

        public void MarkAsRead(int notificationId)
        {
            var notification = GetById(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                SaveChanges();
            }
        }

        public void MarkAllAsRead(int userId)
        {
            var unreadNotifications = _dbSet.Where(n => n.RecipientUserId == userId && !n.IsRead).ToList();
            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
            }
            SaveChanges();
        }
    }
}
