using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Database.UnitOfWork;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingDbRepository : IBuildingRepository
    {
        private readonly IUnitOfWork _uow;
        private readonly IAddressRepository _addressRepo;
        private readonly IFloorRepository _floorRepo;
        private readonly IApartmentRepository _apartmentRepo;
        private readonly IBuildingImageRepository _buildingImageRepo;

        public BuildingDbRepository(
            IUnitOfWork uow,
            IAddressRepository addressRepo,
            IFloorRepository floorRepo,
            IApartmentRepository apartmentRepo,
            IBuildingImageRepository buildingImageRepo)
        {
            _uow = uow;
            _addressRepo = addressRepo;
            _floorRepo = floorRepo;
            _apartmentRepo = apartmentRepo;
            _buildingImageRepo = buildingImageRepo;
        }


        /*
         * TODO: Ova funkcionalost nije implementirana do kraja
         */
        /*public List<Building> GetAllByManagerId(long managerId)
        {
            List<Building> buildings = new();
            IDbCommand command = _uow.Connection.CreateCommand();
            command.CommandText = @"
                SELECT b.id, b.address_id, b.neighborhood_id, b.number_of_floors
                FROM building b
                WHERE b.manager_id = @managerId";
            var managerIdParameter = command.CreateParameter();
            managerIdParameter.ParameterName = "@managerId";
            managerIdParameter.Value = managerId;
            command.Parameters.Add(managerIdParameter);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                long addressId = reader.GetInt64(1);
                long neighborhoodId = reader.GetInt64(2);
                int numberOfFloors = reader.GetInt32(3);

                User? manager = _userRepo.GetById(managerId);
                Address? address = _addressRepo.GetById(addressId);
                Neighborhood? neighborhood = _neighborhoodRepo.GetById(neighborhoodId);
                City? city = neighborhood?.City;

                Building buildind = new(id, manager, address, neighborhood, city, numberOfFloors, new List<Floor>(), new List<BuildingImage>());
                buildings.Add(buildind);
            }
            return buildings;
        }
        */

        //vraca sve zgrade, mogu se opciono filtrirati

        public List<Building> GetAll(string? addressFilter, string? neighborhoodFilter,
            string? cityFilter, string? countryFilter)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                SELECT
                    b.id,
                    b.number_of_floors,
                    a.id,    a.street,  a.number,
                    n.id,    n.name,
                    c.id,    c.name,
                    cntry.id, cntry.name, cntry.label,
                    (SELECT COUNT(*) 
                    FROM floor f 
                    JOIN apartment ap ON ap.floor_id = f.id 
                    WHERE f.building_id = b.id) AS total_apartments
                FROM building b
                JOIN address      a     ON b.address_id      = a.id
                JOIN neighborhood n     ON b.neighborhood_id = n.id
                JOIN city         c     ON n.city_id         = c.id
                JOIN country      cntry ON c.country_id      = cntry.id
                WHERE
                    (@address      = '' OR a.street    ILIKE '%' || @address      || '%')
                AND (@neighborhood = '' OR n.name      ILIKE '%' || @neighborhood || '%')
                AND (@city         = '' OR c.name      ILIKE '%' || @city         || '%')
                AND (@country      = '' OR cntry.name  ILIKE '%' || @country      || '%')
                ORDER BY a.street, a.number";

            // Parametri se direktno dodaju kao stringovi — null se pretvara u prazan string
            IDbDataParameter addressParam = command.CreateParameter();
            addressParam.ParameterName = "@address";
            addressParam.Value = addressFilter ?? string.Empty;
            command.Parameters.Add(addressParam);

            IDbDataParameter neighborhoodParam = command.CreateParameter();
            neighborhoodParam.ParameterName = "@neighborhood";
            neighborhoodParam.Value = neighborhoodFilter ?? string.Empty;
            command.Parameters.Add(neighborhoodParam);

            IDbDataParameter cityParam = command.CreateParameter();
            cityParam.ParameterName = "@city";
            cityParam.Value = cityFilter ?? string.Empty;
            command.Parameters.Add(cityParam);

            IDbDataParameter countryParam = command.CreateParameter();
            countryParam.ParameterName = "@country";
            countryParam.Value = countryFilter ?? string.Empty;
            command.Parameters.Add(countryParam);

            using IDataReader reader = command.ExecuteReader();
            List<Building> buildings = new();

            while (reader.Read())
            {
                long id = reader.GetInt64(0);
                int numberOfFloors = reader.GetInt32(1);

                long addressId = reader.GetInt64(2);
                string street = reader.GetString(3);
                int streetNumber = reader.GetInt32(4);

                long neighborhoodId = reader.GetInt64(5);
                string neighborhoodName = reader.GetString(6);

                long cityId = reader.GetInt64(7);
                string cityName = reader.GetString(8);

                long countryId = reader.GetInt64(9);
                string countryName = reader.GetString(10);
                string countryLabel = reader.GetString(11);
                int totalApartments = reader.GetInt32(12);

                Country country = new(countryId, countryName, countryLabel);
                City city = new(cityId, cityName, country);
                Neighborhood neighborhood = new(neighborhoodId, neighborhoodName, city);
                Address address = new(addressId, street, streetNumber);

                buildings.Add(new Building(
                    id, address, neighborhood, city,
                    numberOfFloors,new List<BuildingImage>(), totalApartments));
            }

            return buildings;
        }

        public Building? GetById(long buildingId)
        {
            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null) 
                command.Transaction = _uow.Transaction;

            command.CommandText = @"
                SELECT
                    b.id,
                    b.number_of_floors,
                    a.id, a.street, a.number,
                    n.id, n.name,
                    c.id, c.name,
                    cntry.id, cntry.name, cntry.label
                FROM building b
                JOIN address      a     ON b.address_id      = a.id
                JOIN neighborhood n     ON b.neighborhood_id = n.id
                JOIN city         c     ON n.city_id         = c.id
                JOIN country      cntry ON c.country_id      = cntry.id
                WHERE b.id = @buildingId";

            IDbDataParameter idParam = command.CreateParameter();
            idParam.ParameterName = "@buildingId";
            idParam.Value = buildingId;
            command.Parameters.Add(idParam);

            using IDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                long id = reader.GetInt64(0);
                int numberOfFloors = reader.GetInt32(1);

                long addressId = reader.GetInt64(2);
                string street = reader.GetString(3);
                int streetNumber = reader.GetInt32(4);

                long neighborhoodId = reader.GetInt64(5);
                string neighborhoodName = reader.GetString(6);

                long cityId = reader.GetInt64(7);
                string cityName = reader.GetString(8);

                long countryId = reader.GetInt64(9);
                string countryName = reader.GetString(10);
                string countryLabel = reader.GetString(11);

                Country country = new(countryId, countryName, countryLabel);
                City city = new(cityId, cityName, country);
                Neighborhood neighborhood = new(neighborhoodId, neighborhoodName, city);
                Address address = new(addressId, street, streetNumber);

                return new Building(
                    id, null!, address, neighborhood, city,
                    numberOfFloors, new List<Floor>(), new List<BuildingImage>());
            }

            return null;
        }

        public long Insert(Building building, long managerId)
        {
            // First insert Address to get its ID
            building.Address.Id = _addressRepo.Insert(building.Address);

            IDbCommand command = _uow.Connection.CreateCommand();
            if (_uow.Transaction != null)
            {
                command.Transaction = _uow.Transaction;
            }

            command.CommandText = @"
                INSERT INTO building (manager_id, address_id, neighborhood_id, city_id, number_of_floors)
                VALUES (@managerId, @addressId, @neighborhoodId, @cityId, @numberOfFloors)
                RETURNING id;";

            IDbDataParameter ManagerIdParam = command.CreateParameter();
            ManagerIdParam.ParameterName = "@managerId";
            ManagerIdParam.Value = managerId;
            command.Parameters.Add(ManagerIdParam);

            IDbDataParameter AddressIdParam = command.CreateParameter();
            AddressIdParam.ParameterName = "@addressId";
            AddressIdParam.Value = building.Address.Id;
            command.Parameters.Add(AddressIdParam);

            IDbDataParameter NeighborhoodIdParam = command.CreateParameter();
            NeighborhoodIdParam.ParameterName = "@neighborhoodId";
            NeighborhoodIdParam.Value = building.Neighborhood.Id;
            command.Parameters.Add(NeighborhoodIdParam);

            IDbDataParameter CityIdParam = command.CreateParameter();
            CityIdParam.ParameterName = "@cityId";
            CityIdParam.Value = building.City.Id;
            command.Parameters.Add(CityIdParam);

            IDbDataParameter NumFloorsParam = command.CreateParameter();
            NumFloorsParam.ParameterName = "@numberOfFloors";
            NumFloorsParam.Value = building.NumberOfFloors;
            command.Parameters.Add(NumFloorsParam);

            long buildingId = Convert.ToInt64(command.ExecuteScalar());

            foreach (var floor in building.Floors)
            {
                long floorId = _floorRepo.Insert(floor, buildingId);
                foreach (var apt in floor.Apartments)
                {
                    _apartmentRepo.Insert(apt, floorId);
                }
            }

            foreach (var img in building.Images)
            {
                _buildingImageRepo.Insert(img, buildingId);
            }

            return buildingId;
        }
    }
}



