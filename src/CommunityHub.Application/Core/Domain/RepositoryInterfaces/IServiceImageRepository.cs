namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IServiceImageRepository
    {
        void Insert(ServiceImage image, long serviceId);
    }
}
