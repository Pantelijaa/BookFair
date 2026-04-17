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

        public List<Floor> GetByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT f.id, f.number, a.id, a.number
                FROM floor f
                LEFT JOIN apartment a ON f.id = a.floor_id
                WHERE f.building_id = @building_id
                ORDER BY f.number, a.number;");
            
            AddParameter(command, "@building_id", buildingId);

            var mappedData = ReadList(command, MapFloorWithApartment);

            List<Floor> allFloors = new();
            Floor? currentFloor = null;

            foreach (var rowFloor in mappedData)
            {
                if (currentFloor == null || currentFloor.Id != rowFloor.Id)
                {
                    currentFloor = rowFloor;
                    allFloors.Add(currentFloor);
                }
                else
                {
                    var apartment = rowFloor.Apartments.FirstOrDefault();
                    if (apartment != null)
                    {
                        currentFloor.Apartments.Add(apartment);
                    }
                }
            }

            return allFloors;
        }

        private Floor MapFloorWithApartment(IDataReader reader)
        {
            long floorId = reader.GetInt64(0);
            int floorNumber = reader.GetInt32(1);

            Floor floor = new Floor(floorId, null!, floorNumber, new List<Apartment>());

            if (!reader.IsDBNull(2))
            {
                long apartmentId = reader.GetInt64(2);
                int apartmentNumber = reader.GetInt32(3);
                Apartment apartment = new Apartment(apartmentId, floor, apartmentNumber);
                floor.Apartments.Add(apartment);
            }

            return floor;
        }
    }
}



