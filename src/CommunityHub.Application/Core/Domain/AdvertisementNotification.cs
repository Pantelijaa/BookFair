namespace CommunityHub.Application.Core.Domain
{
    public class AdvertisementNotification
    {
        public long Id { get; }
        public long ResidentId { get; }
        public long AdvertisementId { get; }
        public long? SourceAdId { get; }
        public string Message { get; }
        public bool IsRead { get; private set; } //jedino polje koje se menja nakon kreiranja notifikacije
        public DateTime CreatedAt { get; }

        //notifikacija za rezervaciju termina
        public AdvertisementNotification(long id, long residentId, long advertisementId,
                                         string message, bool isRead, DateTime createdAt)
        {
            Id = id;
            ResidentId = residentId;
            AdvertisementId = advertisementId;
            SourceAdId = null;
            Message = message;
            IsRead = isRead;
            CreatedAt = createdAt;
        }

        // (2.6) notifikacije gdje mi treba i sourceAdId da bih znao koji oglas je izazvao notifikaciju
        public AdvertisementNotification(long id, long residentId, long advertisementId,
                                         long sourceAdId,
                                         string message, bool isRead, DateTime createdAt)
        {
            Id = id;
            ResidentId = residentId;
            AdvertisementId = advertisementId;
            SourceAdId = sourceAdId;
            Message = message;
            IsRead = isRead;
            CreatedAt = createdAt;
        }

        public void MarkRead() => IsRead = true;
    }
}