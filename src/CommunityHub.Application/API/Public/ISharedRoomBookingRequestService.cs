using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomBookingRequestService
    {
        List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId);
        List<DateRangeDto> GetRecommendedDays(long sharedRoomId, DateOnly startDate, DateOnly endDate);
        void Reject(long requestId);
        void AutoApproveMultiDayRequestIfAvailable(long requestId, DateOnly startDate, DateOnly endDate);
        void AutoRejectSingleDayRequestIfNotAvailable(long requestId, DateOnly startDate, DateOnly endDate);
    }
}
