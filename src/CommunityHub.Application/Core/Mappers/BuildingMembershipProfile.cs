using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class BuildingMembershipProfile : Profile
    {
        public BuildingMembershipProfile()
        {
            CreateMap<BuildingMembership, BuildingMembershipDto>()
                .ForMember(dest => dest.ResidentName, opt => opt.MapFrom(src => src.Resident.Name))
                .ForMember(dest => dest.ResidentSurname, opt => opt.MapFrom(src => src.Resident.Surname));
        }
    }
}