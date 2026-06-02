namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IDistrictRepository
    {
        List<District> GetAllByCoordinatorId(long coordinatorId);
        long Insert(District district, long coordinatorId);
        long? InsertDistrict(District district, long coordinatorId);
         void InsertImages(List<DistrictImage> images, long districtId);
         void InsertStreets(List<Street>? streets);
        void InsertDistrictStreets(List<Street>? streets, long districtId);
        District? GetById(long districtId);
        District? GetByIdWithStreets(long districtId);
        List<District> Search(string? name, string? street, int? streetNumber, long? cityId);
        void UpdateBudget(long districtId, decimal addedAmount);

    }
}
