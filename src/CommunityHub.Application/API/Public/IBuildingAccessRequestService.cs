using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingAccessRequestService
    {
        List<BuildingAccessRequestDto> GetRequestsForManager(long managerId);
        void AcceptRequest(long requestId, long managerId);
        void RejectRequest(long requestId, long managerId, string reason);
    }
}
