using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictService
    {
        List<District> GetAllByCoordinatorId(long coordinatorId);
        void Register(RegisterDistrictDto district, long coordinatorId);
    }
}
