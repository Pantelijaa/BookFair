using AutoMapper;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Mappers
{
    public class DistrictStatisticsProfile : Profile
    {
        public DistrictStatisticsProfile()
        {
            CreateMap<DistrictStatistics, DistrictStatisticsDto>()
                .ForMember(dest => dest.DistrictId, opt => opt.MapFrom(src => src.District.Id))
                .ForMember(dest => dest.DistrictName, opt => opt.MapFrom(src => src.District.Name))
                .ForMember(dest => dest.CoordinatorId, opt => opt.MapFrom(src => src.Coordinator.Id))
                .ForMember(dest => dest.TotalCitizens, opt => opt.MapFrom(src => src.TotalCitizens))
                .ForMember(dest => dest.NewCitizens, opt => opt.MapFrom(src => src.NewCitizens))
                .ForMember(dest => dest.ActiveCitizens, opt => opt.MapFrom(src => src.ActiveCitizens))
                .ForMember(dest => dest.InactiveCitizens, opt => opt.MapFrom(src => src.InactiveCitizens))
                .ForMember(dest => dest.ProminentCitizens, opt => opt.MapFrom(src => src.ProminentCitizens))
                .ForMember(dest => dest.TrustedCitizens, opt => opt.MapFrom(src => src.TrustedCitizens));
        }
    }
}
