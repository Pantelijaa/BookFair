namespace CommunityHub.Application.API.Dtos
{
    public class RegisterSharedRoomDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public long FloorId { get; set; }
        public int FloorNumber { get; set; }
        public long BuildingId { get; set; }
        public string RentType { get; set; }
    }
}
