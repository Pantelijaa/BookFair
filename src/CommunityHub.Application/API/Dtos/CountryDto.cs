namespace CommunityHub.Application.API.Dtos
{
    public class CountryDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public List<CityDto>? Cities { get; set; }
    }
}