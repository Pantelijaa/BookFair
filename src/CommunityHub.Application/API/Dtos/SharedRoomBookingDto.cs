namespace CommunityHub.Application.API.Dtos
{
    public class SharedRoomBookingDto
    {
        public long Id { get; set; }
        public long SharedRoomId { get; set; }
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
    }
}
