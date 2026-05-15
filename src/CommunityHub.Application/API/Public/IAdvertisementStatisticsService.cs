using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IAdvertisementStatisticsService
    {
        MostActiveResidentDto GetMostActiveResidentInBuilding(long buildingId);
        Dictionary<string, int> GetActiveCountForAllCategories(long buildingId);

        DateOnly GetOldestStartDateInBuilding(long buildingId);

        List<AdvertisementStatsGroupedDto> GetStatsForAllCategoriesInRange(long buildingId, DateOnly startDate, DateOnly endDate);

        int GetRequestingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate);
        int GetOfferingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate);
    }
}
