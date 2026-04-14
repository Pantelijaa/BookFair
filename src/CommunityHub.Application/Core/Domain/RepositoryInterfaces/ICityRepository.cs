using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICityRepository
    {
        List<City> GetAllWithCountry();
    }
}
