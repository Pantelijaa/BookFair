using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictMembershipService
    {
        List<DistrictMembershipDto> GetDistrictMembershipsByCoordinatorId(long coordinatorId);
    }
}
