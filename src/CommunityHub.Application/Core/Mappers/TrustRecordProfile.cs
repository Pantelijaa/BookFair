using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class TrustRecordProfile : Profile
    {
        public TrustRecordProfile()
        {
            CreateMap<TrustRecord, TrustRecordDto>()
                .ForMember(dest => dest.CitizenId, opt => opt.MapFrom(src => src.CitizenId))
                .ForMember(dest => dest.CitizenFirstName, opt => opt.Ignore())
                .ForMember(dest => dest.CitizenLastName, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizedEventsCount, opt => opt.MapFrom(src => src.OrganizedEventsCount))
                .ForMember(dest => dest.VolunteeredEventsCount, opt => opt.MapFrom(src => src.VolunteeredEventsCount))
                .ForMember(dest => dest.MemberSince, opt => opt.MapFrom(src => src.MemberSince))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.ComputeLevel().ToString()));
        }
    }
}