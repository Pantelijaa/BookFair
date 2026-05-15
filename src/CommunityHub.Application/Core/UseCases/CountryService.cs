using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Public;
using CommunityHub.Application.API.Dtos;
using AutoMapper;
using CommunityHub.Application.Core.Attributes;

namespace CommunityHub.Application.Core.UseCases
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;

        public CountryService(ICountryRepository countryRepository, IMapper mapper)
        {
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

        [Transactional]
        public Country Create(Country country)
        {
            return _countryRepository.Create(country);
        }
    }
}