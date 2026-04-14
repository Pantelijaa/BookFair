namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IStreetRepository
    {
        long Insert(Street street);
        Street? GetById(long id);
    }
}
