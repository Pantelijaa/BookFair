using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class RegisterDistrictDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long CityId { get; set; }
        public string CityName { get; set; }
        public long CountryId { get; set; }
        public string CountryName { get; set; }
        public List<StreetDto> Streets { get; set; }
        public List<string> ImagePaths { get; set; }
        public decimal Budget { get; set; }
    }
}
