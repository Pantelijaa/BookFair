namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICoordinatorReviewRepository
    {
        long Insert(CoordinatorReview review);
        CoordinatorReview? GetById(long id);
        List<CoordinatorReview> GetByDistrictId(long districtId);
        CoordinatorReview? GetByCitizenAndDistrictInCurrentMonth(long citizenId, long districtId);
        int GetRemovedReviewCountByCitizen(long citizenId);
        void Update(CoordinatorReview review);
        bool HasCitizenReported(long reviewId, long citizenId);
        void InsertReport(long reviewId, long citizenId);
    }
}