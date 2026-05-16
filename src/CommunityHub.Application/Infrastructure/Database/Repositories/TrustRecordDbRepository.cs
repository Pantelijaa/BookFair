using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class TrustRecordDbRepository : BaseDbRepository, ITrustRecordRepository
    {
        public TrustRecordDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Vraća evidenciju poverenja za datog građanina u datom kvartu.
        /// Računa organizovane i volontirane događaje dinamički iz baze.
        /// </summary>
        public TrustRecord? GetByCitizenAndDistrict(long citizenId, long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    dm.citizen_id,
                    dm.district_id,
                    dm.join_date,
                    COUNT(DISTINCT CASE WHEN e.organizer_citizen_id = dm.citizen_id AND e.status = 'Finished' THEN e.id END) AS organized_count,
                    COUNT(DISTINCT CASE WHEN ea.citizen_id = dm.citizen_id AND ea.was_present = TRUE THEN ea.id END) AS volunteered_count
                FROM district_membership dm
                LEFT JOIN district_event e ON e.district_id = dm.district_id AND e.organizer_citizen_id = dm.citizen_id AND e.status = 'Finished'
                LEFT JOIN district_event_application ea ON ea.event_id IN (
                    SELECT id FROM district_event WHERE district_id = dm.district_id AND status = 'Finished'
                ) AND ea.citizen_id = dm.citizen_id AND ea.was_present = TRUE
                WHERE dm.citizen_id = @citizenId AND dm.district_id = @districtId
                GROUP BY dm.citizen_id, dm.district_id, dm.join_date");

            AddParameter(command, "@citizenId", citizenId);
            AddParameter(command, "@districtId", districtId);
            return ReadSingle(command, MapTrustRecord);
        }

        /// <summary>
        /// Vraća evidencije poverenja svih građana datog kvarta.
        /// </summary>
        public List<TrustRecord> GetByDistrictId(long districtId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    dm.citizen_id,
                    dm.district_id,
                    dm.join_date,
                    COUNT(DISTINCT CASE WHEN e.organizer_citizen_id = dm.citizen_id AND e.status = 'Finished' THEN e.id END) AS organized_count,
                    COUNT(DISTINCT CASE WHEN ea.citizen_id = dm.citizen_id AND ea.was_present = TRUE THEN ea.id END) AS volunteered_count
                FROM district_membership dm
                LEFT JOIN district_event e ON e.district_id = dm.district_id AND e.organizer_citizen_id = dm.citizen_id AND e.status = 'Finished'
                LEFT JOIN district_event_application ea ON ea.event_id IN (
                    SELECT id FROM district_event WHERE district_id = dm.district_id AND status = 'Finished'
                ) AND ea.citizen_id = dm.citizen_id AND ea.was_present = TRUE
                WHERE dm.district_id = @districtId
                GROUP BY dm.citizen_id, dm.district_id, dm.join_date");

            AddParameter(command, "@districtId", districtId);
            return ReadList(command, MapTrustRecord);
        }

        private TrustRecord MapTrustRecord(IDataReader reader)
        {
            // Npgsql 10 returns PostgreSQL DATE as DateOnly, not DateTime
            var joinDateRaw = reader["join_date"];
            DateTime joinDate = joinDateRaw is DateOnly d
                ? d.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(joinDateRaw);

            return new TrustRecord(
                Convert.ToInt64(reader["citizen_id"]),
                Convert.ToInt64(reader["district_id"]),
                Convert.ToInt64(reader["organized_count"]),
                Convert.ToInt64(reader["volunteered_count"]),
                joinDate
            );
        }
    }
}