using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IStreetRepository
    {
        long Insert(Street street);
        Street? GetById(long id);
    }
}
