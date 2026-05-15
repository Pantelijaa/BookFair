using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.Core.Domain;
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
            var mostActive = _advertisementRepository.GetMostActiveResidentByBuildingId(buildingId);
            return _mapper.Map<MostActiveResidentDto>(mostActive);
        }

        public Dictionary<string, int> GetActiveAdvertisementCountForAllCategories(long buildingId)
        { 
            Dictionary<AdvertisementCategory, int> categoryCounts = _advertisementRepository.GetActiveAdvertisementCountForAllCategories(buildingId);

            return _mapper.Map<Dictionary<string, int>>(categoryCounts);
        }

        public DateOnly GetOldestAdvertisementDateInBuilding(long buildingId)
        {
            DateOnly? oldestDate = _advertisementRepository.GetOldestAdvertisementDateInBuilding(buildingId);
            if (oldestDate.HasValue)
            {
                return oldestDate.Value;
            }
            else
            {
                throw new InvalidOperationException("No advertisements found for the building.");
            }
        }

        public int GetRequestingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate)
        {
            return _advertisementRepository.GetCountByTypeInRange(buildingId, startDate, endDate, AdvertisementType.Requesting);
        }

        public int GetOfferingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate)
        {
            return _advertisementRepository.GetCountByTypeInRange(buildingId, startDate, endDate, AdvertisementType.Offering);
        }
    }
}
