namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictRepository
    {
        long Insert(District district, long coordinatorId);
    }
}
