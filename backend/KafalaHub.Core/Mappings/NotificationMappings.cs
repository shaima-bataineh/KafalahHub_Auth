using KafalaHub.Core.DTOs.Notifications;
using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Mappings
{
    public static class NotificationMappings
    {
        public static NotificationDto ToDto(this Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                Title = notification.Title,
                Message = notification.Message,
                Link = notification.Link,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt
            };
        }
    }
}
