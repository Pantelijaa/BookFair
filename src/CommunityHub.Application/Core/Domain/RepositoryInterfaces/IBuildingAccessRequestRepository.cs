using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingAccessRequestRepository
    {
        long Insert(BuildingAccessRequest request);
        void Update(BuildingAccessRequest request);
        List<BuildingAccessRequest> GetAllByManagerId(long managerId, string? statusFilter, bool sortAscending);
        List<BuildingAccessRequest> GetAllByResidentId(long residentId);
        void Delete(long requestId);
        BuildingAccessRequest? GetById(long id);
    }
}
