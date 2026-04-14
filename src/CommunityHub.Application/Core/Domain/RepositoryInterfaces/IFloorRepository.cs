namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IFloorRepository
    {
        long Insert(Floor floor, long buildingId);
    }
}
