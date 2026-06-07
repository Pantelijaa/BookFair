namespace CommunityHub.Application.API.Dtos
{
    public class AdvertisementNotificationDto
    {
        //prenosi informacije o notifikacijama vezanim za oglase na ui
        public long Id { get; set; }
        public long AdvertisementId { get; set; }
        public long? SourceAdId { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public string CreatedAt { get; set; } = string.Empty;

        // Computed property za XAML DataTrigger — lakše nego null check u XAML-u
        public bool IsMatchingAdNotification => SourceAdId.HasValue;
    }
}