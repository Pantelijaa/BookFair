using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class FloorDbRepository : IFloorRepository
    {
        private readonly IUnitOfWork _uow;

        public FloorDbRepository(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public long Insert(Floor floor, long buildingId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }
            command.CommandText = @"
                INSERT INTO floor (building_id, number)
                VALUES (@building_id, @number)
                RETURNING id;";
            
            IDbDataParameter buildingIdParam = command.CreateParameter();
            buildingIdParam.ParameterName = "@building_id";
            buildingIdParam.Value = buildingId;
            command.Parameters.Add(buildingIdParam);

            IDbDataParameter floorNumberParam = command.CreateParameter();
            floorNumberParam.ParameterName = "@number";
            floorNumberParam.Value = floor.Number;
            command.Parameters.Add(floorNumberParam);

            return Convert.ToInt64(command.ExecuteScalar());
        }
    }
}

