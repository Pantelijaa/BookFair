using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface INeighborhoodRepository
    {
        Neighborhood? GetById(long id);
        List<Neighborhood> GetNeighborhoodsByCityId(long cityId);
    }
}
