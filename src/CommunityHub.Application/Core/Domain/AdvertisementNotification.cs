namespace CommunityHub.Application.Core.Domain
{
    public class AdvertisementNotification
    {
        public long Id { get; }
        public long ResidentId { get; }
        public long AdvertisementId { get; }
        public string Message { get; }
        public bool IsRead { get; private set; } //jedino polje koje se menja nakon kreiranja notifikacije
        public DateTime CreatedAt { get; }

        public AdvertisementNotification(long id, long residentId, long advertisementId,
                                         string message, bool isRead, DateTime createdAt)
        {
            Id = id;
            ResidentId = residentId;
            AdvertisementId = advertisementId;
            Message = message;
            IsRead = isRead;
            CreatedAt = createdAt;
        }

        public void MarkRead() => IsRead = true;
    }
}