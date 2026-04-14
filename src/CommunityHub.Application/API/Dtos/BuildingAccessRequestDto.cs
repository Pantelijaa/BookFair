namespace CommunityHub.Application.API.Dtos
{
    public class BuildingAccessRequestDto
    {
        public long Id { get; set; }
        public string ResidentName { get; set; }
        public string ResidentSurname { get; set; }
        public string Street { get; set; }
        public int StreetNumber { get; set; }
        public string NeighborhoodName { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public int ApartmentNumber { get; set; }
        public DateOnly CreatedAt { get; set; }
        public string Status { get; set; }
        public string? RejectionReason { get; set; }

    }
}
