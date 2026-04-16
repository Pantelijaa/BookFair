using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class FloorDbRepository : BaseDbRepository, IFloorRepository
    {
        
        public FloorDbRepository(IUnitOfWork uow) : base(uow) {}

        public long Insert(Floor floor, long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO floor (building_id, number)
                VALUES (@building_id, @number)
                RETURNING id;");
            
            AddParameter(command, "@building_id", buildingId);
            AddParameter(command, "@number", floor.Number);

            return Convert.ToInt64(command.ExecuteScalar());
        }
    }
}



