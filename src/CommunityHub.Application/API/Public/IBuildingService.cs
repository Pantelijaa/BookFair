using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface IBuildingService
    {
        List<Building> GetAllByManagerId(long managerId);
        void Register(Building building, long managerId);
        List<Neighborhood> GetNeighborhoodsByCityId(long cityId);
    }
}