using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictMembershipRepository
    {
        long Insert(DistrictMembership membership);
        DistrictMembership? GetByCitizenId(long citizenId);
        void Delete(long membershipId);
    }
}
