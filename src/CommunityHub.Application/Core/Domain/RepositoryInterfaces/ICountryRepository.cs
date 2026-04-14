namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICountryRepository
    {
        List<Country> GetAll();
        List<Country> GetAllWithCities();
        Country? GetById(long id);
        Country Create(Country country);
    }
}
