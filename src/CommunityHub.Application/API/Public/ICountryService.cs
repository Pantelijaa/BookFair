using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface ICountryService
    {
        List<Country> GetAll();
        List<Country> GetAllWithCities();
        // Alias kept for UI convenience
        List<Country> GetAllCities();
        Country Create(Country country);
    }
}