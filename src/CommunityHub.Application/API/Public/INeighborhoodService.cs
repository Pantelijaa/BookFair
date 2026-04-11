using CommunityHub.Application.Core.Domain;
using System.Collections.Generic;

namespace CommunityHub.Application.API.Public
{
    public interface INeighborhoodService
    {
        List<Neighborhood> GetNeighborhoodsByCityId(long cityId);
    }
}
