namespace CommunityHub.Application.API.Dtos
{
    public class AdvertisementNotificationDto
    {
        public long Id { get; set; }
        public long AdvertisementId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }
}