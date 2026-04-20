using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ISharedRoomService
    {
        void Register(RegisterSharedRoomDto dto, long managerId);
    }
}
