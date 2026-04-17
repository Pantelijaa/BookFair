using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictAccessRequestDbRepository : BaseDbRepository, IDistrictAccessRequestRepository
    {
        private readonly IDistrictRepository _districtRepo;
        private readonly ICitizenRepository _citizenRepo;

        public DistrictAccessRequestDbRepository(
            IUnitOfWork uow,
            IDistrictRepository districtRepo,
            ICitizenRepository citizenRepo) : base(uow)
        {
                        _districtRepo = districtRepo;
            _citizenRepo = citizenRepo;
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

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// Vraca zahtev po ID-u
        /// </summary>
        public DistrictAccessRequest? GetById(long requestId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, district_id, created_at, status, rejection_reason
                FROM district_access_request
                WHERE id = @requestId");

            AddParameter(command, "@requestId", requestId);

            return ReadSingle<DistrictAccessRequest?>(command, reader =>
            {
                long id = reader.GetInt64(0);
                long citizenId = reader.GetInt64(1);
                long districtId = reader.GetInt64(2);
                DateTime createdAt = reader.GetDateTime(3);
                string statusString = reader.GetString(4);
                string? rejectionReason = reader.IsDBNull(5) ? null : reader.GetString(5);

                var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
                var district = _districtRepo.GetById(districtId);
                var status = Enum.Parse<DistrictAccessRequestStatus>(statusString, true);

                return new DistrictAccessRequest(id, citizen, district, status, createdAt, rejectionReason);
            });
        }

        public List<DistrictAccessRequest> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT r.id, r.citizen_id, r.district_id, r.created_at, r.status, r.rejection_reason
                FROM district_access_request r
                JOIN district d ON r.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY r.created_at DESC");

            AddParameter(command, "@coordinatorId", coordinatorId);

            return ReadList<DistrictAccessRequest>(command, reader =>
            {
                long id = reader.GetInt64(0);
                long citizenId = reader.GetInt64(1);
                long districtId = reader.GetInt64(2);
                DateTime createdAt = reader.GetDateTime(3);
                string statusString = reader.GetString(4);
                string? rejectionReason = reader.IsDBNull(5) ? null : reader.GetString(5);

                var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
                var district = _districtRepo.GetById(districtId);
                var status = Enum.Parse<DistrictAccessRequestStatus>(statusString, true);

                return new DistrictAccessRequest(id, citizen, district, status, createdAt, rejectionReason);
            });
        }

        /// <summary>
        /// Briše zahtev
        /// </summary>
        public bool Delete(long requestId)
        {
            IDbCommand command = CreateCommand("DELETE FROM district_access_request WHERE id = @requestId");
            AddParameter(command, "@requestId", requestId);
            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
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
        public List<DistrictAccessRequest> GetByCitizenId(long citizenId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT id, citizen_id, district_id, created_at, status, rejection_reason
                FROM district_access_request
                WHERE citizen_id = @citizenId
                ORDER BY created_at DESC");

            AddParameter(command, "@citizenId", citizenId);

            return ReadList<DistrictAccessRequest>(command, reader =>
            {
                long id = reader.GetInt64(0);
                long cId = reader.GetInt64(1);
                long districtId = reader.GetInt64(2);
                DateTime createdAt = reader.GetDateTime(3);
                string statusString = reader.GetString(4);
                string? rejectionReason = reader.IsDBNull(5) ? null : reader.GetString(5);

                var citizen = _citizenRepo.GetByIdWithAddress(cId);
                var district = _districtRepo.GetById(districtId);
                var status = Enum.Parse<DistrictAccessRequestStatus>(statusString, true);

                return new DistrictAccessRequest(id, citizen, district, status, createdAt, rejectionReason);
            });
        }
    }
}

