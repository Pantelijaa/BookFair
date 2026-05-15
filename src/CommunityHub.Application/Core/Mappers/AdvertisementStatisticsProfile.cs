using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Mappers
{
    public class AdvertisementStatisticsProfile : Profile
    {
        public AdvertisementStatisticsProfile()
        {
            CreateMap<MostActiveResident, MostActiveResidentDto>().ReverseMap();
        }
    }
}
