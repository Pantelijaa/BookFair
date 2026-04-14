using System.Collections.Generic;

namespace CommunityHub.Application.API.Dtos
{
    public class DistrictDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<StreetDto> Streets { get; set; } = new();
        public string CityName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public List<string> ImagePaths { get; set; } = new();
    }
}
