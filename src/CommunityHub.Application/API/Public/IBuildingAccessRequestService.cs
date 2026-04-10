using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingAccessRequestService
    {
        List<BuildingAccessRequest> GetRequestsForManager(long managerId);
        void AcceptRequest(long requestId, long managerId);
        void RejectRequest(long requestId, long managerId, string reason);
    }
}
