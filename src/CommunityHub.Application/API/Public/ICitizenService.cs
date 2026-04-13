using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.API.Public
{
    public interface ICitizenService
    {
        CitizenDto? GetByUserId(long userId);
        CitizenDto? GetById(long citizenId);
        void UpdateCurrentDistrict(long citizenId, long districtId);
        long Register(long userId, long addressId);
    }
}