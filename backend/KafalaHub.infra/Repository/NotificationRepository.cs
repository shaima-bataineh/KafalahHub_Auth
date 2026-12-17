using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;


namespace KafalaHub.infra.Repository
{
    public class NotificationRepository(AppDbContext context) : INotificationRepository
    {
        public async Task AddAsync(Notification notification)
        {
            await context.Notifications.AddAsync(notification);
        }
        public async Task<bool> ExistsPaymentDueNotificationAsync(int sponsorshipId, DateTime dueDate)
        {
            return await context.Notifications.AnyAsync(n =>
                n.SponsorshipId == sponsorshipId &&n.DueDate == dueDate &&n.Title == "Payment Due");
        }
        public async Task<List<Notification>> GetNotificationsByUserIdAsync(int userId)
        {
            return await context.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
        }
        public async Task<bool> ExistsPaymentReminderNotificationAsync(int sponsorshipId, DateTime dueDate)
        {
            return await context.Notifications.AnyAsync(n => n.SponsorshipId == sponsorshipId &&n.DueDate == dueDate &&n.Title == "Payment Reminder");
        }
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
        }
        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
