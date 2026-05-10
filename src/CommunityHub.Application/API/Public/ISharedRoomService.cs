using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomService
    {
        long Register(RegisterSharedRoomDto dto);
        List<SharedRoomDto> GetAllInBuilding(long buildingId);
    }
}
