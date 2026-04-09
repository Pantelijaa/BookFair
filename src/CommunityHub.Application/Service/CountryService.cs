using CommunityHub.Application.Database.Repositories;
using CommunityHub.Application.Domain;

namespace CommunityHub.Application.Service;

public class CountryService : ICountryService
{
    private readonly CountryDbRepository _countryRepository;

    public CountryService(CountryDbRepository countryRepository)
    {
        _countryRepository = countryRepository;
    }

    public List<Country> GetAll()
    {
        return _countryRepository.GetAll();
    }

    public List<Country> GetAllWithCities()
    {
        return _countryRepository.GetAllWithCities();
    }

    public Country Create(Country country)
    {
        return _countryRepository.Create(country);
    }
}
