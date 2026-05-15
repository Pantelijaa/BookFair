using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IAdvertisementStatisticsService
    {
        MostActiveResidentDto GetMostActiveResidentInBuilding(long buildingId);
        Dictionary<string, int> GetActiveAdvertisementCountForAllCategories(long buildingId);

        DateOnly GetOldestAdvertisementDateInBuilding(long buildingId);

        int GetRequestingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate);
        int GetOfferingCountInRange(long buildingId, DateOnly startDate, DateOnly endDate);
    }
}
