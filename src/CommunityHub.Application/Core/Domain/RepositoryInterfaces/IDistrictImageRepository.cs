namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictImageRepository
    {
        void Insert(DistrictImage img, long districtId);
    }
}
