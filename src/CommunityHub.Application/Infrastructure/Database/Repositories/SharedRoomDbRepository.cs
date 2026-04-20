using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class SharedRoomDbRepository : BaseDbRepository, ISharedRoomRepository
    {
        public SharedRoomDbRepository(IUnitOfWork uow) : base(uow) { }

        public long Insert(SharedRoom sharedRoom)
        {
            IDbCommand command = CreateCommand(@"
                INSERT INTO shared_room (name, description, floor_id, building_id, rent_type)
                VALUES (@name, @description, @floor_id, @building_id, @rent_type)
                RETURNING id;");
            AddParameter(command, "@name", sharedRoom.Name);
            AddParameter(command, "@description", sharedRoom.Description);
            AddParameter(command, "@floor_id", sharedRoom.Floor.Id);
            AddParameter(command, "@building_id", sharedRoom.Building.Id);
            AddParameter(command, "@rent_type", sharedRoom.RentType.ToString());
            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt64(result);
            }
            throw new Exception("Failed to insert Shared Room");
        }
    }
}
