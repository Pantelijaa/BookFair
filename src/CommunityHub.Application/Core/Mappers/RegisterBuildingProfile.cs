using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class RegisterBuildingProfile : Profile
    {
        public RegisterBuildingProfile()
        {
            CreateMap<FloorDto, Floor>()
                .ConstructUsing(src => new Floor(
                    src.Number,
                    src.ApartmentNumbers != null 
                        ? src.ApartmentNumbers.Select(num => new Apartment(num)).ToList() 
                        : new List<Apartment>()
                ));

            CreateMap<RegisterBuildingDto, Building>()
                .ConstructUsing((src, context) => new Building(
                    new Address(src.StreetName, src.StreetNumber),
                    new Neighborhood(src.NeighborhoodId, src.NeighborhoodName, null!),
                    new City(src.CityId, src.CityName, null!),
                    src.NumberOfFloors,
                    src.Floors != null 
                        ? context.Mapper.Map<List<Floor>>(src.Floors) 
                        : new List<Floor>(),
                    src.ImagePaths != null 
                        ? src.ImagePaths.Select(path => new BuildingImage(path)).ToList() 
                        : new List<BuildingImage>()
                ));
        }
    }
}
