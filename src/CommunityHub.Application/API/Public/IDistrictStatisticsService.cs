using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictStatisticsService
    {
        List<DistrictStatisticsDto> GetCitizenStatisticsByCoordinatorId(long coordinatorId);
    }
}
