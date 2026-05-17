using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomBookingRequest
    {
        List<SharedRoomBookingRequestDTO> GetAllInBuilding(long buildingId);
    }
}
