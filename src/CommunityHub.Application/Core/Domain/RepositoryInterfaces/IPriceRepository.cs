namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IPriceRepository
    {
        void Insert(Price price, long serviceId);
        List<Price> GetByServiceId(long serviceId);
    }
}
