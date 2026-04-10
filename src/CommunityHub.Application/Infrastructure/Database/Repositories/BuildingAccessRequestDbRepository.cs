using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingAccessRequestDbRepository
    {
        private readonly IUnitOfWork _uow;

        public BuildingAccessRequestDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Mapiranje između stringa u bazi i C# enuma
        // Baza čuva: 'pending', 'approved', 'rejected'
        // C# enum: PendingApproval, Accepted, Rejected
        private static AccessRequestStatus ParseStatus(string status) => status switch
        {
            "pending" => AccessRequestStatus.PendingApproval,
            "approved" => AccessRequestStatus.Accepted,
            "rejected" => AccessRequestStatus.Rejected,
            _ => throw new ArgumentException($"Nepoznat status: {status}")
        };

        private static string StatusToString(AccessRequestStatus status) => status switch
        {
            AccessRequestStatus.PendingApproval => "pending",
            AccessRequestStatus.Accepted => "approved",
            AccessRequestStatus.Rejected => "rejected",
            _ => throw new ArgumentException($"Nepoznat status: {status}")
        };

        // Upisuje novi zahtev u bazu i vraća dodijeljeni ID
        public long Insert(BuildingAccessRequest request)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                INSERT INTO building_access_request 
                    (user_id, building_id, apartment_number, created_at, status, rejection_reason)
                VALUES 
                    (@userId, @buildingId, @apartmentNumber, @createdAt, @status::access_request_status, @rejectionReason)
                RETURNING id;";

            IDbDataParameter userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = request.Resident.Id;
            command.Parameters.Add(userIdParam);

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = request.Building.Id;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@apartmentNumber";
            apartmentNumberParam.Value = request.ApartmentNumber;
            command.Parameters.Add(apartmentNumberParam);

            IDbDataParameter createdAtParam = command.CreateParameter();
            createdAtParam.ParameterName = "@createdAt";
            createdAtParam.Value = request.CreatedAt.ToDateTime(TimeOnly.MinValue);
            command.Parameters.Add(createdAtParam);

            IDbDataParameter statusParam = command.CreateParameter();
            statusParam.ParameterName = "@status";
            statusParam.Value = StatusToString(request.Status);
            command.Parameters.Add(statusParam);

            IDbDataParameter rejectionReasonParam = command.CreateParameter();
            rejectionReasonParam.ParameterName = "@rejectionReason";
            rejectionReasonParam.Value = (object?)request.RejectionReason ?? DBNull.Value;
            command.Parameters.Add(rejectionReasonParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }
    }
}
