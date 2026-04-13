namespace CommunityHub.Application.API.Dtos
{
    public class AddResidentToBuildingDto
    {
        public long ResidentId { get; set; }
        public long BuildingId { get; set; }
        public int ApartmentNumber { get; set; }
    }
}
