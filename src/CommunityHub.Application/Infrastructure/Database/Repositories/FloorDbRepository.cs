using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using System.Data;
using CommunityHub.Application.Infrastructure.Connections;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class FloorDbRepository : BaseDbRepository, IFloorRepository
    {

        public FloorDbRepository(IDbSession dbSession) : base(dbSession) { }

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
                SELECT f.id as floor_id, f.number as floor_number, a.id as apartment_id, a.number as apartment_number
                FROM floor f
                LEFT JOIN apartment a ON f.id = a.floor_id
                WHERE f.building_id = @building_id
                ORDER BY f.number, a.number;");

            AddParameter(command, "@building_id", buildingId);

            // Group by floor since LEFT JOIN returns ungrouped rows for each apartment
            return ReadList(command, MapReaderToFloorWithApartment)
                .GroupBy(f => new { f.Id, f.Number })
                .Select(g =>
                {
                    var floor = new Floor(g.Key.Id, null!, g.Key.Number, new List<Apartment>());

                    var apartments = g.SelectMany(x => x.Apartments)
                                      .Select(a => new Apartment(a.Id, floor, a.Number))
                                      .ToList();

                    floor.Apartments.AddRange(apartments);
                    return floor;
                })
                .ToList();
        }

        private Floor MapReaderToFloorWithApartment(IDataReader reader)
        {
            long floorId = reader.GetInt64(reader.GetOrdinal("floor_id"));
            int floorNumber = reader.GetInt32(reader.GetOrdinal("floor_number"));

            Floor floor = new Floor(floorId, null!, floorNumber, new List<Apartment>());

            if (!reader.IsDBNull(reader.GetOrdinal("apartment_id")))
            {
                Apartment apartment = MapReaderToApartment(reader, floor);
                floor.Apartments.Add(apartment);
            }

            return floor;
        }

        private Apartment MapReaderToApartment(IDataReader reader, Floor floor)
        {
            long apartmentId = reader.GetInt64(reader.GetOrdinal("apartment_id"));
            int apartmentNumber = reader.GetInt32(reader.GetOrdinal("apartment_number"));
            return new Apartment(apartmentId, null!, apartmentNumber);
        }
    }
}