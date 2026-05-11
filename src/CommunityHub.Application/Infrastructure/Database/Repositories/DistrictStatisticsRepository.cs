using CommunityHub.Application.Core.Domain;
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

        public List<DistrictCitizenStatistics> GetCitizenStatisticsByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT 
                    d.id, d.name, d.description, d.city_id, d.budget, d.coordinator_id,
                    u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                    ci.id, ci.name,
                    co.id, co.name, co.label,
                    COUNT(CASE WHEN (CURRENT_DATE - dm.join_date) < INTERVAL '30 days' THEN 1 END) as new_citizens,
                    COUNT(CASE WHEN dm.last_activity_date > CURRENT_DATE - INTERVAL '30 days' THEN 1 END) as active_citizens,
                    COUNT(CASE WHEN dm.last_activity_date IS NULL OR dm.last_activity_date <= CURRENT_DATE - INTERVAL '30 days' THEN 1 END) as inactive_citizens,
                    COUNT(CASE WHEN dm.is_prominent THEN 1 END) as prominent_citizens,
                    COUNT(CASE WHEN dm.is_trusted THEN 1 END) as trusted_citizens
                FROM district d
                LEFT JOIN district_membership dm ON d.id = dm.district_id
                JOIN users u ON d.coordinator_id = u.id
                JOIN city ci ON d.city_id = ci.id
                JOIN country co ON ci.country_id = co.id
                WHERE d.coordinator_id = @coordinatorId
                GROUP BY d.id, d.name, d.description, d.city_id, d.budget, d.coordinator_id,
                         u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                         ci.id, ci.name, co.id, co.name, co.label");

            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList(command, MapReaderToEntity);
        }

        private DistrictCitizenStatistics MapReaderToEntity(IDataReader reader)
        {
            var coordinator = ExtractCoordinator(reader, 6);
            var city = ExtractCity(reader, 13);
            var district = ExtractDistrict(reader, 0, coordinator, city);
            var statistics = ExtractStatistics(reader, 18);

            return new DistrictCitizenStatistics(
                district,
                coordinator,
                statistics.NewCitizens,
                statistics.ActiveCitizens,
                statistics.InactiveCitizens,
                statistics.ProminentCitizens,
                statistics.TrustedCitizens
            );
        }

        private User ExtractCoordinator(IDataReader reader, int startIndex)
        {
            Enum.TryParse(reader.GetString(startIndex + 6), true, out Role role);
            return new User(
                reader.GetInt64(startIndex),
                reader.GetString(startIndex + 1),
                reader.GetString(startIndex + 2),
                reader.GetString(startIndex + 3),
                reader.GetString(startIndex + 4),
                reader.GetDateTime(startIndex + 5),
                role
            );
        }

        private City ExtractCity(IDataReader reader, int startIndex)
        {
            var country = new Country(
                reader.GetInt64(startIndex + 2),
                reader.GetString(startIndex + 3),
                reader.GetString(startIndex + 4)
            );

            return new City(
                reader.GetInt64(startIndex),
                reader.GetString(startIndex + 1),
                country
            );
        }

        private District ExtractDistrict(IDataReader reader, int startIndex, User coordinator, City city)
        {
            return new District(
                reader.GetInt64(startIndex),
                coordinator,
                reader.GetString(startIndex + 1),
                reader.GetString(startIndex + 3),
                null,
                city,
                new List<DistrictImage>()
            );
        }

        private (int NewCitizens, int ActiveCitizens, int InactiveCitizens, int ProminentCitizens, int TrustedCitizens) ExtractStatistics(IDataReader reader, int startIndex)
        {
            return (
                NewCitizens: reader.IsDBNull(startIndex) ? 0 : reader.GetInt32(startIndex),
                ActiveCitizens: reader.IsDBNull(startIndex + 1) ? 0 : reader.GetInt32(startIndex + 1),
                InactiveCitizens: reader.IsDBNull(startIndex + 2) ? 0 : reader.GetInt32(startIndex + 2),
                ProminentCitizens: reader.IsDBNull(startIndex + 3) ? 0 : reader.GetInt32(startIndex + 3),
                TrustedCitizens: reader.IsDBNull(startIndex + 4) ? 0 : reader.GetInt32(startIndex + 4)
            );
        }
    }
}
