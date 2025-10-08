using System;
using System.Collections.Generic;
using System.Linq;
using HealthDietAutomation.DAL;
using HealthDietAutomation.Models.Entities;

namespace HealthDietAutomation.BLL.Services
{
    public class MessageService
    {
        private readonly HealthDietDbContext _context;
        private readonly NotificationService _notificationService;

        public MessageService()
        {
            _context = new HealthDietDbContext();
            _notificationService = new NotificationService();
        }

        /// <summary>
        /// Send message from dietitian to patient or vice versa
        /// </summary>
        public bool SendMessage(int fromUserId, int toUserId, string messageText, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                if (string.IsNullOrWhiteSpace(messageText))
                {
                    errorMessage = "Mesaj boþ olamaz.";
                    return false;
                }

                var message = new Message
                {
                    FromUserId = fromUserId,
                    ToUserId = toUserId,
                    MessageText = messageText,
                    SentDate = DateTime.Now,
                    IsSeen = false
                };

                _context.Set<Message>().Add(message);
                _context.SaveChanges();

                // Create notification
                var sender = _context.Users.Find(fromUserId);
                _notificationService.CreateNotification(
                    toUserId,
                    fromUserId,
                    "Message",
                    "Yeni Mesaj",
                    $"{sender?.Username} size bir mesaj gönderdi.",
                    "Message",
                    message.MessageId,
                    out string notifError
                );

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Mesaj gönderilirken hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Get all messages for a user
        /// </summary>
        public List<Message> GetUserMessages(int userId)
        {
            return _context.Set<Message>()
                .Where(m => m.FromUserId == userId || m.ToUserId == userId)
                .OrderByDescending(m => m.SentDate)
                .ToList();
        }

        /// <summary>
        /// Get conversation between two users
        /// </summary>
        public List<Message> GetConversation(int userId1, int userId2)
        {
            return _context.Set<Message>()
                .Where(m => (m.FromUserId == userId1 && m.ToUserId == userId2) ||
                           (m.FromUserId == userId2 && m.ToUserId == userId1))
                .OrderBy(m => m.SentDate)
                .ToList();
        }

        /// <summary>
        /// Get unread messages count
        /// </summary>
        public int GetUnreadCount(int userId)
        {
            return _context.Set<Message>()
                .Count(m => m.ToUserId == userId && !m.IsSeen);
        }

        /// <summary>
        /// Mark message as read
        /// </summary>
        public bool MarkAsRead(int messageId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var message = _context.Set<Message>().Find(messageId);
                if (message == null)
                {
                    errorMessage = "Mesaj bulunamadý.";
                    return false;
                }

                message.IsSeen = true;
                message.SeenDate = DateTime.Now;
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Mark all messages from a user as read
        /// </summary>
        public bool MarkAllAsRead(int userId, int fromUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var messages = _context.Set<Message>()
                    .Where(m => m.ToUserId == userId && m.FromUserId == fromUserId && !m.IsSeen)
                    .ToList();

                foreach (var message in messages)
                {
                    message.IsSeen = true;
                    message.SeenDate = DateTime.Now;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Hata: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Delete message
        /// </summary>
        public bool DeleteMessage(int messageId, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var message = _context.Set<Message>().Find(messageId);
                if (message == null)
                {
                    errorMessage = "Mesaj bulunamadý.";
                    return false;
                }

                _context.Set<Message>().Remove(message);
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Hata: {ex.Message}";
                return false;
            }
        }
    }
}
