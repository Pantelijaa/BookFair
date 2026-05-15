using CommunityHub.Application.Core.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictAccessRequestDbRepository : BaseDbRepository, IDistrictAccessRequestRepository
    {
        public DistrictAccessRequestDbRepository(IDbSession dbSession) : base(dbSession)
        {
        }

        /// <summary>
        /// Kreira novi zahtev za pristup kvartu
        /// </summary>
        public long Insert(DistrictAccessRequest request)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO district_access_request (citizen_id, district_id, created_at, status, rejection_reason)
                VALUES (@citizenId, @districtId, @createdAt, @status::access_request_status, @rejectionReason)
                RETURNING id");

            AddParameter(command, "@citizenId", request.Citizen.Id);
            AddParameter(command, "@districtId", request.District.Id);
            AddParameter(command, "@createdAt", request.CreatedAt);
            AddParameter(command, "@status", request.Status.ToString().ToLower());
            AddParameter(command, "@rejectionReason", request.RejectionReason);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        /// <summary>
        /// Vraca zahtev po ID-u
        /// </summary>
        public DistrictAccessRequest? GetById(long requestId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT r.id, r.citizen_id, r.district_id, r.created_at, r.status, r.rejection_reason,
                       c.id, u1.id, u1.username, u1.password, u1.name, u1.surname, u1.birthday, u1.role,
                       a.id, a.number, a.street,
                       ci.id, ci.name, co.id, co.name, co.label,
                       d.id, d.name, d.description, u2.id, u2.username, u2.password, u2.name, u2.surname, u2.birthday, u2.role
                FROM district_access_request r
                JOIN citizen c ON r.citizen_id = c.id
                JOIN users u1 ON c.user_id = u1.id
                JOIN address a ON c.address_id = a.id
                JOIN district d ON r.district_id = d.id
                JOIN city ci ON d.city_id = ci.id
                JOIN country co ON ci.country_id = co.id
                JOIN users u2 ON d.coordinator_id = u2.id
                WHERE r.id = @requestId");

            AddParameter(command, "@requestId", requestId);
            return ReadSingle(command, MapReaderToEntity);
        }

        public List<DistrictAccessRequest> GetByCitizenId(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT r.id, r.citizen_id, r.district_id, r.created_at, r.status, r.rejection_reason,
                       c.id, u1.id, u1.username, u1.password, u1.name, u1.surname, u1.birthday, u1.role,
                       a.id, a.number, a.street,
                       ci.id, ci.name, co.id, co.name, co.label,
                       d.id, d.name, d.description, u2.id, u2.username, u2.password, u2.name, u2.surname, u2.birthday, u2.role
                FROM district_access_request r
                JOIN citizen c ON r.citizen_id = c.id
                JOIN users u1 ON c.user_id = u1.id
                JOIN address a ON c.address_id = a.id
                JOIN district d ON r.district_id = d.id
                JOIN city ci ON d.city_id = ci.id
                JOIN country co ON ci.country_id = co.id
                JOIN users u2 ON d.coordinator_id = u2.id
                WHERE r.citizen_id = @citizenId
                ORDER BY r.created_at DESC");

            AddParameter(command, "@citizenId", citizenId);
            return ReadList(command, MapReaderToEntity);
        }

        public List<DistrictAccessRequest> GetByCoordinatorId(long coordinatorId, string? statusFilter = null, string sortOrder = "desc")
        {
            var baseQuery = @"
        SELECT r.id, r.citizen_id, r.district_id, r.created_at, r.status, r.rejection_reason,
               c.id, u1.id, u1.username, u1.password, u1.name, u1.surname, u1.birthday, u1.role,
               a.id, a.number, a.street,
               ci.id, ci.name, co.id, co.name, co.label,
               d.id, d.name, d.description, u2.id, u2.username, u2.password, u2.name, u2.surname, u2.birthday, u2.role
        FROM district_access_request r
        JOIN citizen c ON r.citizen_id = c.id
        JOIN users u1 ON c.user_id = u1.id
        JOIN address a ON c.address_id = a.id
        JOIN district d ON r.district_id = d.id
        JOIN city ci ON d.city_id = ci.id
        JOIN country co ON ci.country_id = co.id
        JOIN users u2 ON d.coordinator_id = u2.id
        WHERE d.coordinator_id = @coordinatorId";

            var command = CreateCommand(baseQuery + BuildWhereClause(statusFilter) + BuildOrderBy(sortOrder));
            AddParameter(command, "@coordinatorId", coordinatorId);

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                AddParameter(command, "@status", statusFilter.ToLower());
            }

            return ReadList(command, MapReaderToEntity);
        }

        private string BuildWhereClause(string? statusFilter)
        {
            return !string.IsNullOrEmpty(statusFilter) && statusFilter != "All"
                ? " AND r.status = @status::access_request_status"
                : string.Empty;
        }

        private string BuildOrderBy(string sortOrder)
        {
            return sortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase)
                ? " ORDER BY r.created_at ASC"
                : " ORDER BY r.created_at DESC";
        }

        /// <summary>
        /// Briše zahtev
        /// </summary>
        public bool Delete(long requestId)
        {
            IDbCommand command = CreateCommand("DELETE FROM district_access_request WHERE id = @requestId");
            AddParameter(command, "@requestId", requestId);
            return command.ExecuteNonQuery() > 0;
        }

        /// <summary>
        /// Ažurira status zahteva
        /// </summary>
        public void UpdateStatus(long requestId, DistrictAccessRequestStatus status, string? rejectionReason = null)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE district_access_request 
                SET status = @status::access_request_status, 
                    rejection_reason = @rejectionReason
                WHERE id = @requestId");

            AddParameter(command, "@requestId", requestId);
            AddParameter(command, "@status", status.ToString().ToLower());
            AddParameter(command, "@rejectionReason", rejectionReason);

            command.ExecuteNonQuery();
        }

        private DistrictAccessRequest MapReaderToEntity(IDataReader reader)
        {
            var (requestId, createdAt, statusString, rejectionReason) = ExtractRequestData(reader);
            var citizenUser = ExtractUser(reader, 7);
            var address = ExtractAddress(reader, 14);
            var city = ExtractCity(reader, 17);
            var coordinatorUser = ExtractUser(reader, 25);

            // Build objects
            var citizen = new Citizen(reader.GetInt64(6), citizenUser, address);
            var district = new District(reader.GetInt64(22), coordinatorUser, reader.GetString(23), reader.GetString(24), null, city, new List<DistrictImage>());

            var status = Enum.Parse<DistrictAccessRequestStatus>(statusString, true);
            return new DistrictAccessRequest(requestId, citizen, district, status, createdAt, rejectionReason);
        }

        private (long id, DateTime createdAt, string status, string? rejectionReason) ExtractRequestData(IDataReader reader)
            => (reader.GetInt64(0), (reader.GetValue(3) is DateOnly dca ? dca.ToDateTime(TimeOnly.MinValue) : Convert.ToDateTime(reader.GetValue(3))), reader.GetString(4), reader.IsDBNull(5) ? null : reader.GetString(5));

        private User ExtractUser(IDataReader reader, int startIndex)
        {
            Enum.TryParse(reader.GetString(startIndex + 6), true, out Role role);
            return new User(
                reader.GetInt64(startIndex),
                reader.GetString(startIndex + 1),
                reader.GetString(startIndex + 2),
                reader.GetString(startIndex + 3),
                reader.GetString(startIndex + 4),
                (reader.GetValue(startIndex + 5) is DateOnly bdr ? bdr.ToDateTime(TimeOnly.MinValue) : Convert.ToDateTime(reader.GetValue(startIndex + 5))),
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

