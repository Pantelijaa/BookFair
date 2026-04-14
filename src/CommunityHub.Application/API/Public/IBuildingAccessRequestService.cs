using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingAccessRequestService
    {
        List<BuildingAccessRequestDto> GetRequestsForManager(long managerId);
        List<BuildingAccessRequestDto> GetRequestsForResident(long residentId);
        void ApproveRequest(long requestId);
        void RejectRequest(long requestId, string reason);
        bool IsPending(BuildingAccessRequest request);
        void CreateRequest(long residentId, long buildingId, int apartmentNumber);
        void CancelRequest(long requestId);

    }
}
