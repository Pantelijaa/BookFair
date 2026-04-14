namespace CommunityHub.Application.API.Dtos
{
    public class CitizenDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public long AddressId { get; set; }
        public string Street { get; set; }
        public int Number { get; set; }
        public long CityId { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public long? CurrentDistrictId { get; set; }
        public string? CurrentDistrictName { get; set; }
    }
}