using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictNeedMeetingProfile :Profile
    {
        public DistrictNeedMeetingProfile()
        {
            CreateMap<DistrictStatistics, DistrictNeedsMeetingDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.isMeetingNecessary().ToString()));
        }
    }
}
