namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IProblemRepository
    {
        List<Problem> GetAllByBuildingId(long buildingId);
        Problem? GetById(long id);
        long Update(Problem problem);

        long Insert(Problem problem);
        List<Problem> GetAllByReporterId(long reporterId);
    }
}
