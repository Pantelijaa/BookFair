using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingAccessRequestService
    {
        List<BuildingAccessRequestDto> GetRequestsForManager(long managerId);
        void ApproveRequest(long requestId);
        void RejectRequest(long requestId, string reason);
        bool IsPending(BuildingAccessRequest request);

    }
}
