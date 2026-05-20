using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictStatisticsService
    {
        List<DistrictStatisticsDto> GetStatisticsForCoordinator(long coordinatorId);
        List<DistrictNeedsMeetingDto> GetDistrictIdsNeedingMeeting(long coordinatorId);
    }
}
