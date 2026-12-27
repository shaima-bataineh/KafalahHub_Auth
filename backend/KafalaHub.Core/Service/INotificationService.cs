using KafalaHub.Core.DTOs.Notifications;
using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{

    public interface INotificationService
    {
        Task CreateNotificationAsync(Notification notification);

        Task<List<NotificationDto>> GetNotificationsByUserIdAsync(int userId);
        Task CreatePaymentDueNotificationsAsync();
        Task CreatePaymentReminderNotificationsAsync();
        Task<int> GetUnreadCountAsync(int userId);
        Task MarkAsReadAsync(int notificationId, int userId);
        Task MarkAllAsReadAsync(int userId);

    }
}
