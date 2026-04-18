using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class BuildingDto
    {
        public long Id { get; set; }
        public string Street { get; set; }
        public int StreetNumber { get; set; }
        public string NeighborhoodName { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public int NumberOfFloors { get; set; }
        public int TotalApartments { get; set; }
        public List<string> ImagePaths { get; set; }

        //ne cuva se i bazi samo cita iz ImagePaths

        public string? FirstImagePath => ImagePaths?.FirstOrDefault();
    }
}
