namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IFloorRepository
    {
        long Insert(Floor floor, long buildingId);
        List<Floor> GetByBuildingId(long buildingId);
    }
}
