using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IAdvertisementNotificationRepository
    {
        void Insert(AdvertisementNotification notification);
        List<AdvertisementNotification> GetUnreadByResident(long residentId);
        void MarkAsRead(long notificationId);
        int GetUnreadCount(long residentId); //za prikaz broja nepročitanih notifikacija na UI
    }
}