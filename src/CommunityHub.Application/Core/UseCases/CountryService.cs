using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using AutoMapper;

namespace CommunityHub.Application.Core.UseCases
{
    public class CountryService : ICountryService
    {
        private readonly IUnitOfWork _uow;
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;

        public CountryService(IUnitOfWork uow, ICountryRepository countryRepository, IMapper mapper)
        {
            _uow = uow;
            _countryRepository = countryRepository;
            _mapper = mapper;
        }

        public List<CountryDto> GetAll()
        {
            return _mapper.Map<List<CountryDto>>(_countryRepository.GetAll());
        }

        public List<CountryDto> GetAllWithCities()
        {
            return _mapper.Map<List<CountryDto>>(_countryRepository.GetAllWithCities());
        }

        public List<Country> GetAllCities()
        {
            return _countryRepository.GetAllWithCities();
        }

        public Country Create(Country country)
        {
            return _countryRepository.Create(country);
        }
    }
}