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
            Dictionary<string, int> categoryCounts = new Dictionary<string, int>();

            foreach (AdvertisementCategory category in Enum.GetValues(typeof(AdvertisementCategory)))
            {
                string categoryName = category.ToString();
                int count = _advertisementRepository.GetActiveAdvertisementCountForCategory(buildingId, categoryName);
                categoryCounts[categoryName] = count;
            }

            return categoryCounts;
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

        public List<AdvertisementStatsGroupedDto> GetStatsForAllCategoriesInRange(long buildingId, DateOnly startDate, DateOnly endDate)
        {
            List<AdvertisementStatsGroupedDto> allStats = new List<AdvertisementStatsGroupedDto>();
            foreach (AdvertisementCategory category in Enum.GetValues(typeof(AdvertisementCategory)))
            {
                AdvertisementStatsGroupedDto statsForCategory = GetStatsForCategoryInRange(buildingId, startDate, endDate, category);
                allStats.Add(statsForCategory);
            }

            return allStats;
        }


        public int GetRequestingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate)
        {
            return _advertisementRepository.GetCountByTypeInRange(buildingId, startDate, endDate, AdvertisementType.Requesting);
        }

        public int GetOfferingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate)
        {
            return _advertisementRepository.GetCountByTypeInRange(buildingId, startDate, endDate, AdvertisementType.Offering);
        }

        private AdvertisementStatsGroupedDto GetStatsForCategoryInRange(long buildingId, DateOnly startDate, DateOnly endDate, AdvertisementCategory category)
        {
            int requestingCount = _advertisementRepository.GetCountByTypeAndCategoryInRange(buildingId, startDate, endDate, AdvertisementType.Requesting, category);
            int offeringCount = _advertisementRepository.GetCountByTypeAndCategoryInRange(buildingId, startDate, endDate, AdvertisementType.Offering, category);
            return new AdvertisementStatsGroupedDto
            {
                Category = category.ToString(),
                RequestingCount = requestingCount,
                OfferingCount = offeringCount
            };
        }
    }
}
