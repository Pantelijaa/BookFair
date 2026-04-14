using System.Collections.Generic;

namespace CommunityHub.Application.API.Dtos
{
    public class RegisterBuildingDto
    {
        public string StreetName { get; set; }
        public int StreetNumber { get; set; }
        public long NeighborhoodId { get; set; }
        public string NeighborhoodName { get; set; }
        public long CityId { get; set; }
        public string CityName { get; set; }
        public int NumberOfFloors { get; set; }
        
        public List<FloorDto> Floors { get; set; }
        public List<string> ImagePaths { get; set; }
    }
}
