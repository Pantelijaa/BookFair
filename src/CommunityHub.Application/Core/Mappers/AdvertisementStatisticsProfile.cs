using AutoMapper;
using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.ReadModels;

namespace CommunityHub.Application.Core.Mappers
{
    public class AdvertisementStatisticsProfile : Profile
    {
        public AdvertisementStatisticsProfile()
        {
            CreateMap<MostActiveResidentReadModel, MostActiveResidentDto>().ReverseMap();
        }
    }
}
