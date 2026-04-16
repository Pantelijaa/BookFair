using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class DistrictAccessRequestDbRepository : IDistrictAccessRequestRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly IDistrictRepository _districtRepo;
        private readonly ICitizenRepository _citizenRepo;

        public DistrictAccessRequestDbRepository(
            IUnitOfWork uow,
            IDistrictRepository districtRepo,
            ICitizenRepository citizenRepo)
        {
            _uow = uow;
            _districtRepo = districtRepo;
            _citizenRepo = citizenRepo;
        }

        /// <summary>
        /// Kreira novi zahtev za pristup kvartu
        /// </summary>
        public long Insert(DistrictAccessRequest request)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
                INSERT INTO district_access_request (citizen_id, district_id, created_at, status, rejection_reason)
                VALUES (@citizenId, @districtId, @createdAt, @status::access_request_status, @rejectionReason)
                RETURNING id";

            var citizenIdParam = command.CreateParameter();
            citizenIdParam.ParameterName = "@citizenId";
            citizenIdParam.Value = request.Citizen.Id;
            command.Parameters.Add(citizenIdParam);

            var districtIdParam = command.CreateParameter();
            districtIdParam.ParameterName = "@districtId";
            districtIdParam.Value = request.District.Id;
            command.Parameters.Add(districtIdParam);

            var createdAtParam = command.CreateParameter();
            createdAtParam.ParameterName = "@createdAt";
            createdAtParam.Value = request.CreatedAt;
            command.Parameters.Add(createdAtParam);

            var statusParam = command.CreateParameter();
            statusParam.ParameterName = "@status";
            statusParam.Value = request.Status.ToString().ToLower();
            command.Parameters.Add(statusParam);

            var rejectionReasonParam = command.CreateParameter();
            rejectionReasonParam.ParameterName = "@rejectionReason";
            rejectionReasonParam.Value = (object?)request.RejectionReason ?? DBNull.Value;
            command.Parameters.Add(rejectionReasonParam);

            var result = command.ExecuteScalar();
            return Convert.ToInt64(result);
        }

        /// <summary>
        /// Vraća zahtev po ID-u
        /// </summary>
        public DistrictAccessRequest? GetById(long requestId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT id, citizen_id, district_id, created_at, status, rejection_reason
                FROM district_access_request
                WHERE id = @requestId";

            var param = command.CreateParameter();
            param.ParameterName = "@requestId";
            param.Value = requestId;
            command.Parameters.Add(param);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;

            long id = reader.GetInt64(0);
            long citizenId = reader.GetInt64(1);
            long districtId = reader.GetInt64(2);
            DateTime createdAt = reader.GetDateTime(3);
            string statusString = reader.GetString(4);
            string? rejectionReason = reader.IsDBNull(5) ? null : reader.GetString(5);
            
            reader.Close();

            var citizen = _citizenRepo.GetByIdWithAddress(citizenId);
            var district = _districtRepo.GetById(districtId);
            var status = Enum.Parse<DistrictAccessRequestStatus>(statusString, true);

            return new DistrictAccessRequest(id, citizen, district, status, createdAt, rejectionReason);
        }

        public List<DistrictAccessRequest> GetByCoordinatorId(long coordinatorId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT r.id, r.citizen_id, r.district_id, r.created_at, r.status, r.rejection_reason
                FROM district_access_request r
                JOIN district d ON r.district_id = d.id
                WHERE d.coordinator_id = @coordinatorId
                ORDER BY r.created_at DESC";

            var param = command.CreateParameter();
            param.ParameterName = "@coordinatorId";
            param.Value = coordinatorId;
            command.Parameters.Add(param);

            var requests = new List<DistrictAccessRequest>();
            using var reader = command.ExecuteReader();
            var requestData = new List<(long id, long citizenId, long districtId, DateTime createdAt, string status, string? rejectionReason)>();
            
            while (reader.Read())
            {
                requestData.Add((
                    reader.GetInt64(0),
                    reader.GetInt64(1),
                    reader.GetInt64(2),
                    reader.GetDateTime(3),
                    reader.GetString(4),
                    reader.IsDBNull(5) ? null : reader.GetString(5)
                ));
            }
            reader.Close();

            foreach (var data in requestData)
            {
                var citizen = _citizenRepo.GetByIdWithAddress(data.citizenId);
                var district = _districtRepo.GetById(data.districtId);
                var status = Enum.Parse<DistrictAccessRequestStatus>(data.status, true);
                var request = new DistrictAccessRequest(data.id, citizen, district, status, data.createdAt, data.rejectionReason);
                requests.Add(request);
            }
            
            return requests;

        }

        /// <summary>
        /// Briše zahtev
        /// </summary>
        public bool Delete(long requestId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = "DELETE FROM district_access_request WHERE id = @requestId";

            var param = command.CreateParameter();
            param.ParameterName = "@requestId";
            param.Value = requestId;
            command.Parameters.Add(param);

            int rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        /// <summary>
        /// Ažurira status zahteva
        /// </summary>
        public void UpdateStatus(long requestId, DistrictAccessRequestStatus status, string? rejectionReason = null)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            command.Transaction = _uow.Transaction;
            command.CommandText = @"
                UPDATE district_access_request 
                SET status = @status::access_request_status, 
                    rejection_reason = @rejectionReason
                WHERE id = @requestId";

            var requestIdParam = command.CreateParameter();
            requestIdParam.ParameterName = "@requestId";
            requestIdParam.Value = requestId;
            command.Parameters.Add(requestIdParam);

            var statusParam = command.CreateParameter();
            statusParam.ParameterName = "@status";
            statusParam.Value = status.ToString().ToLower();
            command.Parameters.Add(statusParam);

            var reasonParam = command.CreateParameter();
            reasonParam.ParameterName = "@rejectionReason";
            reasonParam.Value = (object?)rejectionReason ?? DBNull.Value;
            command.Parameters.Add(reasonParam);

            command.ExecuteNonQuery();
        }
        public List<DistrictAccessRequest> GetByCitizenId(long citizenId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            // SQL upit filtrira po citizen_id
            command.CommandText = @"
        SELECT id, citizen_id, district_id, created_at, status, rejection_reason
        FROM district_access_request
        WHERE citizen_id = @citizenId
        ORDER BY created_at DESC";

            var param = command.CreateParameter();
            param.ParameterName = "@citizenId";
            param.Value = citizenId;
            command.Parameters.Add(param);

            var requests = new List<DistrictAccessRequest>();
            using var reader = command.ExecuteReader();

            // Prvo kupimo sirove podatke da ne bismo držali Reader otvoren dok pozivamo druge repozitorijume
            var requestData = new List<(long id, long citizenId, long districtId, DateTime createdAt, string status, string? rejectionReason)>();

            while (reader.Read())
            {
                requestData.Add((
                    reader.GetInt64(0),
                    reader.GetInt64(1),
                    reader.GetInt64(2),
                    reader.GetDateTime(3),
                    reader.GetString(4),
                    reader.IsDBNull(5) ? null : reader.GetString(5)
                ));
            }
            reader.Close();

            // Sada "sklapamo" objekte (pozivamo citizen i district repo kao u tvom ostatku koda)
            foreach (var data in requestData)
            {
                var citizen = _citizenRepo.GetByIdWithAddress(data.citizenId);
                var district = _districtRepo.GetById(data.districtId);
                var status = Enum.Parse<DistrictAccessRequestStatus>(data.status, true);

                var request = new DistrictAccessRequest(data.id, citizen, district, status, data.createdAt, data.rejectionReason);
                requests.Add(request);
            }

            return requests;
        }
    }
}