using CommunityHub.Application.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class BuildingDbRepository
    {

        private readonly UserDbRepository _userDbRepository = new UserDbRepository();
        private readonly AddressDbRepository _addressDbRepository = new AddressDbRepository();
        private readonly NeighborhoodDbRepository _neighborhoodDbRepository = new NeighborhoodDbRepository();
        private readonly FloorDbRepository _floorDbRepository = new FloorDbRepository();
        private readonly ApartmentDbRepository _apartmentDbRepository = new ApartmentDbRepository();
        private readonly BuildingImageDbRepository _buildingImageDbRepository = new BuildingImageDbRepository();


        /*
         * TODO: Ova funkcionalost nije implementirana do kraja!
         */
        public List<Building> GetAllByManagerId(long managerId)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            List<Building> buildings = new List<Building>();
            IDbCommand command = connection.CreateCommand();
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

                User? manager = _userDbRepository.GetById(managerId);
                Address? address = _addressDbRepository.GetById(addressId);
                Neighborhood? neighborhood = _neighborhoodDbRepository.GetById(neighborhoodId);
                City? city = neighborhood?.City;

                Building buildind = new Building(id, manager, address, neighborhood, city, numberOfFloors, new List<Floor>(), new List<BuildingImage>());
                buildings.Add(buildind);
            }
            return buildings;
        }

        public void Register(Building building, long managerId)
        {
            using IDbConnection connection = PostgresConnection.CreateConnection();
            using IDbTransaction transaction = connection.BeginTransaction();
            try
            {
                IDbCommand command = connection.CreateCommand();
                command.Transaction = transaction;

                /* First insert new address so we know ID for table linking
                   Alternative: Put buidling refference in address table
                 */
                building.Address.Id =  InsertAddress(building.Address, connection, transaction);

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

                InsertFloors(building.Floors, buildingId, connection, transaction);

                InsertImages(building.Images, buildingId, connection, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private void InsertFloors(List<Floor> floors, long buildingId, IDbConnection connection, IDbTransaction transaction)
        {
            foreach (var floor in floors)
            {
                long floorId = _floorDbRepository.Insert(floor, buildingId, connection, transaction);
                InsertApartments(floor.Apartments, floorId, connection, transaction);
            }
        }

        private void InsertApartments(List<Apartment> apartments, long floorId, IDbConnection connection, IDbTransaction transaction)
        {
            foreach (var apt in apartments)
            {
                _apartmentDbRepository.Insert(apt, floorId, connection, transaction);
            }
        }

        private void InsertImages(List<BuildingImage> images, long buildingId, IDbConnection connection, IDbTransaction transaction)
        {
            foreach (var img in images)
            {
                _buildingImageDbRepository.Insert(img, buildingId, connection, transaction);
            }
        }

        private long InsertAddress(Address address, IDbConnection connection, IDbTransaction transaction)
        {
            long addressId = _addressDbRepository.Insert(address, connection, transaction);
            return addressId;
        }
    }
}
