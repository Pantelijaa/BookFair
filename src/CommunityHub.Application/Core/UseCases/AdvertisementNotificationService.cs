using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Core.UseCases
{
    public class AdvertisementNotificationService : IAdvertisementNotificationService
    {
        private readonly IAdvertisementNotificationRepository _repo;

        public AdvertisementNotificationService(IAdvertisementNotificationRepository repo)
        {
            _repo = repo;
        }

        public List<AdvertisementNotificationDto> GetUnread(long residentId)
        {
            return _repo.GetUnreadByResident(residentId)
                .Select(n => new AdvertisementNotificationDto
                {
                    Id = n.Id,
                    AdvertisementId = n.AdvertisementId,
                    SourceAdId = n.SourceAdId,  
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt.ToString("dd.MM.yyyy. HH:mm")
                })
                .ToList();
        }

        public void MarkAsRead(long notificationId)
        {
            _repo.MarkAsRead(notificationId);
        }

        public int GetUnreadCount(long residentId)
        {
            return _repo.GetUnreadCount(residentId);
        }
    }
}