using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;

namespace CommunityHub.Application.Core.Mappers
{
    public class BuildingAccessRequestProfile : Profile
    {
        public BuildingAccessRequestProfile()
        {
            CreateMap<BuildingAccessRequestQueryDto, BuildingAccessRequestQuery>();

            CreateMap<BuildingAccessRequest, BuildingAccessRequestDto>()
                .ForMember(dest => dest.ResidentName, opt => opt.MapFrom(src => src.Resident != null ? src.Resident.Name : string.Empty))
                .ForMember(dest => dest.ResidentSurname, opt => opt.MapFrom(src => src.Resident != null ? src.Resident.Surname : string.Empty))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Building != null && src.Building.Address != null ? src.Building.Address.Street : string.Empty))
                .ForMember(dest => dest.StreetNumber, opt => opt.MapFrom(src => src.Building != null && src.Building.Address != null ? src.Building.Address.Number : 0))
                .ForMember(dest => dest.NeighborhoodName, opt => opt.MapFrom(src => src.Building != null && src.Building.Neighborhood != null ? src.Building.Neighborhood.Name : string.Empty))
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.Building != null && src.Building.City != null ? src.Building.City.Name : string.Empty))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Building != null && src.Building.City != null && src.Building.City.Country != null ? src.Building.City.Country.Name : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(src => src.RejectionReason));
        }
    }
}