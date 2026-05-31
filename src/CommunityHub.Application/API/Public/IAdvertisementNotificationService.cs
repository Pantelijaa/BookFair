using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IAdvertisementNotificationService
    {
        List<AdvertisementNotificationDto> GetUnread(long residentId);
        void MarkAsRead(long notificationId);
        int GetUnreadCount(long residentId);
    }
}