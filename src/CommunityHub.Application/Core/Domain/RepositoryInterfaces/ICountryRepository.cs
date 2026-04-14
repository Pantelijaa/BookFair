using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICountryRepository
    {
        List<Country> GetAll();
        List<Country> GetAllWithCities();
        Country Create(Country country);
    }
}
