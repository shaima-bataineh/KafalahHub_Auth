using KafalaHub.Core.DTOs.Notifications;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class NotificationService(INotificationRepository notificationRepository, ISponsorshipRepository sponsorshipRepository) : INotificationService
    {
        public async Task CreateNotificationAsync(Notification notification)
        {
            await notificationRepository.AddAsync(notification);
            await notificationRepository.SaveChangesAsync();
        }

        public async Task<List<NotificationDto>> GetNotificationsByUserIdAsync(int userId)
        {
            var notifications = await notificationRepository.GetNotificationsByUserIdAsync(userId);

            return notifications.Select(n => n.ToDto()).ToList();
        }
        public async Task CreatePaymentDueNotificationsAsync()
        {
            var sponsorships = await sponsorshipRepository.GetDueSponsorshipsAsync(DateTime.UtcNow);

            foreach (var sponsorship in sponsorships)
            {
                var dueDate = sponsorship.NextDueDate!.Value;

                var notificationExists =
                    await notificationRepository.ExistsPaymentDueNotificationAsync(
                        sponsorship.Id,
                        dueDate
                    );

                if (notificationExists)
                    continue;

                await notificationRepository.AddAsync(new Notification
                {
                    UserId = sponsorship.SponsorId,
                    SponsorshipId = sponsorship.Id,
                    DueDate = dueDate,
                    Title = "Payment Due",
                    Message = $"Your sponsorship payment of {sponsorship.MonthlyAmount} is due.",
                    IsRead = false
                });
            }

            await notificationRepository.SaveChangesAsync();
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await notificationRepository.GetUnreadCountAsync(userId);
        }
    }
}
