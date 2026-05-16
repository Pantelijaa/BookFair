using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class MeetingVotingResultProfile : Profile
    {
        public MeetingVotingResultProfile()
        {
            CreateMap<MeetingVotingResult, MeetingVotingResultDto>()
                .ForMember(dest => dest.MeetingId, opt => opt.MapFrom(src => src.MeetingId))
                .ForMember(dest => dest.WinningDates, opt => opt.MapFrom(src => src.GetMostVotedDate()))
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.DistrictId))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.DistrictName));
        }
    }
}
