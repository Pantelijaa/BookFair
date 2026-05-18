using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomBookingRequestService
    {
        List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId);
        void Reject(long requestId);
        void AutoApproveMultiDayRequestIfAvailable(long requestId, DateOnly startDate, DateOnly endDate);
    }
}
