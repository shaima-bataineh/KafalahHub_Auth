using Hangfire;
using KafalaHub.Core.DTOs.Notifications;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using Microsoft.Extensions.Logging;

namespace KafalaHub.infra.Service
{
    public class NotificationService(
     INotificationRepository notificationRepository, ISponsorshipRepository sponsorshipRepository, IEmailService emailService, ILogger<NotificationService> logger) : INotificationService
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
            var jordanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

            var todayInJordan = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                jordanTimeZone
            );

            var sponsorships = await sponsorshipRepository.GetSponsorshipsDueOnAsync(todayInJordan);

            foreach (var sponsorship in sponsorships)
            {
                var dueDate = sponsorship.NextDueDate!.Value;

                var notificationExists = await notificationRepository
                    .ExistsPaymentDueNotificationAsync(sponsorship.Id, dueDate);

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

                await notificationRepository.SaveChangesAsync();


                var emailBody = $@"
            <h2>Payment Due</h2>
            <p>Hello {sponsorship.Sponsor.FullName},</p>
            <p>Your sponsorship payment of {sponsorship.MonthlyAmount} is due.</p>
            <p>Please complete your payment as soon as possible.</p>
            <p>Thank you for supporting our mission.</p>";


                BackgroundJob.Schedule<IEmailService>(
       service => service.SendEmailAsync(
           sponsorship.Sponsor.Email,
           "Payment Due",
           emailBody
       ),
       TimeSpan.FromSeconds(sponsorships.IndexOf(sponsorship) * 11)
   );
            }
        }

        public async Task CreatePaymentReminderNotificationsAsync()
        {
            var jordanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

            var reminderDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, jordanTimeZone).Date.AddDays(3);

            var sponsorships = await sponsorshipRepository.GetSponsorshipsDueOnAsync(reminderDate);

            foreach (var sponsorship in sponsorships)
            {
                var dueDate = sponsorship.NextDueDate!.Value;

                var notificationExists = await notificationRepository.ExistsPaymentReminderNotificationAsync(sponsorship.Id, dueDate);

                if (notificationExists)
                    continue;

                await notificationRepository.AddAsync(new Notification
                {
                    UserId = sponsorship.SponsorId,
                    SponsorshipId = sponsorship.Id,
                    DueDate = dueDate,
                    Title = "Payment Reminder",
                    Message = $"Your sponsorship payment of {sponsorship.MonthlyAmount} is due in 3 days.",
                    IsRead = false
                });

                await notificationRepository.SaveChangesAsync();

                var emailBody = $@"
            <h2>Upcoming Sponsorship Payment</h2>
            <p>Hello {sponsorship.Sponsor.FullName},</p>
            <p>Your sponsorship payment of {sponsorship.MonthlyAmount} is due in 3 days.</p>
            <p>Please make sure to complete your payment on time.</p>
            <p>Thank you for supporting our mission.</p>";


                BackgroundJob.Schedule<IEmailService>(service => service.SendEmailAsync(sponsorship.Sponsor.Email, "Upcoming Sponsorship Payment", emailBody),
                TimeSpan.FromSeconds(sponsorships.IndexOf(sponsorship) * 11)

                );
            }
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await notificationRepository.GetUnreadCountAsync(userId);
        }
        public async Task MarkAsReadAsync(int notificationId, int userId)
        {
            var found = await notificationRepository.MarkAsReadAsync(notificationId, userId);

            if (!found)
                throw new NotFoundException($"Notification {notificationId} was not found.");
        }

        public async Task MarkAllAsReadAsync(int userId)
        {
            await notificationRepository.MarkAllAsReadAsync(userId);
        }
    }
}
