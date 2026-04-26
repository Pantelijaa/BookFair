namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingAccessRequestRepository
    {
        long Insert(BuildingAccessRequest request);
        void Update(BuildingAccessRequest request);
        List<BuildingAccessRequest> GetAllByManagerId(long managerId, BuildingAccessRequestQuery query);
        List<BuildingAccessRequest> GetAllByResidentId(long residentId);
        void Delete(long requestId);
        BuildingAccessRequest? GetById(long id);
    }
}
