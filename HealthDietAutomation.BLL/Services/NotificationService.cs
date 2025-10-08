using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.DAL.Repositories;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    /// <summary>
    /// Service for notification management
    /// </summary>
    public class NotificationService
    {
        private readonly NotificationRepository _notificationRepository;
        private readonly HealthDietDbContext _context;

        public NotificationService()
        {
            _context = new HealthDietDbContext();
            _notificationRepository = new NotificationRepository(_context);
        }

        /// <summary>
        /// Get all notifications for user
        /// </summary>
        public List<Notification> GetUserNotifications(int userId)
        {
            return _notificationRepository.GetByRecipientId(userId).ToList();
        }

        /// <summary>
        /// Get unread notifications
        /// </summary>
        public List<Notification> GetUnreadNotifications(int userId)
        {
            return _notificationRepository.GetUnreadNotifications(userId).ToList();
        }

        /// <summary>
        /// Get unread count
        /// </summary>
        public int GetUnreadCount(int userId)
        {
            return _notificationRepository.GetUnreadCount(userId);
        }

        /// <summary>
        /// Mark notification as read
        /// </summary>
        public void MarkAsRead(int notificationId)
        {
            _notificationRepository.MarkAsRead(notificationId);
        }

        /// <summary>
        /// Mark all as read
        /// </summary>
        public void MarkAllAsRead(int userId)
        {
            _notificationRepository.MarkAllAsRead(userId);
        }

        /// <summary>
        /// Create new notification
        /// </summary>
        public bool CreateNotification(int recipientId, int? senderId, string type, string title, 
            string message, string priority, int? relatedEntityId, string relatedEntityType, 
            out string errorMessage)
        {
            errorMessage = string.Empty;

            try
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
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Bildirim oluþturulamadý: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Delete notification
        /// </summary>
        public bool DeleteNotification(int notificationId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                _notificationRepository.Delete(notificationId);
                _notificationRepository.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Silme hatasý: {ex.Message}";
                return false;
            }
        }
    }
}
