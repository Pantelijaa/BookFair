using System.Data;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CityObjectDbRepository : BaseDbRepository, ICityObjectRepository
    {
        public CityObjectDbRepository(IDbSession dbSession) : base(dbSession) { }

        public long Insert(CityObject cityObject)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO city_object (name, description, district_id, vote_count, last_visit_date)
                VALUES (@name, @description, @districtId, @voteCount, @lastVisitDate)
                RETURNING id");

            AddParameter(command, "@name", cityObject.Name);
            AddParameter(command, "@description", cityObject.Description);
            AddParameter(command, "@districtId", cityObject.District.Id);
            AddParameter(command, "@voteCount", cityObject.VoteCount);
            AddParameter(command, "@lastVisitDate", cityObject.LastVisitDate);

            return Convert.ToInt64(command.ExecuteScalar());
        }
        public List<CityObject> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT co.id, co.name, co.description, co.district_id, d.name, co.vote_count, co.last_visit_date
                FROM city_object co
                JOIN district d ON co.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY co.vote_count DESC");
            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList(command,MapReaderToEntity);
        }
        public CityObject? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT co.id, co.name, co.description, co.district_id, d.name, co.vote_count, co.last_visit_date
                FROM city_object co
                JOIN district d ON co.district_id = d.id
                WHERE co.id = @id");

            AddParameter(command, "@id", id);

            return ReadSingle(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObject> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT co.id, co.name, co.description, co.district_id, d.name, co.vote_count, co.last_visit_date
                FROM city_object co
                JOIN district d ON co.district_id = d.id
                WHERE co.district_id = @districtId
                ORDER BY co.vote_count DESC");

            AddParameter(command, "@districtId", districtId);

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public List<CityObject> GetAllWithVotes()
        {
            IDbCommand command = CreateCommand(@"
                SELECT co.id, co.name, co.description, co.district_id, d.name, co.vote_count, co.last_visit_date
                FROM city_object co
                JOIN district d ON co.district_id = d.id
                ORDER BY co.vote_count DESC");

            return ReadList(command, reader => MapReaderToEntity(reader));
        }

        public void UpdateVoteCount(long cityObjectId, int voteCount)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE city_object
                SET vote_count = @voteCount
                WHERE id = @cityObjectId");

            AddParameter(command, "@voteCount", voteCount);
            AddParameter(command, "@cityObjectId", cityObjectId);

            command.ExecuteNonQuery();
        }

        public void UpdateLastVisitDate(long cityObjectId, DateOnly visitDate) // Promenjeno u DateOnly
        {
            IDbCommand command = CreateCommand(@"
        UPDATE city_object
        SET last_visit_date = @visitDate
        WHERE id = @cityObjectId");

            // ADO.NET ne voli čist DateOnly, pa ga prosleđujemo kao DateTime u ponoć
            AddParameter(command, "@visitDate", visitDate.ToDateTime(TimeOnly.MinValue));
            AddParameter(command, "@cityObjectId", cityObjectId);

            command.ExecuteNonQuery();
        }

        private CityObject MapReaderToEntity(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            string name = reader.GetString(1);
            string description = reader.IsDBNull(2) ? null : reader.GetString(2);
            long districtId = reader.GetInt64(3);
            string districtName = reader.GetString(4);
            int voteCount = reader.GetInt32(5);

            // Čitamo iz baze kao DateTime?, pa konvertujemo u DateOnly?
            DateOnly? lastVisitDate = reader.IsDBNull(6) ? null : DateOnly.FromDateTime(reader.GetDateTime(6));

            return new CityObject(id, name, description, districtId, districtName, voteCount, lastVisitDate);
        }
    }
}