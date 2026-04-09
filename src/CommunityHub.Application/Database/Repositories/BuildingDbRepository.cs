using CommunityHub.Application.Domain;
using CommunityHub.Application.Database.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CommunityHub.Application.Database.Repositories
{
    public class BuildingDbRepository
    {
        private readonly BuildingUnitOfWork _uow = new BuildingUnitOfWork();


        /*
         * TODO: Ova funkcionalost nije implementirana do kraja!
         */
        public List<Building> GetAllByManagerId(long managerId)
        {
            List<Building> buildings = new List<Building>();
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

                User? manager = _uow.UserDbRepository.GetById(managerId);
                Address? address = _uow.AddressDbRepository.GetById(addressId);
                Neighborhood? neighborhood = _uow.NeighborhoodDbRepository.GetById(neighborhoodId);
                City? city = neighborhood?.City;

                Building buildind = new Building(id, manager, address, neighborhood, city, numberOfFloors, new List<Floor>(), new List<BuildingImage>());
                buildings.Add(buildind);
            }
            return buildings;
        }

        public void Register(Building building, long managerId)
        {
            _uow.BeginTransaction();
            try
            {
                IDbCommand command = _uow.Connection.CreateCommand();
                command.Transaction = _uow.Transaction;

                /* First insert new address so we know ID for table linking
                   Alternative: Put buidling refference in address table
                 */
                building.Address.Id =  InsertAddress(building.Address);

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

                InsertFloors(building.Floors, buildingId);

                InsertImages(building.Images, buildingId);

                _uow.Commit();
            }
            catch
            {
                _uow.Rollback();
                throw;
            }
        }

        private void InsertFloors(List<Floor> floors, long buildingId)
        {
            foreach (var floor in floors)
            {
                long floorId = _uow.FloorDbRepository.Insert(floor, buildingId);
                InsertApartments(floor.Apartments, floorId);
            }
        }

        private void InsertApartments(List<Apartment> apartments, long floorId)
        {
            foreach (var apt in apartments)
            {
                _uow.ApartmentDbRepository.Insert(apt, floorId);
            }
        }

        private void InsertImages(List<BuildingImage> images, long buildingId)
        {
            foreach (var img in images)
            {
                _uow.BuildingImageDbRepository.Insert(img, buildingId);
            }
        }

        private long InsertAddress(Address address)
        {
            long addressId = _uow.AddressDbRepository.Insert(address);
            return addressId;
        }
    }
}
