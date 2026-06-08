namespace CommunityHub.Application.API.Dtos
{
    public class SharedRoomDto
    {
        public long Id { get; set; } //treba da stanar kreira zahtjev
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int FloorNumber { get; set; }
        public string RentType { get; set; } = string.Empty;
        public List<SharedRoomBookingDto> Bookings { get; set; } = new List<SharedRoomBookingDto>();
    }
}