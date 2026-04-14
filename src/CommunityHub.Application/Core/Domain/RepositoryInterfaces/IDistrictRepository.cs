using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictRepository
    {
        long Insert(District district, long coordinatorId);
    }
}
