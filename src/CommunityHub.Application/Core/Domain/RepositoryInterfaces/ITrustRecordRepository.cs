using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ITrustRecordRepository
    {
        TrustRecord? GetByCitizenAndDistrict(long citizenId, long districtId);
        List<TrustRecord> GetByDistrictId(long districtId);
    }
}