using CommunityHub.Application.API.Dtos;

namespace CommunityHub.Application.API.Public
{
    public interface ITrustRecordService
    {
        TrustRecordDto GetForCitizen(long citizenId, long districtId);
        List<TrustRecordDto> GetAllForDistrict(long districtId);
    }
}