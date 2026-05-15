using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.ReadModels;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class AdvertisementStatisticsService : IAdvertisementStatisticsService
    {
        private readonly IAdvertisementRepository _advertisementRepository;
        private readonly IMapper _mapper;

        public AdvertisementStatisticsService(IAdvertisementRepository advertisementRepository, IMapper mapper)
        {
            _advertisementRepository = advertisementRepository;
            _mapper = mapper;
        }

        public MostActiveResidentDto GetMostActiveResidentInBuilding(long buildingId)
        {
            MostActiveResidentReadModel mostActive = _advertisementRepository.GetMostActiveResidentByBuildingId(buildingId);
            return _mapper.Map<MostActiveResidentDto>(mostActive);
        }
    }
}
