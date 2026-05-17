using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomBookingRequestService
    {
        List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId);
    }
}
