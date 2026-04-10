using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface ICountryService
    {
        List<Country> GetAll();
        List<Country> GetAllWithCities();
        Country Create(Country country);
    }
}