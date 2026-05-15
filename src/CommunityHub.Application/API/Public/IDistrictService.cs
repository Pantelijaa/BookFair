using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IDistrictService
    {
        List<RegisterDistrictDto> GetAllByCoordinatorId(long coordinatorId);
        void Register(RegisterDistrictDto district, long coordinatorId);
        RegisterDistrictDto? GetByIdWithStreets(long districtId);
        List<RegisterDistrictDto> Search(string? name, string? street, int? streetNumber, long? cityId);
        List<RegisterDistrictDto> GetByCityId(long cityId);
    }
}
