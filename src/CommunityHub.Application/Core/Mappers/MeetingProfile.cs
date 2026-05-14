using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class MeetingProfile : Profile
    {
        public MeetingProfile()
        {
            CreateMap<Meeting, MeetingDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.Topic, opt => opt.MapFrom(src => src.Topic))
                .ForMember(dest => dest.HoldTime, opt => opt.MapFrom(src => src.HoldTime))
                .ForMember(dest => dest.DateRangeStart, opt => opt.MapFrom(src => src.DateRangeStart))
                .ForMember(dest => dest.DateRangeEnd, opt => opt.MapFrom(src => src.DateRangeEnd))
                .ForMember(dest => dest.FinalDate, opt => opt.MapFrom(src => src.FinalDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}