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
        void ApproveSingleDayRequestForDate(long requestId, DateOnly date);
        void ChangeDatesForMultiDayRequest(long requestId, DateOnly newStartDate, DateOnly newEndDate);
        //2.5
        long CreateRequest(long sharedRoomId, long residentId, DateOnly startDate, DateOnly endDate);
        List<ResidentBookingRequestDto> GetAllByResident(long residentId);
        void Cancel(long requestId);
        void AcceptDateChange(long requestId);
    }
}
