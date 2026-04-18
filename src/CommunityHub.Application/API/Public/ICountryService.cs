using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ICountryService
    {
        List<CountryDto> GetAll();
        List<CountryDto> GetAllWithCities();

        Country Create(Country country);
    }
}