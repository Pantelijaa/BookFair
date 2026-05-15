using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IAdvertisementStatisticsService
    {
        MostActiveResidentDto GetMostActiveResidentInBuilding(long buildingId);
        Dictionary<string, int> GetActiveAdvertisementCountForAllCategories(long buildingId);
    }
}
