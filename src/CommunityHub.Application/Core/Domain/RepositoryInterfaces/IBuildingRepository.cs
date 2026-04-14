using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingRepository
    {
        
        List<Building> GetAll(string? addressFilter, string? neighborhoodFilter, string? cityFilter, string? countryFilter);
        Building? GetById(long buildingId);
        long Insert(Building building, long managerId);
    }
}
