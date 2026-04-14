using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingMembershipDbRepository
    {
        private readonly IUnitOfWork _uow;

        public BuildingMembershipDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }
            
        // Upisuje novo članstvo u bazu i vraća dodijeljeni ID
        public long Insert(BuildingMembership membership)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                INSERT INTO building_membership 
                    (user_id, building_id, floor_number, apartment_number, join_date)
                VALUES 
                    (@userId, @buildingId, @floorNumber, @apartmentNumber, @joinDate)
                RETURNING id;";

            IDbDataParameter userIdParam = command.CreateParameter();
            userIdParam.ParameterName = "@userId";
            userIdParam.Value = membership.Resident.Id;
            command.Parameters.Add(userIdParam);

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = membership.Building.Id;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@floorNumber";
            floorNumberParam.Value = membership.FloorNumber;
            command.Parameters.Add(floorNumberParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@apartmentNumber";
            apartmentNumberParam.Value = membership.ApartmentNumber;
            command.Parameters.Add(apartmentNumberParam);

            IDbDataParameter joinDateParam = command.CreateParameter();
            joinDateParam.ParameterName = "@joinDate";
            joinDateParam.Value = membership.JoinDate.ToDateTime(TimeOnly.MinValue);
            command.Parameters.Add(joinDateParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }

        public bool IsApartmentOccupied(long buildingId, int apartmentNumber)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                SELECT COUNT(*) FROM building_membership
                WHERE building_id = @buildingId AND apartment_number = @apartmentNumber";

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter aptParam = command.CreateParameter();
            aptParam.ParameterName = "@apartmentNumber";
            aptParam.Value = apartmentNumber;
            command.Parameters.Add(aptParam);

            long count = Convert.ToInt64(command.ExecuteScalar());
            return count > 0;
        }
    }
}