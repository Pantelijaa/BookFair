namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingManagerRepository
    {
        BuildingManager? GetById(long managerId);
    }
}
