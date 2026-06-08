using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingManagerDbRepository : BaseDbRepository, IBuildingManagerRepository
    {
        public BuildingManagerDbRepository(IDbSession dbSession) : base(dbSession) { }

        public BuildingManager? GetById(long managerId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    u.id, u.name, u.surname,
                    a.id          AS assembly_id,
                    a.scheduled_time,
                    a.status::assembly_status AS assembly_status,
                    a.building_id,
                    b.id          AS held_at_building_id,
                    b.number_of_floors,
                    ba.id         AS building_address_id,
                    ba.street     AS building_address_street,
                    ba.number     AS building_address_number
                FROM users u
                LEFT JOIN assembly a
                       ON a.status IN ('Scheduled'::assembly_status, 'Confirmed'::assembly_status)
                LEFT JOIN building b  ON a.building_id = b.id AND b.manager_id = u.id
                LEFT JOIN address  ba ON b.address_id  = ba.id
                WHERE u.id = @manager_id");

            AddParameter(command, "@manager_id", managerId);

            return ReadSingleGrouped(
                command,
                MapReaderToBuildingManager,
                MapReaderToAssembly,
                (manager, assemblies) => manager.Assemblies.AddRange(assemblies)
            );
        }

        private BuildingManager MapReaderToBuildingManager(IDataReader reader)
        {
            long id       = Convert.ToInt64(reader["id"]);
            string name    = reader["name"].ToString()!;
            string surname = reader["surname"].ToString()!;

            return new BuildingManager(id, name, surname, new List<Assembly>());
        }

        private Assembly? MapReaderToAssembly(IDataReader reader, BuildingManager manager)
        {
            if (reader["assembly_id"] == DBNull.Value)
                return null;

            long assemblyId = Convert.ToInt64(reader["assembly_id"]);

            if (manager.Assemblies.Any(a => a.Id == assemblyId))
                return null;

            DateTime scheduledTime = Convert.ToDateTime(reader["scheduled_time"]);
            Enum.TryParse(reader["assembly_status"].ToString(), out AssemblyStatus status);

            long buildingId = Convert.ToInt64(reader["building_id"]);
            int numberOfFloors = Convert.ToInt32(reader["number_of_floors"]);
            long addressId = Convert.ToInt64(reader["building_address_id"]);
            string street = reader["building_address_street"].ToString()!;
            int number = Convert.ToInt32(reader["building_address_number"]);

            Address address   = new Address(addressId, street, number);
            Building building = new Building(buildingId, address, null!, null!, numberOfFloors, new List<BuildingImage>(), 0);

            return new Assembly(
                assemblyId, scheduledTime, status, building,
                new List<InitialAssemblyTheme>(),
                new List<SuggestedAssemblyTheme>(),
                new List<ApartmentAssemblyResponse>()
            );
        }
    }
}
