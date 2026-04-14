using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ApartmentDbRepository : IApartmentRepository
    {
        private readonly IUnitOfWork _uow;

        public ApartmentDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public void Insert(Apartment apt, long floorId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO apartment (floor_id, number)
                VALUES (@floor_id, @number);";

            IDbDataParameter floorIdParam = command.CreateParameter();
            floorIdParam.ParameterName = "@floor_id";
            floorIdParam.Value = floorId;
            command.Parameters.Add(floorIdParam);

            IDbDataParameter apartmentNumberParam = command.CreateParameter();
            apartmentNumberParam.ParameterName = "@number";
            apartmentNumberParam.Value = apt.Number;
            command.Parameters.Add(apartmentNumberParam);

            command.ExecuteNonQuery();
        }

        public int? GetFloorNumber(long buildingId, int apartmentNumber)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                SELECT f.number
                FROM apartment a
                JOIN floor f ON a.floor_id = f.id
                WHERE f.building_id = @buildingId AND a.number = @apartmentNumber;";

            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@buildingId";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter aptNumberParam = command.CreateParameter();
            aptNumberParam.ParameterName = "@apartmentNumber";
            aptNumberParam.Value = apartmentNumber;
            command.Parameters.Add(aptNumberParam);

            object? result = command.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return null;
        }
    }
}

