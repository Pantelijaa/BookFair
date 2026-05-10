using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictStatisticsRepository : BaseDbRepository, IDistrictStatisticsRepository
    {
        public DistrictStatisticsRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        public List<DistrictCitizenStatisticsDto> GetCitizenStatisticsByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    d.id as district_id,
                    d.name as district_name,
                    d.coordinator_id,
                    COUNT(CASE WHEN (CURRENT_DATE - dm.join_date) < INTERVAL '30 days' THEN 1 END) as new_citizens,
                    COUNT(CASE WHEN dm.last_activity_date > CURRENT_DATE - INTERVAL '30 days' THEN 1 END) as active_citizens,
                    COUNT(CASE WHEN dm.last_activity_date IS NULL OR dm.last_activity_date <= CURRENT_DATE - INTERVAL '30 days' THEN 1 END) as inactive_citizens,
                    COUNT(CASE WHEN dm.is_prominent THEN 1 END) as prominent_citizens,
                    COUNT(CASE WHEN dm.is_trusted THEN 1 END) as trusted_citizens
                FROM district d
                LEFT JOIN district_membership dm ON d.id = dm.district_id
                WHERE d.coordinator_id = @coordinatorId
                GROUP BY d.id, d.name, d.coordinator_id");

            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList(command, MapReaderToEntity);
        }

        private DistrictCitizenStatisticsDto MapReaderToEntity(IDataReader reader)
        {
            return new DistrictCitizenStatisticsDto
            {
                DistrictId = reader.GetInt64(0),
                DistrictName = reader.GetString(1),
                CoordinatorId = reader.GetInt64(2),
                NewCitizens = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                ActiveCitizens = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                InactiveCitizens = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                ProminentCitizens = reader.IsDBNull(6) ? 0 : reader.GetInt32(6),
                TrustedCitizens = reader.IsDBNull(7) ? 0 : reader.GetInt32(7)
            };
        }
    }
}
