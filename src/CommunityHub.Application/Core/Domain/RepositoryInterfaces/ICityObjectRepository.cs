namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICityObjectRepository
    {
        long Insert(CityObject cityObject);
        CityObject? GetById(long id);
        List<CityObject> GetByCoordinatorId(long coordinatorId);
        List<CityObject> GetByDistrictId(long districtId);
        List<CityObject> GetAllWithVotes();
        void UpdateVoteCount(long cityObjectId, int voteCount);
        void UpdateLastVisitDate(long cityObjectId, DateOnly visitDate);
    }
}