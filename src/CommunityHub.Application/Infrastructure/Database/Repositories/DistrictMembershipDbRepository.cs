using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictMembershipDbRepository : BaseDbRepository, IDistrictMembershipRepository
    {
        public DistrictMembershipDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Kreira novo clanstvo
        /// </summary>
        public long Insert(DistrictMembership membership)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_membership (citizen_id, district_id, join_date)
                VALUES (@citizenId, @districtId, @joinDate)
                RETURNING id");

            AddParameter(command, "@citizenId", membership.Citizen.Id);
            AddParameter(command, "@districtId", membership.District.Id);
            // Npgsql 10: DATE column expects DateOnly
            AddParameter(command, "@joinDate", DateOnly.FromDateTime(membership.JoiningDate));

            return Convert.ToInt64(command.ExecuteScalar());
        }

        /// <summary>
        /// Vraca clanstvo po citizen_id
        /// </summary>
        public DistrictMembership? GetByCitizenId(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dm.id, dm.citizen_id, dm.district_id, dm.join_date,
                       c.id, u1.id, u1.username, u1.password, u1.name, u1.surname, u1.birthday, u1.role,
                       a.id, a.number, a.street,
                       d.id, d.name, d.description, u2.id, u2.username, u2.password, u2.name, u2.surname, u2.birthday, u2.role,
                       ci.id, ci.name, co.id, co.name, co.label
                FROM district_membership dm
                JOIN citizen c ON dm.citizen_id = c.id
                JOIN users u1 ON c.user_id = u1.id
                JOIN address a ON c.address_id = a.id
                JOIN district d ON dm.district_id = d.id
                JOIN users u2 ON d.coordinator_id = u2.id
                JOIN city ci ON d.city_id = ci.id
                JOIN country co ON ci.country_id = co.id
                WHERE dm.citizen_id = @citizenId");

            AddParameter(command, "@citizenId", citizenId);
            return ReadSingle(command, MapReaderToDistrictMembership);
        }

        public List<DistrictMembership> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT dm.id, dm.citizen_id, dm.district_id, dm.join_date,
                       c.id, u1.id, u1.username, u1.password, u1.name, u1.surname, u1.birthday, u1.role,
                       a.id, a.number, a.street,
                       d.id, d.name, d.description, u2.id, u2.username, u2.password, u2.name, u2.surname, u2.birthday, u2.role,
                       ci.id, ci.name, co.id, co.name, co.label
                FROM district_membership dm
                JOIN citizen c ON dm.citizen_id = c.id
                JOIN users u1 ON c.user_id = u1.id
                JOIN address a ON c.address_id = a.id
                JOIN district d ON dm.district_id = d.id
                JOIN users u2 ON d.coordinator_id = u2.id
                JOIN city ci ON d.city_id = ci.id
                JOIN country co ON ci.country_id = co.id
                WHERE d.coordinator_id = @coordinatorId");

            AddParameter(command, "@coordinatorId", coordinatorId);
            return ReadList(command, MapReaderToDistrictMembership);
        }

        /// <summary>
        /// Briše clanstvo
        /// </summary>
        public void Delete(long membershipId)
        {
            IDbCommand command = CreateCommand("DELETE FROM district_membership WHERE id = @membershipId");
            AddParameter(command, "@membershipId", membershipId);
            command.ExecuteNonQuery();
        }

        private DistrictMembership MapReaderToDistrictMembership(IDataReader reader)
        {
            long membershipId = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            // Npgsql 10: DATE column returns DateOnly
            var joinDateRaw = reader.GetValue(3);
            DateTime joinDate = joinDateRaw is DateOnly jd ? jd.ToDateTime(TimeOnly.MinValue) : Convert.ToDateTime(joinDateRaw);

            var citizenUser = ExtractUser(reader, 5);
            var address = ExtractAddress(reader, 12);
            var city = ExtractCity(reader, 25);
            var coordinatorUser = ExtractUser(reader, 18);

            var citizen = new Citizen(reader.GetInt64(4), citizenUser, address);
            var district = new District(reader.GetInt64(15), coordinatorUser, reader.GetString(16), reader.GetString(17), null, city, new List<DistrictImage>());

            return new DistrictMembership(membershipId, citizen, district, joinDate);
        }

        private User ExtractUser(IDataReader reader, int startIndex)
        {
            Enum.TryParse(reader.GetString(startIndex + 6), true, out Role role);
            return new User(
                reader.GetInt64(startIndex),
                reader.GetString(startIndex + 1),
                reader.GetString(startIndex + 2),
                reader.GetString(startIndex + 3),
                reader.GetString(startIndex + 4),
                (reader.GetValue(startIndex + 5) is DateOnly bd ? bd.ToDateTime(TimeOnly.MinValue) : Convert.ToDateTime(reader.GetValue(startIndex + 5))),
                role
            );
        }

        private Address ExtractAddress(IDataReader reader, int startIndex)
        {
            long addressId = reader.GetInt64(startIndex);
            int addressNumber = reader.GetInt32(startIndex + 1);
            string streetName = reader.GetString(startIndex + 2);
            return new Address(addressId, streetName, addressNumber);
        }

        private City ExtractCity(IDataReader reader, int startIndex)
        {
            long countryId = reader.GetInt64(startIndex + 2);
            string countryName = reader.GetString(startIndex + 3);
            string countryLabel = reader.GetString(startIndex + 4);
            var country = new Country(countryId, countryName, countryLabel);

            long cityId = reader.GetInt64(startIndex);
            string cityName = reader.GetString(startIndex + 1);
            return new City(cityId, cityName, country);
        }
    }
}