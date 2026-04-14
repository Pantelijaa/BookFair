namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICityRepository
    {
        List<City> GetAllWithCountry();
        City? GetById(long id);
    }
}
