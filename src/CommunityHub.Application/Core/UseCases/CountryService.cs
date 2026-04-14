using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Infrastructure.Database.Repositories;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;

namespace CommunityHub.Application.Core.UseCases
{
    public class CountryService : ICountryService, IDisposable
    {
        private readonly IUnitOfWork _uow;
        private readonly CountryDbRepository _countryRepository;

        public CountryService(IUnitOfWork uow, CountryDbRepository countryRepository)
        {
            _uow = uow;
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

        public List<Country> GetAllCities()
        {
            return _countryRepository.GetAllWithCities();
        }

        public Country Create(Country country)
        {
            return _countryRepository.Create(country);
        }

        public void Dispose()
        {
            _uow.Dispose();
        }
    }
}