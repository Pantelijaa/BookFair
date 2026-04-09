using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service;

public interface ICountryService
{
    List<Country> GetAll();
    List<Country> GetAllWithCities();
    Country Create(Country country);
}
