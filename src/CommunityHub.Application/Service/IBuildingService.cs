using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service
{
    public interface IBuildingService
    {
        List<Building> GetAllByManagerId(long managerId);
        void Register(Building building, long managerId);
        List<Neighborhood> GetNeighborhoodsByCityId(long cityId);
    }
}
