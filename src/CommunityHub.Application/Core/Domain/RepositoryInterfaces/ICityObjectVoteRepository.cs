namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ICityObjectVoteRepository
    {
        long Insert(CityObjectVote vote);
        CityObjectVote? GetById(long id);
        List<CityObjectVote> GetByCitizenAndCityObject(long citizenId, long cityObjectId);
        bool HasVoted(long citizenId, long cityObjectId);
    }
}