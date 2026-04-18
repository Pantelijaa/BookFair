using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictMembershipRepository
    {
        long Insert(DistrictMembership membership);
        DistrictMembership? GetByCitizenId(long citizenId);
        List<DistrictMembership> GetByCoordinatorId(long coordinatorId);
        void Delete(long membershipId);
    }
}
