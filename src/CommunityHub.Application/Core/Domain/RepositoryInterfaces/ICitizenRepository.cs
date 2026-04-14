using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICitizenRepository
    {
        Citizen? GetByIdWithAddress(long citizenId);
        Citizen? GetByUserId(long userId);
        void UpdateCurrentDistrict(long citizenId, long districtId);
        long Insert(Citizen citizen);
    }
}
