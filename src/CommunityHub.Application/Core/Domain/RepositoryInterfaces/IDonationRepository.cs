namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDonationRepository
    {
        long Insert(Donation donation);
        List<Donation> GetByDistrictId(long districtId);
        List<Donation> GetByCategoryId(long categoryId);
        Donation? GetLastByCitizenAndDistrict(long citizenId, long districtId);
    }
}