using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityObjectVoteDbRepository : BaseDbRepository, ICityObjectVoteRepository
    {
        public CityObjectVoteDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(CityObjectVote vote)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO city_object_vote (citizen_id, city_object_id, voted_at)
                VALUES (@citizenId, @cityObjectId, @votedAt)
                RETURNING id");

            AddParameter(command, "@citizenId", vote.CitizenId);
            AddParameter(command, "@cityObjectId", vote.CityObjectId);
            AddParameter(command, "@votedAt", vote.VotedAt);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public CityObjectVote? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, city_object_id, voted_at
                FROM city_object_vote
                WHERE id = @id");

            AddParameter(command, "@id", id);

            return ReadSingle(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObjectVote> GetByCitizenAndCityObject(long citizenId, long cityObjectId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, city_object_id, voted_at
                FROM city_object_vote
                WHERE citizen_id = @citizenId AND city_object_id = @cityObjectId");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@cityObjectId", cityObjectId);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public bool HasVoted(long citizenId, long cityObjectId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(*)
                FROM city_object_vote
                WHERE citizen_id = @citizenId AND city_object_id = @cityObjectId");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@cityObjectId", cityObjectId);

            long count = Convert.ToInt64(command.ExecuteScalar());
            return count > 0;
        }

        private CityObjectVote MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long cityObjectId = reader.GetInt64(2);
            DateTime votedAt = reader.GetDateTime(3);

            return new CityObjectVote(id, citizenId, cityObjectId, votedAt);
        }
    }
}