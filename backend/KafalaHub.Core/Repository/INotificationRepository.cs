using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<bool> ExistsPaymentDueNotificationAsync(int sponsorshipId, DateTime dueDate);
        Task<List<Notification>> GetNotificationsByUserIdAsync(int userId);
        Task<bool> ExistsPaymentReminderNotificationAsync(int sponsorshipId, DateTime dueDate);
        Task<int> GetUnreadCountAsync(int userId);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
        Task MarkAllAsReadAsync(int userId);
        Task SaveChangesAsync();
    }
}
