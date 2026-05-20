namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IServiceRepository
    {
        long Insert(Service service, long providerId);
        List<Service> GetByProviderId(long providerId);

        List<Service> GetServicesByCoordinatorId(long coordinatorId);
    }
}
