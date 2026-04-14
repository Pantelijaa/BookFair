using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictAccessRequestProfile : Profile
    {
        public DistrictAccessRequestProfile()
        {
            CreateMap<DistrictAccessRequest, DistrictAccessRequestDto>()
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District != null ? src.District.Name : ""))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}