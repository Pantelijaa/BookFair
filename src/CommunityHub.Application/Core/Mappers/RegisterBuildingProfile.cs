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

            CreateMap<Floor, FloorDto>()
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.Number))
                .ForMember(dest => dest.ApartmentNumbers, opt => opt.MapFrom(src => src.Apartments != null ? src.Apartments.Select(a => a.Number).ToList() : new List<int>()));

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
            CreateMap<Building, BuildingDto>()
                .ConstructUsing(src => new BuildingDto
                {
                    Id = src.Id,
                    Street = src.Address != null ? src.Address.Street : string.Empty,
                    StreetNumber = src.Address != null ? src.Address.Number : 0,
                    NeighborhoodName = src.Neighborhood != null ? src.Neighborhood.Name : string.Empty,
                    CityName = src.City != null ? src.City.Name : string.Empty,
                    CountryName = (src.City != null && src.City.Country != null)
                        ? src.City.Country.Name
                        : string.Empty,
                    TotalApartments = src.TotalApartments,
                    ImagePaths = src.Images != null
                        ? src.Images.Select(img => img.Url).ToList()
                        : new List<string>()
                });

        }
    }
}
