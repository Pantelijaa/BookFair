using CommunityHub.Application.Core.Domain;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class CitizenDbRepository : BaseDbRepository, ICitizenRepository
    {


        public CitizenDbRepository(
            IDbSession dbSession) : base(dbSession)
        {

        }

        /// <summary>
        /// Maps data reader to Citizen entity with related User and Address
        /// </summary>
        private Citizen MapReaderToCitizen(IDataReader reader)
        {
            long citizenId = reader.GetInt64(0);
            long? currentDistrictId = reader.IsDBNull(3) ? null : reader.GetInt64(3);
            var user = ReadUser(reader, startIndex: 4);
            var address = ReadAddress(reader, startIndex: 11);
            return new Citizen(citizenId, user, address, currentDistrictId);
        }

        private static User ReadUser(IDataReader reader, int startIndex)
        {
            long userId = reader.GetInt64(startIndex);
            string username = reader.GetString(startIndex + 1);
            string password = reader.GetString(startIndex + 2);
            string name = reader.GetString(startIndex + 3);
            string surname = reader.GetString(startIndex + 4);
            DateTime birthday = reader.GetDateTime(startIndex + 5);
            var role = Enum.Parse<Role>(reader.GetString(startIndex + 6));
            return new User(userId, username, password, name, surname, birthday, role);
        }

        private static Address ReadAddress(IDataReader reader, int startIndex)
        {
            long addressId = reader.GetInt64(startIndex);
            string street = reader.GetString(startIndex + 1);
            int number = reader.GetInt32(startIndex + 2);
            return new Address(addressId, street, number);
        }

        /// <summary>
        /// Vraca gradanina po ID-u sa ucitanom adresom
        /// </summary>
        public Citizen? GetByIdWithAddress(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT c.id, c.user_id, c.address_id, c.current_district_id,
                       u.id, u.username, u.password, u.name, u.surname, u.birthday, u.role,
                       a.id, a.street, a.number
                FROM citizen c
                JOIN users u ON c.user_id = u.id
                JOIN address a ON c.address_id = a.id
                WHERE c.id = @citizenId");

            AddParameter(command, "@citizenId", citizenId);

            return ReadSingle<Citizen?>(command, MapReaderToCitizen);
        }

        /// <summary>
        /// Vraca gradanina po User ID-u
        /// </summary>
        public Citizen? GetByUserId(long userId)
        {
            IDbCommand command = CreateCommand("SELECT id FROM citizen WHERE user_id = @userId");
            AddParameter(command, "@userId", userId);

            var result = command.ExecuteScalar();
            if (result == null)
                return null;

            long citizenId = Convert.ToInt64(result);
            return GetByIdWithAddress(citizenId);
        }


        /// <summary>
        /// Ažurira CurrentDistrictId gradanina
        /// </summary>
        public void UpdateCurrentDistrict(long citizenId, long districtId)
        {
            IDbCommand command = CreateCommand("UPDATE citizen SET current_district_id = @districtId WHERE id = @citizenId");
            AddParameter(command, "@districtId", districtId);
            AddParameter(command, "@citizenId", citizenId);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Kreira novog gradanina
        /// </summary>
        public long Insert(Citizen citizen)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO citizen (user_id, address_id, current_district_id)
                VALUES (@userId, @addressId, @currentDistrictId)
                RETURNING id");

            AddParameter(command, "@userId", citizen.User.Id);
            AddParameter(command, "@addressId", citizen.AddressId);
            AddParameter(command, "@currentDistrictId", citizen.CurrentDistrictId);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }
    }
}