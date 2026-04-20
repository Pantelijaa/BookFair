using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomService
    {
        long Register(RegisterSharedRoomDto dto, long managerId);
    }
}
