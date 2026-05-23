namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IProblemRepository
    {
        List<Problem> GetAllByBuildingId(long buildingId);
    }
}
