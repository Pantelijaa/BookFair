using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class ApartmentDbRepository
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
    }
}
